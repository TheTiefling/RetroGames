namespace RetroGames.Services;

public interface IPedidoService
{
    Task<PedidoDetalheServiceModel> FinalizarAsync(IReadOnlyCollection<SolicitarItemPedidoServiceModel> itens);
    Task<List<PedidoDetalheServiceModel>> ListarMeusAsync();
    Task<PedidoDetalheServiceModel> BuscarPorIdAsync(int id);
    Task<List<PedidoDetalheServiceModel>> ListarTodosAsync(int? idSituacao = null);
    Task AlterarSituacaoAsync(int idPedido, int idSituacao);
}
