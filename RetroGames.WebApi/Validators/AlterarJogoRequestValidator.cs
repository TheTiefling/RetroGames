using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

public sealed class AlterarJogoRequestValidator : AbstractValidator<AlterarJogoRequestApiModel>
{
    public AlterarJogoRequestValidator()
    {
        RuleFor(x => x.Nome)
            .Must(nome => !string.IsNullOrWhiteSpace(nome))
            .WithMessage("O nome do jogo é obrigatório.")
            .MaximumLength(150).WithMessage("O nome deve ter no máximo 150 caracteres.");
        RuleFor(x => x.Descricao)
            .MaximumLength(1000).WithMessage("A descrição deve ter no máximo 1000 caracteres.");
        RuleFor(x => x.AnoLancamento)
            .InclusiveBetween(1970, 2100)
            .WithMessage("O ano de lançamento deve estar entre 1970 e 2100.");
        RuleFor(x => x.Preco)
            .GreaterThan(0)
            .WithMessage("O preço deve ser maior que zero.");
        RuleFor(x => x.Estoque)
            .GreaterThanOrEqualTo(0)
            .WithMessage("O estoque não pode ser negativo.");
        RuleFor(x => x.IdPlataforma)
            .GreaterThan(0)
            .WithMessage("Informe uma plataforma válida.");
        RuleFor(x => x.IdCondicaoJogo)
            .GreaterThan(0)
            .WithMessage("Informe uma condição válida.");
        RuleFor(x => x.IdsGeneros)
            .NotNull().NotEmpty()
            .WithMessage("Informe pelo menos um gênero.");
        RuleForEach(x => x.IdsGeneros)
            .GreaterThan(0)
            .WithMessage("Os gêneros informados devem ser válidos.");
    }
}
