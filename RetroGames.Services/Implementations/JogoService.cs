
using System.Transactions;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class JogoService : IJogoService
{
    private readonly IRepositorySet _repositorio;
    private readonly IUsuarioAtualService _usuarioAtual;

    public JogoService(
        IRepositorySet repositorio,
        IUsuarioAtualService usuarioAtual)
    {
        _repositorio = repositorio;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<(List<JogoDetalheServiceModel> Jogos, int Total)> ListarAsync(
        string? busca = null,
        int? idPlataforma = null,
        int? idGenero = null,
        bool incluirInativos = false,
        int pagina = 1,
        int tamanhoPagina = 10)
    {
        // Somente administrador pode visualizar jogos inativos.
        incluirInativos = incluirInativos && _usuarioAtual.EhAdministrador;

        List<int>? idsJogos = null;

        if (idGenero.HasValue)
        {
            var vinculos = await _repositorio.JogoGenero.ListarTodosAsync();

            idsJogos = vinculos
                .Where(v => v.IdGenero == idGenero.Value)
                .Select(v => v.IdJogo)
                .Distinct()
                .ToList();
        }

        var resultado = await _repositorio.Jogo.ListarAsync(
            busca,
            idPlataforma,
            idsJogos,
            incluirInativos,
            pagina,
            tamanhoPagina);

        var detalhes = await MontarDetalhesAsync(resultado.Jogos);

        return (detalhes, resultado.Total);
    }

    public async Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id)
    {
        var jogo = await _repositorio.Jogo.BuscarPorIdAsync(id);

        if (jogo is null ||
            (!jogo.Ativo && !_usuarioAtual.EhAdministrador))
        {
            throw new BusinessRuleException(
                BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        var detalhes = await MontarDetalhesAsync(new List<Jogo> { jogo });

        return detalhes[0];
    }

    public async Task<Jogo> InserirAsync(
        Jogo jogo,
        List<int> idsGeneros)
    {
        jogo.Nome = jogo.Nome.Trim();

        await ValidarReferenciasAsync(
            jogo.IdPlataforma,
            jogo.IdCondicaoJogo,
            idsGeneros);

        jogo.Ativo = true;
        jogo.DataCadastro = DateTime.Now;

        using var transacao = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions
            {
                IsolationLevel = IsolationLevel.ReadCommitted
            },
            TransactionScopeAsyncFlowOption.Enabled);

        jogo.Id = await _repositorio.Jogo.InserirAsync(jogo);

        await _repositorio.JogoGenero.InserirAsync(
            jogo.Id,
            idsGeneros.Distinct().ToList());

        transacao.Complete();

        return jogo;
    }

    public async Task<Jogo> AlterarAsync(
        Jogo jogo,
        List<int> idsGeneros)
    {
        var existente = await _repositorio.Jogo.BuscarPorIdAsync(jogo.Id);

        if (existente is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        jogo.Nome = jogo.Nome.Trim();

        await ValidarReferenciasAsync(
            jogo.IdPlataforma,
            jogo.IdCondicaoJogo,
            idsGeneros);

        jogo.Ativo = existente.Ativo;
        jogo.DataCadastro = existente.DataCadastro;

        using var transacao = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions
            {
                IsolationLevel = IsolationLevel.ReadCommitted
            },
            TransactionScopeAsyncFlowOption.Enabled);

        await _repositorio.Jogo.AlterarAsync(jogo);

        await _repositorio.JogoGenero.RemoverPorJogoAsync(jogo.Id);

        await _repositorio.JogoGenero.InserirAsync(
            jogo.Id,
            idsGeneros.Distinct().ToList());

        transacao.Complete();

        return jogo;
    }

    public async Task DesativarAsync(int id)
    {
        var existente = await _repositorio.Jogo.BuscarPorIdAsync(id);

        if (existente is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        await _repositorio.Jogo.DesativarAsync(id);
    }

    public async Task AtivarAsync(int id)
    {
        var existente = await _repositorio.Jogo.BuscarPorIdAsync(id);

        if (existente is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        if (!existente.Ativo)
            await _repositorio.Jogo.AtivarAsync(id);
    }
    public async Task ExcluirAsync(int id)
    {
        var existente = await _repositorio.Jogo.BuscarPorIdAsync(id);

        if (existente is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        try
        {
            using var transacao = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions
                {
                    IsolationLevel = IsolationLevel.ReadCommitted
                },
                TransactionScopeAsyncFlowOption.Enabled);

            if (await _repositorio.ItemPedido.PossuiJogoAsync(id))
            {
                throw new BusinessRuleException(
                    BusinessErrors.JOGO_POSSUI_PEDIDOS);
            }

            await _repositorio.JogoGenero.RemoverPorJogoAsync(id);
            await _repositorio.Jogo.ExcluirAsync(id);

            transacao.Complete();
        }
        catch (RegistroEmUsoException)
        {
            throw new BusinessRuleException(
                BusinessErrors.JOGO_POSSUI_PEDIDOS);
        }
    }
    private async Task ValidarReferenciasAsync(
        int idPlataforma,
        int idCondicaoJogo,
        List<int> idsGeneros)
    {
        if (idsGeneros is null)
            throw new ArgumentNullException(nameof(idsGeneros));

        var plataforma = await _repositorio.Plataforma.BuscarPorIdAsync(
            idPlataforma);

        if (plataforma is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NAO_ENCONTRADA);
        }

        var condicoes = await _repositorio.CondicaoJogo.ListarAsync();

        if (!condicoes.Any(c => c.Id == idCondicaoJogo))
        {
            throw new BusinessRuleException(
                BusinessErrors.CONDICAO_NAO_ENCONTRADA);
        }

        var generos = await _repositorio.Genero.ListarAsync();
        var idsValidos = generos.Select(g => g.Id).ToHashSet();

        if (idsGeneros.Distinct().Any(id => !idsValidos.Contains(id)))
        {
            throw new BusinessRuleException(
                BusinessErrors.GENERO_NAO_ENCONTRADO);
        }
    }

    private async Task<List<JogoDetalheServiceModel>> MontarDetalhesAsync(
        List<Jogo> jogos)
    {
        if (jogos.Count == 0)
            return new List<JogoDetalheServiceModel>();

        var idsJogos = jogos.Select(j => j.Id).ToList();

        var plataformas = await _repositorio.Plataforma.ListarAsync();
        var condicoes = await _repositorio.CondicaoJogo.ListarAsync();
        var generos = await _repositorio.Genero.ListarAsync();
        var vinculos = await _repositorio.JogoGenero.ListarPorJogosAsync(
            idsJogos);

        var plataformasPorId = plataformas.ToDictionary(p => p.Id);
        var condicoesPorId = condicoes.ToDictionary(c => c.Id);
        var generosPorId = generos.ToDictionary(g => g.Id);

        var generosPorJogo = vinculos
            .GroupBy(v => v.IdJogo)
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo
                    .Where(v => generosPorId.ContainsKey(v.IdGenero))
                    .Select(v => generosPorId[v.IdGenero])
                    .ToList());

        return jogos.Select(jogo =>
        {
            plataformasPorId.TryGetValue(
                jogo.IdPlataforma,
                out var plataforma);

            condicoesPorId.TryGetValue(
                jogo.IdCondicaoJogo,
                out var condicao);

            generosPorJogo.TryGetValue(
                jogo.Id,
                out var generosDoJogo);

            return new JogoDetalheServiceModel
            {
                Jogo = jogo,
                NomePlataforma = plataforma?.Nome ?? string.Empty,
                DescricaoCondicao = condicao?.Descricao ?? string.Empty,
                Generos = generosDoJogo ?? new List<Genero>()
            };
        }).ToList();
    }
}
