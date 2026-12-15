using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public sealed class GeneroServiceTests
{
    private static (GeneroService Service, Mock<IGeneroRepository> Generos, Mock<IJogoGeneroRepository> Vinculos) CriarCenario()
    {
        var generos = new Mock<IGeneroRepository>();
        var vinculos = new Mock<IJogoGeneroRepository>();
        var set = new Mock<IRepositorySet>();
        set.SetupGet(x => x.Genero).Returns(generos.Object);
        set.SetupGet(x => x.JogoGenero).Returns(vinculos.Object);
        return (new GeneroService(set.Object), generos, vinculos);
    }

    [Fact]
    public async Task Listar_DevolveGenerosDoRepository()
    {
        var c = CriarCenario();
        var lista = new List<Genero> { new() { Id = 1, Nome = "RPG" } };
        c.Generos.Setup(x => x.ListarAsync()).ReturnsAsync(lista);
        Assert.Same(lista, await c.Service.ListarAsync());
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaErro105()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.BuscarPorIdAsync(99)).ReturnsAsync((Genero?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.BuscarPorIdAsync(99));
        Assert.Equal(105, erro.Erro.Code);
    }

    [Fact]
    public async Task Inserir_NomeDuplicado_LancaErro107SemGravar()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.ExisteNomeAsync("RPG", null)).ReturnsAsync(true);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.InserirAsync(new Genero { Nome = "RPG" }));
        Assert.Equal(107, erro.Erro.Code);
        c.Generos.Verify(x => x.InserirAsync(It.IsAny<Genero>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_ColisaoDeUnicidadeNoBanco_LancaErro107()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.ExisteNomeAsync("RPG", null)).ReturnsAsync(false);
        c.Generos.Setup(x => x.InserirAsync(It.IsAny<Genero>())).ThrowsAsync(new RegistroDuplicadoException(new Exception()));
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.InserirAsync(new Genero { Nome = "RPG" }));
        Assert.Equal(107, erro.Erro.Code);
    }

    [Fact]
    public async Task Inserir_NomeLivre_RetornaGeneroComId()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.ExisteNomeAsync("Corrida", null)).ReturnsAsync(false);
        c.Generos.Setup(x => x.InserirAsync(It.IsAny<Genero>())).ReturnsAsync(12);
        var genero = await c.Service.InserirAsync(new Genero { Nome = " Corrida " });
        Assert.Equal(12, genero.Id);
        Assert.Equal("Corrida", genero.Nome);
    }

    [Fact]
    public async Task Alterar_IdInexistente_LancaErro105()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.BuscarPorIdAsync(99)).ReturnsAsync((Genero?)null);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.AlterarAsync(new Genero { Id = 99, Nome = "RPG" }));
        Assert.Equal(105, erro.Erro.Code);
    }

    [Fact]
    public async Task Alterar_NomeDuplicado_LancaErro107SemGravar()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.BuscarPorIdAsync(2)).ReturnsAsync(new Genero { Id = 2, Nome = "Estratégia" });
        c.Generos.Setup(x => x.ExisteNomeAsync("RPG", 2)).ReturnsAsync(true);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.AlterarAsync(new Genero { Id = 2, Nome = "RPG" }));
        Assert.Equal(107, erro.Erro.Code);
        c.Generos.Verify(x => x.AlterarAsync(It.IsAny<Genero>()), Times.Never);
    }

    [Fact]
    public async Task Alterar_MantendoProprioNome_PermiteGravacao()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.BuscarPorIdAsync(3)).ReturnsAsync(new Genero { Id = 3, Nome = "Ação e Aventura" });
        c.Generos.Setup(x => x.ExisteNomeAsync("Ação e Aventura", 3)).ReturnsAsync(false);
        c.Generos.Setup(x => x.AlterarAsync(It.IsAny<Genero>())).Returns(Task.CompletedTask);
        await c.Service.AlterarAsync(new Genero { Id = 3, Nome = "Ação e Aventura" });
        c.Generos.Verify(x => x.AlterarAsync(It.Is<Genero>(g => g.Id == 3)), Times.Once);
    }

    [Fact]
    public async Task Excluir_GeneroComJogos_LancaErro108SemExcluir()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.BuscarPorIdAsync(4)).ReturnsAsync(new Genero { Id = 4, Nome = "RPG" });
        c.Vinculos.Setup(x => x.PossuiGeneroAsync(4)).ReturnsAsync(true);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => c.Service.ExcluirAsync(4));
        Assert.Equal(108, erro.Erro.Code);
        c.Generos.Verify(x => x.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Excluir_GeneroSemJogos_ExcluiRegistro()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.BuscarPorIdAsync(4)).ReturnsAsync(new Genero { Id = 4, Nome = "Estratégia" });
        c.Vinculos.Setup(x => x.PossuiGeneroAsync(4)).ReturnsAsync(false);
        c.Generos.Setup(x => x.ExcluirAsync(4)).Returns(Task.CompletedTask);
        await c.Service.ExcluirAsync(4);
        c.Generos.Verify(x => x.ExcluirAsync(4), Times.Once);
    }

    [Fact]
    public async Task Excluir_ReferenciaCriadaDuranteOperacao_LancaErro108()
    {
        var c = CriarCenario();
        c.Generos.Setup(x => x.BuscarPorIdAsync(4))
            .ReturnsAsync(new Genero { Id = 4, Nome = "RPG" });
        c.Vinculos.Setup(x => x.PossuiGeneroAsync(4)).ReturnsAsync(false);
        c.Generos.Setup(x => x.ExcluirAsync(4))
            .ThrowsAsync(new RegistroEmUsoException(new Exception("FK")));

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => c.Service.ExcluirAsync(4));

        Assert.Equal(108, erro.Erro.Code);
    }
}
