namespace RetroGames.Services;

public sealed class SolicitarItemPedidoServiceModel
{
    public int IdJogo { get; set; }
    public int Quantidade { get; set; }
}

public sealed class ItemPedidoDetalheServiceModel
{
    public int IdJogo { get; set; }
    public string NomeJogo { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
}

public sealed class PedidoDetalheServiceModel
{
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public DateTime DataPedido { get; set; }
    public decimal Total { get; set; }
    public int IdSituacaoPedido { get; set; }
    public string Situacao { get; set; } = string.Empty;
    public List<ItemPedidoDetalheServiceModel> Itens { get; set; } = new();
}
