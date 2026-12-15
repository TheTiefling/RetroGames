using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public class JogoRepository : RepositoryBase, IJogoRepository
{
    public JogoRepository(RepositoryConfig config) : base(config)
    {
    }

    private static string MontarFiltro(
        string? busca,
        int? idPlataforma,
        List<int>? idsJogos,
        bool incluirInativos)
    {
        var filtros = new List<string>();

        if (!string.IsNullOrWhiteSpace(busca))
            filtros.Add("no_jogo LIKE @busca");

        if (idPlataforma.HasValue)
            filtros.Add("co_plataforma = @idPlataforma");

        if (idsJogos != null)
        {
            if (idsJogos.Count == 0)
                filtros.Add("1 = 0");
            else
            {
                var parametros = string.Join(
                    ", ",
                    idsJogos.Select((_, i) => $"@idJogo{i}"));

                filtros.Add($"co_seq_jogo IN ({parametros})");
            }
        }

        if (!incluirInativos)
            filtros.Add("st_ativo = 1");

        return filtros.Count == 0
            ? string.Empty
            : " WHERE " + string.Join(" AND ", filtros);
    }

    private void AdicionarFiltros(
        MySqlCommand comando,
        string? busca,
        int? idPlataforma,
        List<int>? idsJogos)
    {
        if (!string.IsNullOrWhiteSpace(busca))
            AdicionarParametro(comando, "@busca", $"%{busca.Trim()}%");

        if (idPlataforma.HasValue)
            AdicionarParametro(comando, "@idPlataforma", idPlataforma.Value);

        if (idsJogos != null)
        {
            for (var i = 0; i < idsJogos.Count; i++)
                AdicionarParametro(comando, $"@idJogo{i}", idsJogos[i]);
        }
    }

    public async Task<(List<Jogo> Jogos, int Total)> ListarAsync(
        string? busca = null,
        int? idPlataforma = null,
        List<int>? idsJogos = null,
        bool incluirInativos = false,
        int pagina = 1,
        int tamanhoPagina = 10)
    {
        if (pagina < 1)
            throw new ArgumentOutOfRangeException(nameof(pagina));

        if (tamanhoPagina < 1)
            throw new ArgumentOutOfRangeException(nameof(tamanhoPagina));

        var filtro = MontarFiltro(
            busca, idPlataforma, idsJogos, incluirInativos);

        var sqlLista = $@"
            SELECT co_seq_jogo, no_jogo, ds_jogo,
                   nu_ano_lancamento, vl_preco, qt_estoque,
                   st_ativo, dt_cadastro, co_plataforma,
                   co_condicao_jogo
            FROM tb_jogo
            {filtro}
            ORDER BY no_jogo
            LIMIT @limite OFFSET @offset";

        var sqlTotal = $@"
            SELECT COUNT(*)
            FROM tb_jogo
            {filtro}";

        var jogos = new List<Jogo>();
        int total;

        await using var conexao = await AbrirConexaoAsync();

        await using (var comando = CriarComando(sqlLista, conexao))
        {
            AdicionarFiltros(comando, busca, idPlataforma, idsJogos);

            AdicionarParametro(comando, "@limite", tamanhoPagina);
            AdicionarParametro(
                comando,
                "@offset",
                checked((pagina - 1) * tamanhoPagina));

            await using var leitor = await comando.ExecuteReaderAsync();

            while (await leitor.ReadAsync())
            {
                jogos.Add(MapearJogo(leitor));
            }
        }

        await using (var comandoTotal = CriarComando(sqlTotal, conexao))
        {
            AdicionarFiltros(
                comandoTotal, busca, idPlataforma, idsJogos);

            total = Convert.ToInt32(
                await comandoTotal.ExecuteScalarAsync());
        }

        return (jogos, total);
    }

    public async Task<Jogo?> BuscarPorIdAsync(int id)
    {
        const string sql = @"
            SELECT co_seq_jogo, no_jogo, ds_jogo,
                   nu_ano_lancamento, vl_preco, qt_estoque,
                   st_ativo, dt_cadastro, co_plataforma,
                   co_condicao_jogo
            FROM tb_jogo
            WHERE co_seq_jogo = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@id", id);

        await using var leitor = await comando.ExecuteReaderAsync();

        if (!await leitor.ReadAsync())
            return null;

        return MapearJogo(leitor);
    }

    public async Task<int> InserirAsync(Jogo jogo)
    {
        const string sql = @"
            INSERT INTO tb_jogo
                (no_jogo, ds_jogo, nu_ano_lancamento,
                 vl_preco, qt_estoque, st_ativo,
                 dt_cadastro, co_plataforma, co_condicao_jogo)
            VALUES
                (@nome, @descricao, @ano, @preco, @estoque,
                 @ativo, @dataCadastro, @idPlataforma, @idCondicao)";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@nome", jogo.Nome);
        AdicionarParametro(comando, "@descricao", jogo.Descricao);
        AdicionarParametro(comando, "@ano", jogo.AnoLancamento);
        AdicionarParametro(comando, "@preco", jogo.Preco);
        AdicionarParametro(comando, "@estoque", jogo.Estoque);
        AdicionarParametro(comando, "@ativo", jogo.Ativo);
        AdicionarParametro(comando, "@dataCadastro", jogo.DataCadastro);
        AdicionarParametro(comando, "@idPlataforma", jogo.IdPlataforma);
        AdicionarParametro(comando, "@idCondicao", jogo.IdCondicaoJogo);

        await ExecutarGravacaoAsync(comando);

        return checked((int)comando.LastInsertedId);
    }

    public async Task AlterarAsync(Jogo jogo)
    {
        const string sql = @"
            UPDATE tb_jogo
            SET no_jogo = @nome,
                ds_jogo = @descricao,
                nu_ano_lancamento = @ano,
                vl_preco = @preco,
                qt_estoque = @estoque,
                co_plataforma = @idPlataforma,
                co_condicao_jogo = @idCondicao
            WHERE co_seq_jogo = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@id", jogo.Id);
        AdicionarParametro(comando, "@nome", jogo.Nome);
        AdicionarParametro(comando, "@descricao", jogo.Descricao);
        AdicionarParametro(comando, "@ano", jogo.AnoLancamento);
        AdicionarParametro(comando, "@preco", jogo.Preco);
        AdicionarParametro(comando, "@estoque", jogo.Estoque);
        AdicionarParametro(comando, "@idPlataforma", jogo.IdPlataforma);
        AdicionarParametro(comando, "@idCondicao", jogo.IdCondicaoJogo);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task DesativarAsync(int id)
    {
        const string sql = @"
            UPDATE tb_jogo
            SET st_ativo = 0
            WHERE co_seq_jogo = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@id", id);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task AtivarAsync(int id)
    {
        const string sql = @"
            UPDATE tb_jogo
            SET st_ativo = 1
            WHERE co_seq_jogo = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@id", id);

        await ExecutarGravacaoAsync(comando);
    }
    public async Task ExcluirAsync(int id)
    {
        const string sql = "DELETE FROM tb_jogo WHERE co_seq_jogo = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@id", id);

        try
        {
            await ExecutarGravacaoAsync(comando);
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            throw new RegistroEmUsoException(ex);
        }
    }
    public async Task<bool> BaixarEstoqueAsync(int idJogo, int quantidade)
    {
        const string sql = @"UPDATE tb_jogo SET qt_estoque = qt_estoque - @quantidade
            WHERE co_seq_jogo = @id AND st_ativo = 1 AND qt_estoque >= @quantidade";
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@id", idJogo);
        AdicionarParametro(comando, "@quantidade", quantidade);
        return await comando.ExecuteNonQueryAsync() == 1;
    }
    private static Jogo MapearJogo(MySqlDataReader leitor)
    {
        return new Jogo
        {
            Id = leitor.GetInt32("co_seq_jogo"),
            Nome = leitor.GetString("no_jogo"),
            Descricao = leitor.IsDBNull(
                leitor.GetOrdinal("ds_jogo"))
                    ? null
                    : leitor.GetString("ds_jogo"),
            AnoLancamento = leitor.GetInt32("nu_ano_lancamento"),
            Preco = leitor.GetDecimal("vl_preco"),
            Estoque = leitor.GetInt32("qt_estoque"),
            Ativo = leitor.GetBoolean("st_ativo"),
            DataCadastro = leitor.GetDateTime("dt_cadastro"),
            IdPlataforma = leitor.GetInt32("co_plataforma"),
            IdCondicaoJogo = leitor.GetInt32("co_condicao_jogo")
        };
    }
}
