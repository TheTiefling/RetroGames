using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public sealed class SituacaoPedidoService : ISituacaoPedidoService
{
    private readonly IRepositorySet _repositorio;
    public SituacaoPedidoService(IRepositorySet repositorio) => _repositorio = repositorio;
    public Task<List<SituacaoPedido>> ListarAsync() => _repositorio.SituacaoPedido.ListarTodosAsync();
}
