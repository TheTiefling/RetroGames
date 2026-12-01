using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public sealed class PedidoRepository : RepositoryBase, IPedidoRepository
{
    public PedidoRepository(RepositoryConfig config) : base(config) { }

    public async Task<int> InserirAsync(Pedido pedido)
    {
        const string sql = @"INSERT INTO tb_pedido
            (dt_pedido, vl_total, co_usuario, co_situacao_pedido)
            VALUES (@data, @total, @usuario, @situacao)";
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@data", pedido.DataPedido);
        AdicionarParametro(comando, "@total", pedido.Total);
        AdicionarParametro(comando, "@usuario", pedido.IdUsuario);
        AdicionarParametro(comando, "@situacao", pedido.IdSituacaoPedido);
        await ExecutarGravacaoAsync(comando);
        return checked((int)comando.LastInsertedId);
    }

    public async Task<List<Pedido>> ListarPorUsuarioAsync(int idUsuario)
    {
        const string sql = @"SELECT co_seq_pedido, dt_pedido, vl_total, co_usuario, co_situacao_pedido
            FROM tb_pedido WHERE co_usuario = @usuario ORDER BY dt_pedido DESC, co_seq_pedido DESC";
        var pedidos = new List<Pedido>();
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@usuario", idUsuario);
        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
            pedidos.Add(new Pedido
            {
                Id = leitor.GetInt32("co_seq_pedido"),
                DataPedido = DateTime.SpecifyKind(leitor.GetDateTime("dt_pedido"), DateTimeKind.Utc),
                Total = leitor.GetDecimal("vl_total"),
                IdUsuario = leitor.GetInt32("co_usuario"),
                IdSituacaoPedido = leitor.GetInt32("co_situacao_pedido")
            });
        return pedidos;
    }
}