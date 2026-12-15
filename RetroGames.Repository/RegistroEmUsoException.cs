namespace RetroGames.Repository;

public sealed class RegistroEmUsoException : Exception
{
    public RegistroEmUsoException(Exception innerException)
        : base("O registro possui relacionamentos que impedem sua exclusao.", innerException)
    {
    }
}