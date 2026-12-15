using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public sealed class PlataformaServiceTests
{
    private static (PlataformaService Service, Mock<IPlataformaRepository> Repository) CriarCenario()
    {
        var repository = new Mock<IPlataformaRepository>();
        var set = new Mock<IRepositorySet>();
        set.SetupGet(x => x.Plataforma).Returns(repository.Object);
        return (new PlataformaService(set.Object), repository);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaNaoEncontrada()
    {
        var c = CriarCenario();
        c.Repository.Setup(x => x.BuscarPorIdAsync(404)).ReturnsAsync((Plataforma?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.BuscarPorIdAsync(404));
        Assert.Equal(100, erro.Erro.Code);
    }

    [Fact]
    public async Task Inserir_NomeJaCadastrado_LancaDuplicadoSemGravar()
    {
        var c = CriarCenario();
        c.Repository.Setup(x => x.ExisteNomeAsync("Dreamcast", null)).ReturnsAsync(true);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.InserirAsync(new Plataforma { Nome = "Dreamcast" }));
        Assert.Equal(101, erro.Erro.Code);
        c.Repository.Verify(x => x.InserirAsync(It.IsAny<Plataforma>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_ColisaoDeUnicidadeNoBanco_TraduzParaErroDeNegocio()
    {
        var c = CriarCenario();
        c.Repository.Setup(x => x.ExisteNomeAsync("Dreamcast", null)).ReturnsAsync(false);
        c.Repository.Setup(x => x.InserirAsync(It.IsAny<Plataforma>())).ThrowsAsync(new RegistroDuplicadoException(new Exception()));
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.InserirAsync(new Plataforma { Nome = "Dreamcast" }));
        Assert.Equal(101, erro.Erro.Code);
    }

    [Fact]
    public async Task Inserir_NomeLivre_RetornaIdGerado()
    {
        var c = CriarCenario();
        c.Repository.Setup(x => x.ExisteNomeAsync("Mega Drive", null)).ReturnsAsync(false);
        c.Repository.Setup(x => x.InserirAsync(It.IsAny<Plataforma>())).ReturnsAsync(8);
        var criada = await c.Service.InserirAsync(new Plataforma { Nome = " Mega Drive " });
        Assert.Equal(8, criada.Id);
        Assert.Equal("Mega Drive", criada.Nome);
    }

    [Fact]
    public async Task Alterar_MantendoNomeDaPropriaPlataforma_PermiteAtualizacao()
    {
        var c = CriarCenario();
        c.Repository.Setup(x => x.BuscarPorIdAsync(2)).ReturnsAsync(new Plataforma { Id = 2, Nome = "Nintendo 64" });
        c.Repository.Setup(x => x.ExisteNomeAsync("Nintendo 64", 2)).ReturnsAsync(false);
        c.Repository.Setup(x => x.AlterarAsync(It.IsAny<Plataforma>())).Returns(Task.CompletedTask);
        var alterada = await c.Service.AlterarAsync(new Plataforma { Id = 2, Nome = "Nintendo 64", Fabricante = "Nintendo", AnoLancamento = 1996 });
        Assert.Equal(2, alterada.Id);
        c.Repository.Verify(x => x.AlterarAsync(It.Is<Plataforma>(p => p.Id == 2)), Times.Once);
    }

    [Fact]
    public async Task Alterar_IdInexistente_LancaNaoEncontrada()
    {
        var c = CriarCenario();
        c.Repository.Setup(x => x.BuscarPorIdAsync(99)).ReturnsAsync((Plataforma?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.AlterarAsync(new Plataforma { Id = 99, Nome = "X" }));
        Assert.Equal(100, erro.Erro.Code);
    }

    [Fact]
    public async Task Excluir_PlataformaComJogos_LancaConflitoSemExcluir()
    {
        var c = CriarCenario();
        c.Repository.Setup(x => x.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1, Nome = "PlayStation 1" });
        c.Repository.Setup(x => x.PossuiJogosAsync(1)).ReturnsAsync(true);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.ExcluirAsync(1));
        Assert.Equal(102, erro.Erro.Code);
        c.Repository.Verify(x => x.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }
}
