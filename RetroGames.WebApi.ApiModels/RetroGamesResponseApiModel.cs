using System.Text.Json.Serialization;

namespace RetroGames.WebApi.ApiModels;

public class RetroGamesResponseApiModel
{
    [JsonPropertyName("responseCode")]
    [JsonPropertyOrder(0)]
    public int ResponseCode { get; set; } = ResponseCodes.SUCESSO.Code;

    [JsonPropertyName("errorMessage")]
    [JsonPropertyOrder(2)]
    public string? ErrorMessage { get; set; }

    public RetroGamesResponseApiModel() { }

    public RetroGamesResponseApiModel(int responseCode, string? errorMessage = null)
    {
        ResponseCode = responseCode;
        ErrorMessage = errorMessage;
    }
}

public class RetroGamesResponseApiModel<T> : RetroGamesResponseApiModel
{
    [JsonPropertyName("data")]
    [JsonPropertyOrder(1)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; set; }

    public RetroGamesResponseApiModel() { }

    public RetroGamesResponseApiModel(T data, string? errorMessage = null)
        : base(ResponseCodes.SUCESSO.Code, errorMessage)
    {
        Data = data;
    }
}