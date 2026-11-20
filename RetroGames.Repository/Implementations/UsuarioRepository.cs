using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly string _connectionString;

    public UsuarioRepository(string connectionString) => _connectionString = connectionString;

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        const string sql = @"
            SELECT co_seq_usuario, no_usuario, ds_email, ds_senha_hash,
                   st_ativo, dt_cadastro, co_perfil
            FROM tb_usuario
            WHERE ds_email = @email
            LIMIT 1";

        await using var conexao = new MySqlConnection(_connectionString);
        await conexao.OpenAsync();

        await using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@email", email);

        await using var leitor = await comando.ExecuteReaderAsync();

        if (!await leitor.ReadAsync())
            return null;

        return new Usuario
        {
            Id = leitor.GetInt32("co_seq_usuario"),
            Nome = leitor.GetString("no_usuario"),
            Email = leitor.GetString("ds_email"),
            SenhaHash = leitor.GetString("ds_senha_hash"),
            Ativo = leitor.GetBoolean("st_ativo"),
            DataCadastro = leitor.GetDateTime("dt_cadastro"),
            IdPerfil = leitor.GetInt32("co_perfil")
        };
    }


    public async Task<Usuario?> BuscarPorIdAsync(int id)
    {
        const string sql = @"
            SELECT co_seq_usuario, no_usuario, ds_email, ds_senha_hash,
                   st_ativo, dt_cadastro, co_perfil
            FROM tb_usuario
            WHERE co_seq_usuario = @id
            LIMIT 1";

        await using var conexao = new MySqlConnection(_connectionString);
        await conexao.OpenAsync();

        await using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@id", id);

        await using var leitor = await comando.ExecuteReaderAsync();

        if (!await leitor.ReadAsync())
            return null;

        return new Usuario
        {
            Id = leitor.GetInt32("co_seq_usuario"),
            Nome = leitor.GetString("no_usuario"),
            Email = leitor.GetString("ds_email"),
            SenhaHash = leitor.GetString("ds_senha_hash"),
            Ativo = leitor.GetBoolean("st_ativo"),
            DataCadastro = leitor.GetDateTime("dt_cadastro"),
            IdPerfil = leitor.GetInt32("co_perfil")
        };
    }
    public async Task<int> InserirAsync(Usuario usuario)
    {
        const string sql = @"
            INSERT INTO tb_usuario
                (no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro, co_perfil)
            VALUES
                (@nome, @email, @senhaHash, @ativo, @dataCadastro, @perfil)";

        await using var conexao = new MySqlConnection(_connectionString);
        await conexao.OpenAsync();

        await using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@nome", usuario.Nome);
        comando.Parameters.AddWithValue("@email", usuario.Email);
        comando.Parameters.AddWithValue("@senhaHash", usuario.SenhaHash);
        comando.Parameters.AddWithValue("@ativo", usuario.Ativo);
        comando.Parameters.AddWithValue("@dataCadastro", usuario.DataCadastro);
        comando.Parameters.AddWithValue("@perfil", usuario.IdPerfil);

        try
        {
            await comando.ExecuteNonQueryAsync();
            return checked((int)comando.LastInsertedId);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new RegistroDuplicadoException(ex);
        }
    }

    public async Task<bool> ExisteAdministradorAsync()
    {
        const string sql =
            "SELECT EXISTS(SELECT 1 FROM tb_usuario WHERE co_perfil = 1)";

        await using var conexao = new MySqlConnection(_connectionString);
        await conexao.OpenAsync();

        await using var comando = new MySqlCommand(sql, conexao);

        return Convert.ToInt32(await comando.ExecuteScalarAsync()) == 1;
    }

    public async Task GarantirPerfisAsync()
    {
        const string sql = @"
            INSERT IGNORE INTO tb_perfil (co_perfil, ds_perfil)
            VALUES (1, 'Administrador'), (2, 'Cliente')";

        await using var conexao = new MySqlConnection(_connectionString);
        await conexao.OpenAsync();

        await using var comando = new MySqlCommand(sql, conexao);
        await comando.ExecuteNonQueryAsync();
    }
}
