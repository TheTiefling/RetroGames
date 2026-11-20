using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public class PlataformaRepository : RepositoryBase, IPlataformaRepository
{
    public PlataformaRepository(RepositoryConfig config) : base(config)
    {
    }

    public async Task<List<Plataforma>> ListarAsync()
    {
        const string sql = @"
            SELECT co_seq_plataforma, no_plataforma,
                   no_fabricante, nu_ano_lancamento
            FROM tb_plataforma
            ORDER BY no_plataforma";

        var plataformas = new List<Plataforma>();

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        await using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            plataformas.Add(new Plataforma
            {
                Id = leitor.GetInt32("co_seq_plataforma"),
                Nome = leitor.GetString("no_plataforma"),
                Fabricante = leitor.GetString("no_fabricante"),
                AnoLancamento = leitor.GetInt32("nu_ano_lancamento")
            });
        }

        return plataformas;
    }

    public async Task<Plataforma?> BuscarPorIdAsync(int id)
    {
        const string sql = @"
            SELECT co_seq_plataforma, no_plataforma,
                   no_fabricante, nu_ano_lancamento
            FROM tb_plataforma
            WHERE co_seq_plataforma = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@id", id);

        await using var leitor = await comando.ExecuteReaderAsync();

        if (!await leitor.ReadAsync())
            return null;

        return new Plataforma
        {
            Id = leitor.GetInt32("co_seq_plataforma"),
            Nome = leitor.GetString("no_plataforma"),
            Fabricante = leitor.GetString("no_fabricante"),
            AnoLancamento = leitor.GetInt32("nu_ano_lancamento")
        };
    }

    public async Task<bool> ExisteNomeAsync(string nome, int? idIgnorado = null)
    {
        var sql = idIgnorado.HasValue
            ? @"SELECT COUNT(*) FROM tb_plataforma
                WHERE no_plataforma = @nome
                AND co_seq_plataforma <> @idIgnorado"
            : @"SELECT COUNT(*) FROM tb_plataforma
                WHERE no_plataforma = @nome";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@nome", nome);

        if (idIgnorado.HasValue)
            AdicionarParametro(comando, "@idIgnorado", idIgnorado.Value);

        var quantidade = Convert.ToInt32(await comando.ExecuteScalarAsync());
        return quantidade > 0;
    }

    public async Task<bool> PossuiJogosAsync(int id)
    {
        const string sql =
            "SELECT COUNT(*) FROM tb_jogo WHERE co_plataforma = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@id", id);

        var quantidade = Convert.ToInt32(await comando.ExecuteScalarAsync());
        return quantidade > 0;
    }

    public async Task<int> InserirAsync(Plataforma plataforma)
    {
        const string sql = @"
            INSERT INTO tb_plataforma
                (no_plataforma, no_fabricante, nu_ano_lancamento)
            VALUES
                (@nome, @fabricante, @anoLancamento)";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@nome", plataforma.Nome);
        AdicionarParametro(comando, "@fabricante", plataforma.Fabricante);
        AdicionarParametro(comando, "@anoLancamento", plataforma.AnoLancamento);

        await ExecutarGravacaoAsync(comando);

        return checked((int)comando.LastInsertedId);
    }

    public async Task AlterarAsync(Plataforma plataforma)
    {
        const string sql = @"
            UPDATE tb_plataforma
            SET no_plataforma = @nome,
                no_fabricante = @fabricante,
                nu_ano_lancamento = @anoLancamento
            WHERE co_seq_plataforma = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@id", plataforma.Id);
        AdicionarParametro(comando, "@nome", plataforma.Nome);
        AdicionarParametro(comando, "@fabricante", plataforma.Fabricante);
        AdicionarParametro(comando, "@anoLancamento", plataforma.AnoLancamento);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task ExcluirAsync(int id)
    {
        const string sql =
            "DELETE FROM tb_plataforma WHERE co_seq_plataforma = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@id", id);

        await comando.ExecuteNonQueryAsync();
    }
}
