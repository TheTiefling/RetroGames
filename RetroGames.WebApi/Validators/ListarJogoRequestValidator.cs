using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

public sealed class ListarJogoRequestValidator : AbstractValidator<ListarJogoRequestApiModel>
{
    public ListarJogoRequestValidator()
    {
        RuleFor(x => x.Pagina)
            .GreaterThan(0)
            .WithMessage("A página deve ser maior que zero.");
        RuleFor(x => x.TamanhoPagina)
            .GreaterThan(0)
            .WithMessage("O tamanho da página deve ser maior que zero.");
        RuleFor(x => x.IdPlataforma)
            .GreaterThan(0)
            .When(x => x.IdPlataforma.HasValue)
            .WithMessage("Informe uma plataforma válida.");
        RuleFor(x => x.IdGenero)
            .GreaterThan(0)
            .When(x => x.IdGenero.HasValue)
            .WithMessage("Informe um gênero válido.");
    }
}
