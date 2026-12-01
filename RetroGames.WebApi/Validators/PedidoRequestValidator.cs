using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

public sealed class PedidoRequestValidator : AbstractValidator<PedidoRequestApiModel>
{
    public PedidoRequestValidator()
    {
        RuleFor(x => x.Itens).NotNull().NotEmpty().WithMessage("Adicione pelo menos um jogo ao pedido.")
            .Must(itens => itens == null || itens.Select(i => i.IdJogo).Distinct().Count() == itens.Count)
            .WithMessage("Cada jogo deve aparecer apenas uma vez no pedido.");
        RuleForEach(x => x.Itens).SetValidator(new ItemPedidoRequestValidator());
    }
}

public sealed class ItemPedidoRequestValidator : AbstractValidator<ItemPedidoRequestApiModel>
{
    public ItemPedidoRequestValidator()
    {
        RuleFor(x => x.IdJogo).GreaterThan(0).WithMessage("Selecione um jogo válido.");
        RuleFor(x => x.Quantidade).InclusiveBetween(1, 10).WithMessage("A quantidade deve estar entre 1 e 10.");
    }
}