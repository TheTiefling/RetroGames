using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class PlataformaService : IPlataformaService
{
    private readonly IRepositorySet _repositorio;

    public PlataformaService(IRepositorySet repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Plataforma>> ListarAsync()
    {
        return await _repositorio.Plataforma.ListarAsync();
    }

    public async Task<Plataforma> BuscarPorIdAsync(int id)
    {
        var plataforma = await _repositorio.Plataforma.BuscarPorIdAsync(id);

        return plataforma ?? throw new BusinessRuleException(
            BusinessErrors.PLATAFORMA_NAO_ENCONTRADA
        );
    }

    public async Task<Plataforma> InserirAsync(Plataforma plataforma)
    {
        plataforma.Nome = plataforma.Nome.Trim();

        if (await _repositorio.Plataforma.ExisteNomeAsync(plataforma.Nome))
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NOME_DUPLICADO
            );
        }

        try
        {
            plataforma.Id = await _repositorio.Plataforma.InserirAsync(plataforma);
            return plataforma;
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NOME_DUPLICADO
            );
        }
    }

    public async Task<Plataforma> AlterarAsync(Plataforma plataforma)
    {
        var existente = await _repositorio.Plataforma.BuscarPorIdAsync(plataforma.Id);

        if (existente is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NAO_ENCONTRADA
            );
        }

        plataforma.Nome = plataforma.Nome.Trim();

        if (await _repositorio.Plataforma.ExisteNomeAsync(
            plataforma.Nome,
            plataforma.Id))
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NOME_DUPLICADO
            );
        }

        try
        {
            await _repositorio.Plataforma.AlterarAsync(plataforma);
            return plataforma;
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NOME_DUPLICADO
            );
        }
    }

    public async Task ExcluirAsync(int id)
    {
        var existente = await _repositorio.Plataforma.BuscarPorIdAsync(id);

        if (existente is null)
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_NAO_ENCONTRADA
            );
        }

        if (await _repositorio.Plataforma.PossuiJogosAsync(id))
        {
            throw new BusinessRuleException(
                BusinessErrors.PLATAFORMA_POSSUI_JOGOS
            );
        }

        await _repositorio.Plataforma.ExcluirAsync(id);
    }
}