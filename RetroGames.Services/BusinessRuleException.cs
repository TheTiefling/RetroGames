namespace RetroGames.Services;

public sealed class BusinessRuleException : Exception
{
    public BusinessError Erro { get; }

    public BusinessRuleException(BusinessError erro)
        : base(erro.DefaultMessage)
    {
        Erro = erro;
    }
}