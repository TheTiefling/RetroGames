namespace RetroGames.WebApi.ApiModels;

public class RetroGamesResponseApiModel<T>
{
    public string Code { get; set; } = ResponseCodes.SUCESSO;
    public string? Message { get; set; }
    public T? Data { get; set; }

    public RetroGamesResponseApiModel() { }

    public RetroGamesResponseApiModel(T data, string? message = null)
    {
        Data = data;
        Message = message;
    }
}
