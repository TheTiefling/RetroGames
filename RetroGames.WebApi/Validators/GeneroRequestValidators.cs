using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

public sealed class InserirGeneroRequestValidator : AbstractValidator<InserirGeneroRequestApiModel>
{
    public InserirGeneroRequestValidator()
    {
        RuleFor(x => x.Nome)
            .Must(nome => !string.IsNullOrWhiteSpace(nome))
            .WithMessage("Informe o nome do gênero.")
            .MaximumLength(100)
            .WithMessage("O nome deve ter no máximo 100 caracteres.");
    }
}

public sealed class AlterarGeneroRequestValidator : AbstractValidator<AlterarGeneroRequestApiModel>
{
    public AlterarGeneroRequestValidator()
    {
        RuleFor(x => x.Nome)
            .Must(nome => !string.IsNullOrWhiteSpace(nome))
            .WithMessage("Informe o nome do gênero.")
            .MaximumLength(100)
            .WithMessage("O nome deve ter no máximo 100 caracteres.");
    }
}
