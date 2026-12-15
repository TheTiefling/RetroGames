using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Validators;

namespace RetroGames.WebApi.UnitTests.Services;

public sealed class JogoRequestValidatorTests
{
    [Fact]
    public void Inserir_PrecoZero_DeveSerInvalido()
    {
        var resultado = new InserirJogoRequestValidator().Validate(new InserirJogoRequestApiModel
        {
            Nome = "Teste", AnoLancamento = 1990, Preco = 0, Estoque = 1,
            IdPlataforma = 1, IdCondicaoJogo = 1, IdsGeneros = new() { 1 }
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Inserir_AnoForaDaFaixa_DeveSerInvalido()
    {
        var resultado = new InserirJogoRequestValidator().Validate(new InserirJogoRequestApiModel
        {
            Nome = "Teste", AnoLancamento = 2101, Preco = 10, Estoque = 1,
            IdPlataforma = 1, IdCondicaoJogo = 1, IdsGeneros = new() { 1 }
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Inserir_EstoqueNegativo_DeveSerInvalido()
    {
        var resultado = new InserirJogoRequestValidator().Validate(new InserirJogoRequestApiModel
        {
            Nome = "Teste", AnoLancamento = 1990, Preco = 10, Estoque = -1,
            IdPlataforma = 1, IdCondicaoJogo = 1, IdsGeneros = new() { 1 }
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Inserir_SemGenero_DeveSerInvalido()
    {
        var resultado = new InserirJogoRequestValidator().Validate(new InserirJogoRequestApiModel
        {
            Nome = "Teste", AnoLancamento = 1990, Preco = 10, Estoque = 1,
            IdPlataforma = 1, IdCondicaoJogo = 1, IdsGeneros = new()
        });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Alterar_PrecoPositivoEAnoValido_DeveSerValido()
    {
        var resultado = new AlterarJogoRequestValidator().Validate(new AlterarJogoRequestApiModel
        {
            Nome = "Teste", AnoLancamento = 1990, Preco = 0.01m, Estoque = 0,
            IdPlataforma = 1, IdCondicaoJogo = 1, IdsGeneros = new() { 1 }
        });
        Assert.True(resultado.IsValid);
    }
}
