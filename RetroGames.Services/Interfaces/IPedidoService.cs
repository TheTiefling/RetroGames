namespace RetroGames.Services;

public interface IPedidoService
{
    Task<PedidoDetalheServiceModel> FinalizarAsync(IReadOnlyCollection<SolicitarItemPedidoServiceModel> itens);
    Task<List<PedidoDetalheServiceModel>> ListarMeusAsync();
}