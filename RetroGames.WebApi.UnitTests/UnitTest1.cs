using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Validators;

namespace RetroGames.WebApi.UnitTests;

public sealed class PedidoServiceTests
{
    private static (PedidoService Service, Mock<IRepositorySet> Repositorio, Mock<IJogoRepository> Jogos,
        Mock<IPedidoRepository> Pedidos, Mock<IItemPedidoRepository> Itens) CriarCenario()
    {
        var conjunto = new Mock<IRepositorySet>();
        var jogos = new Mock<IJogoRepository>();
        var pedidos = new Mock<IPedidoRepository>();
        var itens = new Mock<IItemPedidoRepository>();
        conjunto.SetupGet(x => x.Jogo).Returns(jogos.Object);
        conjunto.SetupGet(x => x.Pedido).Returns(pedidos.Object);
        conjunto.SetupGet(x => x.ItemPedido).Returns(itens.Object);
        var usuario = new Mock<IUsuarioAtualService>();
        usuario.SetupGet(x => x.UsuarioId).Returns((int?)7);
        usuario.SetupGet(x => x.EstaAutenticado).Returns(true);
        return (new PedidoService(conjunto.Object, usuario.Object), conjunto, jogos, pedidos, itens);
    }

    [Fact]
    public async Task FinalizarAsync_ComEstoqueDisponivel_CriaPedidoEPreservaEstoque()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(10)).ReturnsAsync(new Jogo { Id = 10, Nome = "Chrono Trigger", Preco = 50m, Estoque = 5, Ativo = true });
        c.Jogos.Setup(x => x.BaixarEstoqueAsync(10, 2)).ReturnsAsync(true);
        c.Pedidos.Setup(x => x.InserirAsync(It.IsAny<Pedido>())).ReturnsAsync(123);
        var pedido = await c.Service.FinalizarAsync(new[] { new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 2 } });
        Assert.Equal(123, pedido.Id);
        Assert.Equal(100m, pedido.Total);
        Assert.Equal("Pendente", pedido.Situacao);
        Assert.Single(pedido.Itens);
        c.Jogos.Verify(x => x.BaixarEstoqueAsync(10, 2), Times.Once);
        c.Pedidos.Verify(x => x.InserirAsync(It.Is<Pedido>(p => p.IdUsuario == 7 && p.IdSituacaoPedido == 1 && p.Total == 100m)), Times.Once);
        c.Itens.Verify(x => x.InserirAsync(It.Is<ItemPedido>(i => i.IdPedido == 123 && i.IdJogo == 10 && i.Quantidade == 2 && i.ValorUnitario == 50m)), Times.Once);
    }

    [Fact]
    public async Task FinalizarAsync_ComJogoInativo_LancaErro110ESemCriarPedido()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(10)).ReturnsAsync(new Jogo { Id = 10, Nome = "Jogo inativo", Estoque = 5, Ativo = false });
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.FinalizarAsync(new[] { new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 1 } }));
        Assert.Equal(110, erro.Erro.Code);
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
        c.Jogos.Verify(x => x.BaixarEstoqueAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_ComEstoqueInsuficiente_LancaErro111ESemCriarPedido()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(10)).ReturnsAsync(new Jogo { Id = 10, Nome = "Pouco estoque", Preco = 20m, Estoque = 1, Ativo = true });
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.FinalizarAsync(new[] { new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 2 } }));
        Assert.Equal(111, erro.Erro.Code);
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
        c.Itens.Verify(x => x.InserirAsync(It.IsAny<ItemPedido>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_QuandoBaixaCondicionalFalha_LancaErro111()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(10)).ReturnsAsync(new Jogo { Id = 10, Nome = "Concorrência", Preco = 20m, Estoque = 3, Ativo = true });
        c.Jogos.Setup(x => x.BaixarEstoqueAsync(10, 2)).ReturnsAsync(false);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.FinalizarAsync(new[] { new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 2 } }));
        Assert.Equal(111, erro.Erro.Code);
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_ComJogoInexistente_LancaErro110()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(404)).ReturnsAsync((Jogo?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.FinalizarAsync(new[] { new SolicitarItemPedidoServiceModel { IdJogo = 404, Quantidade = 1 } }));
        Assert.Equal(110, erro.Erro.Code);
        c.Pedidos.Verify(x => x.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task FinalizarAsync_ComQuantidadeInvalida_RejeitaPedido()
    {
        var c = CriarCenario();
        await Assert.ThrowsAsync<ArgumentException>(() => c.Service.FinalizarAsync(new[] { new SolicitarItemPedidoServiceModel { IdJogo = 10, Quantidade = 11 } }));
        c.Jogos.Verify(x => x.BuscarPorIdAsync(It.IsAny<int>()), Times.Never);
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
    public async Task ListarMeusAsync_ConsultaSomentePedidosDoUsuarioAutenticado()
    {
        var c = CriarCenario();
        c.Pedidos.Setup(x => x.ListarPorUsuarioAsync(7)).ReturnsAsync(new List<Pedido>());
        var resultado = await c.Service.ListarMeusAsync();
        Assert.Empty(resultado);
        c.Pedidos.Verify(x => x.ListarPorUsuarioAsync(7), Times.Once);
    }
}

public sealed class PedidoRequestValidatorTests
{
    [Fact]
    public void Validar_ComQuantidadeAcimaDeDez_RetornaErro()
    {
        var validator = new PedidoRequestValidator();
        var resultado = validator.Validate(new PedidoRequestApiModel
        {
            Itens = new() { new ItemPedidoRequestApiModel { IdJogo = 1, Quantidade = 11 } }
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Validar_SemItens_RetornaErro()
    {
        var validator = new PedidoRequestValidator();
        var resultado = validator.Validate(new PedidoRequestApiModel());
        Assert.False(resultado.IsValid);
    }
}