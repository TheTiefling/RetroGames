using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IJogoRepository
{
    Task<(List<Jogo> Jogos, int Total)> ListarAsync(string? busca = null, int? idPlataforma = null, List<int>? idsJogos = null, bool incluirInativos = false, int pagina = 1, int tamanhoPagina = 10);
    Task<Jogo?> BuscarPorIdAsync(int id);
    Task<int> InserirAsync(Jogo jogo);
    Task AlterarAsync(Jogo jogo);
    Task DesativarAsync(int id);
    Task AtivarAsync(int id);
    Task ExcluirAsync(int id);
    Task<bool> BaixarEstoqueAsync(int idJogo, int quantidade);
}