namespace RetroGames.Repository;

public sealed class RegistroDuplicadoException : Exception
{
    public RegistroDuplicadoException(Exception innerException)
        : base("Um registro com valor único informado já existe.", innerException)
    {
    }
}
