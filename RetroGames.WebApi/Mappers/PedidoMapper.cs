using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class PedidoMapper
{
    public static PedidoResponseApiModel ParaResponse(this PedidoDetalheServiceModel pedido) => new()
    {
        Id = pedido.Id,
        IdUsuario = pedido.IdUsuario,
        DataPedido = pedido.DataPedido,
        Total = pedido.Total,
        IdSituacaoPedido = pedido.IdSituacaoPedido,
        Situacao = pedido.Situacao,
        Itens = pedido.Itens.Select(i => new ItemPedidoResponseApiModel
        {
            IdJogo = i.IdJogo,
            NomeJogo = i.NomeJogo,
            Quantidade = i.Quantidade,
            ValorUnitario = i.ValorUnitario
        }).ToList()
    };
}
