using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IItemPedidoRepository
{
    Task InserirAsync(ItemPedido item);
    Task<bool> PossuiJogoAsync(int idJogo);
    Task<List<ItemPedido>> ListarPorPedidosAsync(List<int> idsPedidos);
}