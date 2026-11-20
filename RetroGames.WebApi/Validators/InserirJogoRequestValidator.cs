using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

public class InserirJogoRequestValidator : AbstractValidator<InserirJogoRequestApiModel>
{
    public InserirJogoRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome do jogo é obrigatório.");

        RuleFor(x => x.AnoLancamento)
            .GreaterThan(0).WithMessage("O ano de lançamento deve ser válido.");

        RuleFor(x => x.Preco)
            .GreaterThanOrEqualTo(0).WithMessage("O preço não pode ser negativo.");

        RuleFor(x => x.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");

        RuleFor(x => x.IdPlataforma)
            .GreaterThan(0).WithMessage("Informe uma plataforma válida.");

        RuleFor(x => x.IdCondicaoJogo)
            .GreaterThan(0).WithMessage("Informe uma condição válida.");

        RuleFor(x => x.IdsGeneros)
            .NotEmpty().WithMessage("Informe pelo menos um gênero.");

        RuleForEach(x => x.IdsGeneros)
            .GreaterThan(0).WithMessage("Os gêneros informados devem ser válidos.");
    }
}