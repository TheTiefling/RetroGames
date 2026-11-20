using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public class JogoGeneroRepository : RepositoryBase, IJogoGeneroRepository
{
    public JogoGeneroRepository(RepositoryConfig config) : base(config)
    {
    }

    public async Task<List<JogoGenero>> ListarTodosAsync()
    {
        const string sql = @"
            SELECT co_jogo, co_genero
            FROM tb_jogo_genero
            ORDER BY co_jogo, co_genero";

        var vinculos = new List<JogoGenero>();

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        await using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            vinculos.Add(new JogoGenero
            {
                IdJogo = leitor.GetInt32("co_jogo"),
                IdGenero = leitor.GetInt32("co_genero")
            });
        }

        return vinculos;
    }

    public async Task<List<JogoGenero>> ListarPorJogosAsync(
        List<int> idsJogos)
    {
        if (idsJogos == null)
            throw new ArgumentNullException(nameof(idsJogos));

        if (idsJogos.Count == 0)
            return new List<JogoGenero>();

        var parametros = string.Join(
            ", ",
            idsJogos.Select((_, i) => $"@idJogo{i}"));

        var sql = $@"
            SELECT co_jogo, co_genero
            FROM tb_jogo_genero
            WHERE co_jogo IN ({parametros})
            ORDER BY co_jogo, co_genero";

        var vinculos = new List<JogoGenero>();

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        for (var i = 0; i < idsJogos.Count; i++)
            AdicionarParametro(comando, $"@idJogo{i}", idsJogos[i]);

        await using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            vinculos.Add(new JogoGenero
            {
                IdJogo = leitor.GetInt32("co_jogo"),
                IdGenero = leitor.GetInt32("co_genero")
            });
        }

        return vinculos;
    }

    public async Task InserirAsync(
        int idJogo,
        List<int> idsGeneros)
    {
        if (idsGeneros == null)
            throw new ArgumentNullException(nameof(idsGeneros));

        if (idsGeneros.Count == 0)
            return;

        var linhas = Enumerable.Range(0, idsGeneros.Count)
            .Select(i => $"(@idJogo{i}, @idGenero{i})");

        var sql = $@"
            INSERT INTO tb_jogo_genero (co_jogo, co_genero)
            VALUES {string.Join(", ", linhas)}";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        for (var i = 0; i < idsGeneros.Count; i++)
        {
            AdicionarParametro(comando, $"@idJogo{i}", idJogo);
            AdicionarParametro(comando, $"@idGenero{i}", idsGeneros[i]);
        }

        await ExecutarGravacaoAsync(comando);
    }

    public async Task RemoverPorJogoAsync(int idJogo)
    {
        const string sql = @"
            DELETE FROM tb_jogo_genero
            WHERE co_jogo = @idJogo";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);

        AdicionarParametro(comando, "@idJogo", idJogo);

        await comando.ExecuteNonQueryAsync();
    }
}
