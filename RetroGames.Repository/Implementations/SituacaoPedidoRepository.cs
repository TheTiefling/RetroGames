using RetroGames.Model.Model;

namespace RetroGames.Repository;

public sealed class SituacaoPedidoRepository : RepositoryBase, ISituacaoPedidoRepository
{
    public SituacaoPedidoRepository(RepositoryConfig config) : base(config) { }

    public async Task<List<SituacaoPedido>> ListarTodosAsync()
    {
        const string sql = "SELECT co_situacao_pedido, ds_situacao_pedido FROM tb_situacao_pedido ORDER BY co_situacao_pedido";
        var situacoes = new List<SituacaoPedido>();
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
            situacoes.Add(new SituacaoPedido { Id = leitor.GetInt32("co_situacao_pedido"), Descricao = leitor.GetString("ds_situacao_pedido") });
        return situacoes;
    }
}