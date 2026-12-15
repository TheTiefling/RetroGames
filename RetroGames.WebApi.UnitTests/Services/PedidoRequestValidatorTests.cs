using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Validators;

namespace RetroGames.WebApi.UnitTests.Services;

public sealed class PedidoRequestValidatorTests
{
    private readonly PedidoRequestValidator _validator = new();

    [Fact]
    public void Validar_ComPedidoSemItens_RetornaErro()
    {
        var resultado = _validator.Validate(new PedidoRequestApiModel());
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Validar_ComQuantidadeAcimaDeDez_RetornaErro()
    {
        var resultado = _validator.Validate(new PedidoRequestApiModel
        {
            Itens = new() { new ItemPedidoRequestApiModel { IdJogo = 1, Quantidade = 11 } }
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Validar_ComQuantidadeZero_RetornaErro()
    {
        var resultado = _validator.Validate(new PedidoRequestApiModel
        {
            Itens = new() { new ItemPedidoRequestApiModel { IdJogo = 1, Quantidade = 0 } }
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Validar_ComIdDeJogoInvalido_RetornaErro()
    {
        var resultado = _validator.Validate(new PedidoRequestApiModel
        {
            Itens = new() { new ItemPedidoRequestApiModel { IdJogo = 0, Quantidade = 1 } }
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Validar_ComJogoDuplicado_RetornaErro()
    {
        var resultado = _validator.Validate(new PedidoRequestApiModel
        {
            Itens = new()
            {
                new ItemPedidoRequestApiModel { IdJogo = 1, Quantidade = 1 },
                new ItemPedidoRequestApiModel { IdJogo = 1, Quantidade = 2 }
            }
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Validar_ComPedidoValido_RetornaSucesso()
    {
        var resultado = _validator.Validate(new PedidoRequestApiModel
        {
            Itens = new()
            {
                new ItemPedidoRequestApiModel { IdJogo = 1, Quantidade = 1 },
                new ItemPedidoRequestApiModel { IdJogo = 2, Quantidade = 10 }
            }
        });
        Assert.True(resultado.IsValid);
    }
}
