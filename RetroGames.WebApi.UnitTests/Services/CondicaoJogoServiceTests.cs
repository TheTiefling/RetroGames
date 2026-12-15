using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public sealed class CondicaoJogoServiceTests
{
    [Fact]
    public async Task Listar_DevolveCondicoesDoRepository()
    {
        var repository = new Mock<ICondicaoJogoRepository>();
        var set = new Mock<IRepositorySet>();
        set.SetupGet(x => x.CondicaoJogo).Returns(repository.Object);
        var lista = new List<CondicaoJogo> { new() { Id = 1, Descricao = "Novo" } };
        repository.Setup(x => x.ListarAsync()).ReturnsAsync(lista);
        var service = new CondicaoJogoService(set.Object);
        Assert.Same(lista, await service.ListarAsync());
    }
}
