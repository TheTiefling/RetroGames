using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IPedidoRepository
{
    Task<int> InserirAsync(Pedido pedido);
    Task<Pedido?> BuscarPorIdAsync(int id);
    Task<List<Pedido>> ListarPorUsuarioAsync(int idUsuario);
    Task<List<Pedido>> ListarAsync(int? idSituacao = null);
    Task AtualizarSituacaoAsync(int idPedido, int idSituacao);
}
