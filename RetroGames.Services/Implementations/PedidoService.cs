using System.Transactions;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public sealed class PedidoService : IPedidoService
{
    private readonly IRepositorySet _repositorio;
    private readonly IUsuarioAtualService _usuarioAtual;

    public PedidoService(IRepositorySet repositorio, IUsuarioAtualService usuarioAtual)
    {
        _repositorio = repositorio;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<PedidoDetalheServiceModel> FinalizarAsync(IReadOnlyCollection<SolicitarItemPedidoServiceModel> itens)
    {
        var idUsuario = _usuarioAtual.UsuarioId ?? throw new InvalidOperationException("É necessário estar autenticado para comprar.");
        if (itens is null || itens.Count == 0 || itens.Any(i => i.IdJogo <= 0 || i.Quantidade is < 1 or > 10)
            || itens.Select(i => i.IdJogo).Distinct().Count() != itens.Count)
            throw new ArgumentException("O pedido deve conter jogos únicos e quantidades entre 1 e 10.", nameof(itens));

        using var transacao = new TransactionScope(TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);

        var jogosComprados = new List<(Jogo Jogo, int Quantidade)>();
        foreach (var item in itens)
        {
            var jogo = await _repositorio.Jogo.BuscarPorIdAsync(item.IdJogo);
            if (jogo is null || !jogo.Ativo)
                throw new BusinessRuleException(BusinessErrors.JOGO_INDISPONIVEL);
            if (jogo.Estoque < item.Quantidade)
                throw new BusinessRuleException(BusinessErrors.ESTOQUE_INSUFICIENTE);
            if (!await _repositorio.Jogo.BaixarEstoqueAsync(jogo.Id, item.Quantidade))
            {
                var jogoAtual = await _repositorio.Jogo.BuscarPorIdAsync(jogo.Id);
                if (jogoAtual is null || !jogoAtual.Ativo)
                    throw new BusinessRuleException(BusinessErrors.JOGO_INDISPONIVEL);
                throw new BusinessRuleException(BusinessErrors.ESTOQUE_INSUFICIENTE);
            }
            jogosComprados.Add((jogo, item.Quantidade));
        }

        var total = jogosComprados.Sum(x => x.Jogo.Preco * x.Quantidade);
        var pedido = new Pedido
        {
            DataPedido = DateTime.UtcNow,
            Total = total,
            IdUsuario = idUsuario,
            IdSituacaoPedido = SituacaoPedidoIds.Pendente
        };
        pedido.Id = await _repositorio.Pedido.InserirAsync(pedido);

        var itensResponse = new List<ItemPedidoDetalheServiceModel>();
        foreach (var comprado in jogosComprados)
        {
            await _repositorio.ItemPedido.InserirAsync(new ItemPedido
            {
                IdPedido = pedido.Id,
                IdJogo = comprado.Jogo.Id,
                Quantidade = comprado.Quantidade,
                ValorUnitario = comprado.Jogo.Preco
            });
            itensResponse.Add(new ItemPedidoDetalheServiceModel
            {
                IdJogo = comprado.Jogo.Id,
                NomeJogo = comprado.Jogo.Nome,
                Quantidade = comprado.Quantidade,
                ValorUnitario = comprado.Jogo.Preco
            });
        }
        transacao.Complete();
        return new PedidoDetalheServiceModel
        {
            Id = pedido.Id,
            DataPedido = pedido.DataPedido,
            Total = pedido.Total,
            Situacao = "Pendente",
            Itens = itensResponse
        };
    }

    public async Task<List<PedidoDetalheServiceModel>> ListarMeusAsync()
    {
        var idUsuario = _usuarioAtual.UsuarioId ?? throw new InvalidOperationException("É necessário estar autenticado.");
        var pedidos = await _repositorio.Pedido.ListarPorUsuarioAsync(idUsuario);
        if (pedidos.Count == 0) return new List<PedidoDetalheServiceModel>();

        var itens = await _repositorio.ItemPedido.ListarPorPedidosAsync(pedidos.Select(p => p.Id).ToList());
        var idsJogos = itens.Select(i => i.IdJogo).Distinct().ToList();
        var jogos = idsJogos.Count == 0
            ? new List<Jogo>()
            : (await _repositorio.Jogo.ListarAsync(idsJogos: idsJogos, incluirInativos: true, pagina: 1, tamanhoPagina: idsJogos.Count)).Jogos;
        var nomesJogos = jogos.ToDictionary(j => j.Id, j => j.Nome);
        var situacoes = (await _repositorio.SituacaoPedido.ListarTodosAsync()).ToDictionary(s => s.Id, s => s.Descricao);
        var itensPorPedido = itens.GroupBy(i => i.IdPedido).ToDictionary(g => g.Key, g => g.ToList());

        return pedidos.Select(p => new PedidoDetalheServiceModel
        {
            Id = p.Id,
            DataPedido = p.DataPedido,
            Total = p.Total,
            Situacao = situacoes.GetValueOrDefault(p.IdSituacaoPedido, "Indefinida"),
            Itens = itensPorPedido.GetValueOrDefault(p.Id, new List<ItemPedido>()).Select(i => new ItemPedidoDetalheServiceModel
            {
                IdJogo = i.IdJogo,
                NomeJogo = nomesJogos.GetValueOrDefault(i.IdJogo, $"Jogo #{i.IdJogo}"),
                Quantidade = i.Quantidade,
                ValorUnitario = i.ValorUnitario
            }).ToList()
        }).ToList();
    }
}