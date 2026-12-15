using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public sealed class ItemPedidoRepository : RepositoryBase, IItemPedidoRepository
{
    public ItemPedidoRepository(RepositoryConfig config) : base(config) { }

    public async Task InserirAsync(ItemPedido item)
    {
        const string sql = @"INSERT INTO tb_item_pedido (qt_item, vl_unitario, co_pedido, co_jogo)
            VALUES (@quantidade, @valor, @pedido, @jogo)";
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@quantidade", item.Quantidade);
        AdicionarParametro(comando, "@valor", item.ValorUnitario);
        AdicionarParametro(comando, "@pedido", item.IdPedido);
        AdicionarParametro(comando, "@jogo", item.IdJogo);
        await ExecutarGravacaoAsync(comando);
    }

    public async Task<bool> PossuiJogoAsync(int idJogo)
    {
        const string sql =
            "SELECT EXISTS(SELECT 1 FROM tb_item_pedido WHERE co_jogo = @idJogo LIMIT 1)";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@idJogo", idJogo);

        return Convert.ToInt32(await comando.ExecuteScalarAsync()) == 1;
    }
    public async Task<List<ItemPedido>> ListarPorPedidosAsync(List<int> idsPedidos)
    {
        if (idsPedidos.Count == 0) return new List<ItemPedido>();
        var parametros = string.Join(", ", idsPedidos.Select((_, i) => $"@id{i}"));
        var sql = $@"SELECT co_seq_item_pedido, qt_item, vl_unitario, co_pedido, co_jogo
            FROM tb_item_pedido WHERE co_pedido IN ({parametros}) ORDER BY co_pedido, co_seq_item_pedido";
        var itens = new List<ItemPedido>();
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        for (var i = 0; i < idsPedidos.Count; i++) AdicionarParametro(comando, $"@id{i}", idsPedidos[i]);
        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
            itens.Add(new ItemPedido
            {
                Id = leitor.GetInt32("co_seq_item_pedido"),
                Quantidade = leitor.GetInt32("qt_item"),
                ValorUnitario = leitor.GetDecimal("vl_unitario"),
                IdPedido = leitor.GetInt32("co_pedido"),
                IdJogo = leitor.GetInt32("co_jogo")
            });
        return itens;
    }
}