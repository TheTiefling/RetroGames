using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public sealed class GeneroRepository : RepositoryBase, IGeneroRepository
{
    public GeneroRepository(RepositoryConfig config) : base(config) { }

    public async Task<List<Genero>> ListarAsync()
    {
        const string sql = "SELECT co_seq_genero, no_genero FROM tb_genero ORDER BY no_genero";
        var generos = new List<Genero>();
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
            generos.Add(new Genero { Id = leitor.GetInt32("co_seq_genero"), Nome = leitor.GetString("no_genero") });
        return generos;
    }

    public async Task<Genero?> BuscarPorIdAsync(int id)
    {
        const string sql = "SELECT co_seq_genero, no_genero FROM tb_genero WHERE co_seq_genero = @id";
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@id", id);
        await using var leitor = await comando.ExecuteReaderAsync();
        return await leitor.ReadAsync()
            ? new Genero { Id = leitor.GetInt32("co_seq_genero"), Nome = leitor.GetString("no_genero") }
            : null;
    }

    public async Task<bool> ExisteNomeAsync(string nome, int? idIgnorado = null)
    {
        var sql = idIgnorado.HasValue
            ? "SELECT COUNT(*) FROM tb_genero WHERE no_genero = @nome AND co_seq_genero <> @idIgnorado"
            : "SELECT COUNT(*) FROM tb_genero WHERE no_genero = @nome";
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@nome", nome);
        if (idIgnorado.HasValue) AdicionarParametro(comando, "@idIgnorado", idIgnorado.Value);
        return Convert.ToInt32(await comando.ExecuteScalarAsync()) > 0;
    }

    public async Task<int> InserirAsync(Genero genero)
    {
        const string sql = "INSERT INTO tb_genero (no_genero) VALUES (@nome)";
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@nome", genero.Nome);
        await ExecutarGravacaoAsync(comando);
        return checked((int)comando.LastInsertedId);
    }

    public async Task AlterarAsync(Genero genero)
    {
        const string sql = "UPDATE tb_genero SET no_genero = @nome WHERE co_seq_genero = @id";
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@id", genero.Id);
        AdicionarParametro(comando, "@nome", genero.Nome);
        await ExecutarGravacaoAsync(comando);
    }

    public async Task ExcluirAsync(int id)
    {
        const string sql = "DELETE FROM tb_genero WHERE co_seq_genero = @id";
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(sql, conexao);
        AdicionarParametro(comando, "@id", id);
        try
        {
            await comando.ExecuteNonQueryAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            throw new RegistroEmUsoException(ex);
        }
    }
}
