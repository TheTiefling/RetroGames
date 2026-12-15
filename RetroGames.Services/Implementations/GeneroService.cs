using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public sealed class GeneroService : IGeneroService
{
    private readonly IRepositorySet _repositorio;
    public GeneroService(IRepositorySet repositorio) => _repositorio = repositorio;

    public Task<List<Genero>> ListarAsync() => _repositorio.Genero.ListarAsync();

    public async Task<Genero> BuscarPorIdAsync(int id)
    {
        var genero = await _repositorio.Genero.BuscarPorIdAsync(id);
        return genero ?? throw new BusinessRuleException(BusinessErrors.GENERO_NAO_ENCONTRADO);
    }

    public async Task<Genero> InserirAsync(Genero genero)
    {
        ArgumentNullException.ThrowIfNull(genero);
        genero.Nome = genero.Nome.Trim();
        if (await _repositorio.Genero.ExisteNomeAsync(genero.Nome))
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO);
        try
        {
            genero.Id = await _repositorio.Genero.InserirAsync(genero);
            return genero;
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO);
        }
    }

    public async Task<Genero> AlterarAsync(Genero genero)
    {
        ArgumentNullException.ThrowIfNull(genero);
        if (await _repositorio.Genero.BuscarPorIdAsync(genero.Id) is null)
            throw new BusinessRuleException(BusinessErrors.GENERO_NAO_ENCONTRADO);
        genero.Nome = genero.Nome.Trim();
        if (await _repositorio.Genero.ExisteNomeAsync(genero.Nome, genero.Id))
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO);
        try
        {
            await _repositorio.Genero.AlterarAsync(genero);
            return genero;
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO);
        }
    }

    public async Task ExcluirAsync(int id)
    {
        if (await _repositorio.Genero.BuscarPorIdAsync(id) is null)
            throw new BusinessRuleException(BusinessErrors.GENERO_NAO_ENCONTRADO);
        if (await _repositorio.JogoGenero.PossuiGeneroAsync(id))
            throw new BusinessRuleException(BusinessErrors.GENERO_POSSUI_JOGOS);
        try
        {
            await _repositorio.Genero.ExcluirAsync(id);
        }
        catch (RegistroEmUsoException)
        {
            // Um vínculo pode ter sido criado depois da consulta PossuiGeneroAsync.
            throw new BusinessRuleException(BusinessErrors.GENERO_POSSUI_JOGOS);
        }
    }
}
