using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public sealed class JogoServiceTests
{
    private sealed record Cenario(
        JogoService Service,
        Mock<IJogoRepository> Jogos,
        Mock<IPlataformaRepository> Plataformas,
        Mock<ICondicaoJogoRepository> Condicoes,
        Mock<IGeneroRepository> Generos,
        Mock<IJogoGeneroRepository> Vinculos,
        Mock<IItemPedidoRepository> ItensPedido);

    private static Cenario CriarCenario(bool administrador = false)
    {
        var set = new Mock<IRepositorySet>();
        var jogos = new Mock<IJogoRepository>();
        var plataformas = new Mock<IPlataformaRepository>();
        var condicoes = new Mock<ICondicaoJogoRepository>();
        var generos = new Mock<IGeneroRepository>();
        var vinculos = new Mock<IJogoGeneroRepository>();
        var itensPedido = new Mock<IItemPedidoRepository>();
        var usuario = new Mock<IUsuarioAtualService>();
        usuario.SetupGet(x => x.EhAdministrador).Returns(administrador);
        set.SetupGet(x => x.Jogo).Returns(jogos.Object);
        set.SetupGet(x => x.Plataforma).Returns(plataformas.Object);
        set.SetupGet(x => x.CondicaoJogo).Returns(condicoes.Object);
        set.SetupGet(x => x.Genero).Returns(generos.Object);
        set.SetupGet(x => x.JogoGenero).Returns(vinculos.Object);
        set.SetupGet(x => x.ItemPedido).Returns(itensPedido.Object);
        return new Cenario(new JogoService(set.Object, usuario.Object), jogos, plataformas, condicoes, generos, vinculos, itensPedido);
    }

    [Fact]
    public async Task Inserir_PlataformaInexistente_LancaErro100SemGravar()
    {
        var c = CriarCenario();
        c.Plataformas.Setup(x => x.BuscarPorIdAsync(99)).ReturnsAsync((Plataforma?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.InserirAsync(new Jogo { IdPlataforma = 99, IdCondicaoJogo = 1 }, new() { 1 }));
        Assert.Equal(100, erro.Erro.Code);
        c.Jogos.Verify(x => x.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_CondicaoInexistente_LancaErro104SemGravar()
    {
        var c = CriarCenario();
        c.Plataformas.Setup(x => x.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1 });
        c.Condicoes.Setup(x => x.ListarAsync()).ReturnsAsync(new List<CondicaoJogo>());
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.InserirAsync(new Jogo { IdPlataforma = 1, IdCondicaoJogo = 99 }, new() { 1 }));
        Assert.Equal(104, erro.Erro.Code);
        c.Jogos.Verify(x => x.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_GeneroInexistente_LancaErro105SemGravar()
    {
        var c = CriarCenario();
        c.Plataformas.Setup(x => x.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1 });
        c.Condicoes.Setup(x => x.ListarAsync()).ReturnsAsync(new List<CondicaoJogo> { new() { Id = 1 } });
        c.Generos.Setup(x => x.ListarAsync()).ReturnsAsync(new List<Genero>());
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.InserirAsync(new Jogo { IdPlataforma = 1, IdCondicaoJogo = 1 }, new() { 99 }));
        Assert.Equal(105, erro.Erro.Code);
        c.Jogos.Verify(x => x.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Listar_FiltrandoPorGenero_EnviaSomenteIdsDosJogosDoGenero()
    {
        var c = CriarCenario();
        c.Vinculos.Setup(x => x.ListarTodosAsync()).ReturnsAsync(new List<JogoGenero>
        {
            new() { IdJogo = 10, IdGenero = 3 }, new() { IdJogo = 11, IdGenero = 4 }, new() { IdJogo = 12, IdGenero = 3 }
        });
        c.Jogos.Setup(x => x.ListarAsync(null, null, It.Is<List<int>>(ids => ids.SequenceEqual(new[] { 10, 12 })), false, 1, 10))
            .ReturnsAsync((new List<Jogo>(), 0));
        await c.Service.ListarAsync(idGenero: 3);
        c.Jogos.Verify(x => x.ListarAsync(null, null, It.Is<List<int>>(ids => ids.SequenceEqual(new[] { 10, 12 })), false, 1, 10), Times.Once);
    }

    [Fact]
    public async Task Listar_SemFiltroGenero_NaoConsultaVinculos()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.ListarAsync(null, null, null, false, 1, 10)).ReturnsAsync((new List<Jogo>(), 0));
        await c.Service.ListarAsync();
        c.Vinculos.Verify(x => x.ListarTodosAsync(), Times.Never);
    }

    [Fact]
    public async Task Listar_ComJogos_MontaPlataformaCondicaoEGenderosComLinQ()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.ListarAsync(null, null, null, false, 1, 10)).ReturnsAsync((new List<Jogo>
        {
            new() { Id = 5, Nome = "Sonic", IdPlataforma = 2, IdCondicaoJogo = 1 }
        }, 1));
        c.Plataformas.Setup(x => x.ListarAsync()).ReturnsAsync(new List<Plataforma> { new() { Id = 2, Nome = "Mega Drive" } });
        c.Condicoes.Setup(x => x.ListarAsync()).ReturnsAsync(new List<CondicaoJogo> { new() { Id = 1, Descricao = "Novo" } });
        c.Generos.Setup(x => x.ListarAsync()).ReturnsAsync(new List<Genero> { new() { Id = 7, Nome = "Plataforma" } });
        c.Vinculos.Setup(x => x.ListarPorJogosAsync(It.Is<List<int>>(ids => ids.SequenceEqual(new[] { 5 }))))
            .ReturnsAsync(new List<JogoGenero> { new() { IdJogo = 5, IdGenero = 7 } });
        var (jogos, total) = await c.Service.ListarAsync();
        Assert.Equal(1, total);
        Assert.Equal("Mega Drive", jogos[0].NomePlataforma);
        Assert.Equal("Novo", jogos[0].DescricaoCondicao);
        Assert.Equal("Plataforma", Assert.Single(jogos[0].Generos).Nome);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaErro103()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(999)).ReturnsAsync((Jogo?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.BuscarPorIdAsync(999));
        Assert.Equal(103, erro.Erro.Code);
    }

    [Fact]
    public async Task Desativar_IdInexistente_LancaErro103SemAlterar()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(999)).ReturnsAsync((Jogo?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.DesativarAsync(999));
        Assert.Equal(103, erro.Erro.Code);
        c.Jogos.Verify(x => x.DesativarAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Ativar_JogoInativo_AtivaNoRepositorio()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(5))
            .ReturnsAsync(new Jogo { Id = 5, Ativo = false });

        await c.Service.AtivarAsync(5);

        c.Jogos.Verify(x => x.AtivarAsync(5), Times.Once);
    }

    [Fact]
    public async Task Ativar_JogoJaAtivo_NaoExecutaAtualizacao()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(5))
            .ReturnsAsync(new Jogo { Id = 5, Ativo = true });

        await c.Service.AtivarAsync(5);

        c.Jogos.Verify(x => x.AtivarAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Ativar_IdInexistente_LancaErro103SemAlterar()
    {
        var c = CriarCenario();
        c.Jogos.Setup(x => x.BuscarPorIdAsync(999))
            .ReturnsAsync((Jogo?)null);

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => c.Service.AtivarAsync(999));

        Assert.Equal(103, erro.Erro.Code);
        c.Jogos.Verify(x => x.AtivarAsync(It.IsAny<int>()), Times.Never);
    }
    [Fact]
    public async Task Excluir_JogoSemPedidos_RemoveVinculosEExcluiRegistro()
    {
        var c = CriarCenario();

        c.Jogos.Setup(x => x.BuscarPorIdAsync(5))
            .ReturnsAsync(new Jogo { Id = 5, Ativo = false });

        c.ItensPedido.Setup(x => x.PossuiJogoAsync(5))
            .ReturnsAsync(false);

        c.Vinculos.Setup(x => x.RemoverPorJogoAsync(5))
            .Returns(Task.CompletedTask);

        c.Jogos.Setup(x => x.ExcluirAsync(5))
            .Returns(Task.CompletedTask);

        await c.Service.ExcluirAsync(5);

        c.Vinculos.Verify(x => x.RemoverPorJogoAsync(5), Times.Once);
        c.Jogos.Verify(x => x.ExcluirAsync(5), Times.Once);
    }

    [Fact]
    public async Task Excluir_JogoComHistorico_LancaErro114SemExcluir()
    {
        var c = CriarCenario();

        c.Jogos.Setup(x => x.BuscarPorIdAsync(5))
            .ReturnsAsync(new Jogo { Id = 5 });

        c.ItensPedido.Setup(x => x.PossuiJogoAsync(5))
            .ReturnsAsync(true);

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => c.Service.ExcluirAsync(5));

        Assert.Equal(114, erro.Erro.Code);
        c.Vinculos.Verify(x => x.RemoverPorJogoAsync(It.IsAny<int>()), Times.Never);
        c.Jogos.Verify(x => x.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Excluir_JogoInexistente_LancaErro103SemExcluir()
    {
        var c = CriarCenario();

        c.Jogos.Setup(x => x.BuscarPorIdAsync(999))
            .ReturnsAsync((Jogo?)null);

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => c.Service.ExcluirAsync(999));

        Assert.Equal(103, erro.Erro.Code);
        c.ItensPedido.Verify(x => x.PossuiJogoAsync(It.IsAny<int>()), Times.Never);
        c.Jogos.Verify(x => x.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Excluir_FKProtegeHistoricoCriadoDuranteOperacao_LancaErro114()
    {
        var c = CriarCenario();

        c.Jogos.Setup(x => x.BuscarPorIdAsync(5))
            .ReturnsAsync(new Jogo { Id = 5 });

        c.ItensPedido.Setup(x => x.PossuiJogoAsync(5))
            .ReturnsAsync(false);

        c.Vinculos.Setup(x => x.RemoverPorJogoAsync(5))
            .Returns(Task.CompletedTask);

        c.Jogos.Setup(x => x.ExcluirAsync(5))
            .ThrowsAsync(new RegistroEmUsoException(new Exception("FK")));

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => c.Service.ExcluirAsync(5));

        Assert.Equal(114, erro.Erro.Code);
    }}
