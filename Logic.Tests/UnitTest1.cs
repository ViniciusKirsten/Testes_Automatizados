using Xunit;

public class KataTests
{
    [Fact]
    public void Double_DeveDobrarONumero()
    {
        var resultado = Kata.Double(2);
        Assert.Equal(4, resultado);
    }
}