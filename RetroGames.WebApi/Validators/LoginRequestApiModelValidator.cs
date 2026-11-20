using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

public sealed class LoginRequestApiModelValidator : AbstractValidator<LoginRequestApiModel>
{
    public LoginRequestApiModelValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150);
        RuleFor(x => x.Senha).NotEmpty().MaximumLength(200);
    }
}