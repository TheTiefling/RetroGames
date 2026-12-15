using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public sealed class PedidoServiceTests
{
    private sealed record Cenario(
        PedidoService Service,
        Mock<IRepositorySet> Set,
        Mock<IPedidoRepository> Pedidos,
        Mock<IItemPedidoRepository> Itens,
        Mock<IJogoRepository> Jogos,
        Mock<ISituacaoPedidoRepository> Situacoes,
        Mock<IUsuarioAtualService> Usuario);

    private static Cenario CriarCenario(int? usuarioId = 7, bool administrador = false)
    {
        var set = new Mock<IRepositorySet>();
        var pedidos = new Mock<IPedidoRepository>();
        var itens = new Mock<IItemPedidoRepository>();
        var jogos = new Mock<IJogoRepository>();
        var situacoes = new Mock<ISituacaoPedidoRepository>();
        var usuario = new Mock<IUsuarioAtualService>();
        usuario.SetupGet(x => x.UsuarioId).Returns(usuarioId);
        usuario.SetupGet(x => x.EstaAutenticado).Returns(usuarioId.HasValue);
        usuario.SetupGet(x => x.EhAdministrador).Returns(administrador);
        set.SetupGet(x => x.Pedido).Returns(pedidos.Object);
        set.SetupGet(x => x.ItemPedido).Returns(itens.Object);
        set.SetupGet(x => x.Jogo).Returns(jogos.Object);
        set.SetupGet(x => x.SituacaoPedido).Returns(situacoes.Object);
        return new Cenario(new PedidoService(set.Object, usuario.Object), set, pedidos, itens, jogos, situacoes, usuario);
    }

    private static List<SituacaoPedido> SituacoesPadrao() => new()
    {
        new() { Id = 1, Descricao = "Pendente" },
        new() { Id = 2, Descricao = "Pago" },
        new() { Id = 3, Descricao = "Enviado" },
        new() { Id = 4, Descricao = "Cancelado" }
    };

    [Fact]
    public async Task FinalizarAsync_ComEstoqueDisponivel_CriaPedidoEPreservaEstoque()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(10)).ReturnsAsync(new Jogo
        {
            Id = 10, Nome = "Chrono Trigger", Preco = 50m, Estoque = 5, Ativo = true
        });
        c.Jogos.Setup(x => x.BaixarEstoqueAsync(10, 2)).ReturnsAsync(true);
        c.Pedidos.Setup(x => x.InserirAsync(It.IsAny<Pedido>())).ReturnsAsync(123);

        var resultado = await c.Service.FinalizarAsync(new[]
        {
            new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 2 }
        });

        Assert.Equal(123, resultado.Id);
        Assert.Equal(100m, resultado.Total);
        Assert.Equal("Pendente", resultado.Situacao);
        Assert.Equal(7, resultado.IdUsuario);
        Assert.Single(resultado.Itens);
        c.Jogos.Verify(x => x.BaixarEstoqueAsync(10, 2), Times.Once);
        c.Pedidos.Verify(x => x.InserirAsync(It.Is<Pedido>(p =>
            p.IdUsuario == 7 && p.IdSituacaoPedido == 1 && p.Total == 100m)), Times.Once);
        c.Itens.Verify(x => x.InserirAsync(It.Is<ItemPedido>(i =>
            i.IdPedido == 123 && i.IdJogo == 10 && i.Quantidade == 2 && i.ValorUnitario == 50m)), Times.Once);
    }

    [Fact]
    public async Task FinalizarAsync_SemSessao_RejeitaOperacao()
    {
        var c = CriarCenario(usuarioId: null);
        await Assert.ThrowsAsync<InvalidOperationException>(() => c.Service.FinalizarAsync(new[]
        {
            new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 1 }
        }));
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_ComListaVazia_RejeitaPedido()
    {
        var c = CriarCenario();
        await Assert.ThrowsAsync<ArgumentException>(() => c.Service.FinalizarAsync(Array.Empty<SolicitarItemPedidoServiceModel>()));
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_ComQuantidadeMaiorQueDez_RejeitaPedido()
    {
        var c = CriarCenario();
        await Assert.ThrowsAsync<ArgumentException>(() => c.Service.FinalizarAsync(new[]
        {
            new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 11 }
        }));
        c.Jogos.Verify(x => x.BuscarPorIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_ComJogosDuplicados_RejeitaPedido()
    {
        var c = CriarCenario();
        await Assert.ThrowsAsync<ArgumentException>(() => c.Service.FinalizarAsync(new[]
        {
            new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 1 },
            new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 1 }
        }));
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_ComJogoInexistenteOuInativo_LancaErro110()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(10)).ReturnsAsync((Jogo?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.FinalizarAsync(new[]
        {
            new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 1 }
        }));
        Assert.Equal(110, erro.Erro.Code);
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_ComEstoqueInsuficiente_LancaErro111()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(10)).ReturnsAsync(new Jogo
        {
            Id = 10, Nome = "Pouco estoque", Preco = 20m, Estoque = 1, Ativo = true
        });
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.FinalizarAsync(new[]
        {
            new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 2 }
        }));
        Assert.Equal(111, erro.Erro.Code);
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
        c.Itens.Verify(x => x.InserirAsync(It.IsAny<ItemPedido>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_QuandoBaixaCondicionalFalha_LancaErro111()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(10)).ReturnsAsync(new Jogo
        {
            Id = 10, Nome = "Concorrência", Preco = 20m, Estoque = 3, Ativo = true
        });
        c.Jogos.Setup(x => x.BaixarEstoqueAsync(10, 2)).ReturnsAsync(false);
        c.Jogos.SetupSequence(x => x.BuscarPorIdAsync(10))
            .ReturnsAsync(new Jogo { Id = 10, Nome = "Concorrência", Preco = 20m, Estoque = 3, Ativo = true })
            .ReturnsAsync(new Jogo { Id = 10, Nome = "Concorrência", Preco = 20m, Estoque = 1, Ativo = true });
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.FinalizarAsync(new[]
        {
            new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 2 }
        }));
        Assert.Equal(111, erro.Erro.Code);
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task ListarMeusAsync_ConsultaSomentePedidosDoUsuarioAutenticado()
    {
        var c = CriarCenario();
        c.Pedidos.Setup(x => x.ListarPorUsuarioAsync(7)).ReturnsAsync(new List<Pedido>());
        var resultado = await c.Service.ListarMeusAsync();
        Assert.Empty(resultado);
        c.Pedidos.Verify(x => x.ListarPorUsuarioAsync(7), Times.Once);
        c.Pedidos.Verify(x => x.ListarAsync(It.IsAny<int?>()), Times.Never);
    }

    [Fact]
    public async Task BuscarPorId_PedidoDoProprioCliente_RetornaDetalhesComSituacaoEItens()
    {
        var c = CriarCenario();
        c.Pedidos.Setup(x => x.BuscarPorIdAsync(30)).ReturnsAsync(new Pedido
        {
            Id = 30, IdUsuario = 7, IdSituacaoPedido = 2, Total = 80m, DataPedido = DateTime.UtcNow
        });
        c.Itens.Setup(x => x.ListarPorPedidosAsync(It.Is<List<int>>(ids => ids.SequenceEqual(new[] { 30 }))))
            .ReturnsAsync(new List<ItemPedido> { new() { IdPedido = 30, IdJogo = 12, Quantidade = 2, ValorUnitario = 40m } });
        c.Jogos.Setup(x => x.ListarAsync(null, null, It.Is<List<int>>(ids => ids.SequenceEqual(new[] { 12 })), true, 1, 1))
            .ReturnsAsync((new List<Jogo> { new() { Id = 12, Nome = "Sonic 2" } }, 1));
        c.Situacoes.Setup(x => x.ListarTodosAsync()).ReturnsAsync(SituacoesPadrao());

        var resultado = await c.Service.BuscarPorIdAsync(30);

        Assert.Equal(30, resultado.Id);
        Assert.Equal("Pago", resultado.Situacao);
        Assert.Equal(80m, resultado.Total);
        Assert.Equal("Sonic 2", Assert.Single(resultado.Itens).NomeJogo);
    }

    [Fact]
    public async Task BuscarPorId_AdministradorPodeVerPedidoDeOutroCliente()
    {
        var c = CriarCenario(usuarioId: 1, administrador: true);
        c.Pedidos.Setup(x => x.BuscarPorIdAsync(31)).ReturnsAsync(new Pedido
        {
            Id = 31, IdUsuario = 99, IdSituacaoPedido = 1, Total = 10m
        });
        c.Itens.Setup(x => x.ListarPorPedidosAsync(It.IsAny<List<int>>())).ReturnsAsync(new List<ItemPedido>());
        c.Situacoes.Setup(x => x.ListarTodosAsync()).ReturnsAsync(SituacoesPadrao());

        var resultado = await c.Service.BuscarPorIdAsync(31);
        Assert.Equal(31, resultado.Id);
        Assert.Equal(99, resultado.IdUsuario);
    }

    [Fact]
    public async Task BuscarPorId_PedidoDeOutroCliente_LancaErro113()
    {
        var c = CriarCenario(usuarioId: 7, administrador: false);
        c.Pedidos.Setup(x => x.BuscarPorIdAsync(31)).ReturnsAsync(new Pedido
        {
            Id = 31, IdUsuario = 99, IdSituacaoPedido = 1
        });
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.BuscarPorIdAsync(31));
        Assert.Equal(113, erro.Erro.Code);
        c.Itens.Verify(x => x.ListarPorPedidosAsync(It.IsAny<List<int>>()), Times.Never);
    }

    [Fact]
    public async Task BuscarPorId_PedidoInexistente_LancaErro109()
    {
        var c = CriarCenario();
        c.Pedidos.Setup(x => x.BuscarPorIdAsync(999)).ReturnsAsync((Pedido?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.BuscarPorIdAsync(999));
        Assert.Equal(109, erro.Erro.Code);
    }

    [Fact]
    public async Task ListarTodos_ComFiltroValido_RetornaPedidosFiltrados()
    {
        var c = CriarCenario(administrador: true);
        c.Situacoes.Setup(x => x.ListarTodosAsync()).ReturnsAsync(SituacoesPadrao());
        c.Pedidos.Setup(x => x.ListarAsync(2)).ReturnsAsync(new List<Pedido>());
        var resultado = await c.Service.ListarTodosAsync(2);
        Assert.Empty(resultado);
        c.Pedidos.Verify(x => x.ListarAsync(2), Times.Once);
    }

    [Fact]
    public async Task ListarTodos_ComSituacaoInexistente_LancaErro112SemConsultarPedidos()
    {
        var c = CriarCenario(administrador: true);
        c.Situacoes.Setup(x => x.ListarTodosAsync()).ReturnsAsync(SituacoesPadrao());
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.ListarTodosAsync(99));
        Assert.Equal(112, erro.Erro.Code);
        c.Pedidos.Verify(x => x.ListarAsync(It.IsAny<int?>()), Times.Never);
    }

    [Fact]
    public async Task AlterarSituacao_ComPedidoESituacaoValidos_AtualizaPedido()
    {
        var c = CriarCenario(administrador: true);
        c.Situacoes.Setup(x => x.ListarTodosAsync()).ReturnsAsync(SituacoesPadrao());
        c.Pedidos.Setup(x => x.BuscarPorIdAsync(40)).ReturnsAsync(new Pedido { Id = 40 });
        c.Pedidos.Setup(x => x.AtualizarSituacaoAsync(40, 3)).Returns(Task.CompletedTask);
        await c.Service.AlterarSituacaoAsync(40, 3);
        c.Pedidos.Verify(x => x.AtualizarSituacaoAsync(40, 3), Times.Once);
    }

    [Fact]
    public async Task AlterarSituacao_ComSituacaoInexistente_LancaErro112()
    {
        var c = CriarCenario(administrador: true);
        c.Situacoes.Setup(x => x.ListarTodosAsync()).ReturnsAsync(SituacoesPadrao());
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.AlterarSituacaoAsync(40, 99));
        Assert.Equal(112, erro.Erro.Code);
        c.Pedidos.Verify(x => x.AtualizarSituacaoAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task AlterarSituacao_ComPedidoInexistente_LancaErro109()
    {
        var c = CriarCenario(administrador: true);
        c.Situacoes.Setup(x => x.ListarTodosAsync()).ReturnsAsync(SituacoesPadrao());
        c.Pedidos.Setup(x => x.BuscarPorIdAsync(999)).ReturnsAsync((Pedido?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.AlterarSituacaoAsync(999, 2));
        Assert.Equal(109, erro.Erro.Code);
        c.Pedidos.Verify(x => x.AtualizarSituacaoAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }
}
