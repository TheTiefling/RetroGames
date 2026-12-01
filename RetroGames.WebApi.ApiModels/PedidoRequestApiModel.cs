namespace RetroGames.WebApi.ApiModels;

public sealed class PedidoRequestApiModel
{
    public List<ItemPedidoRequestApiModel> Itens { get; set; } = new();
}

public sealed class ItemPedidoRequestApiModel
{
    public int IdJogo { get; set; }
    public int Quantidade { get; set; }
}