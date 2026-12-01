using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class PedidoMapper
{
    public static PedidoResponseApiModel ParaResponse(this PedidoDetalheServiceModel pedido) => new()
    {
        Id = pedido.Id,
        DataPedido = pedido.DataPedido,
        Total = pedido.Total,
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