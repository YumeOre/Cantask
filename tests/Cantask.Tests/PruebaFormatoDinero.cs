using Xunit;

public sealed class PruebaFormatoDinero
{
	[Theory]
	[InlineData(0L, "$0.00")]
	[InlineData(12345L, "$123.45")]
	[InlineData(123456L, "$1,234.56")]
	[InlineData(-12345L, "-$123.45")]
	[InlineData(long.MaxValue, "$92,233,720,368,547,758.07")]
	[InlineData(long.MinValue, "-$92,233,720,368,547,758.08")]
	public void FormateaCentavosComoPesosMexicanos(long centavos, string esperado)
	{
		Assert.Equal(esperado, FormatoDinero.Formatear(centavos));
	}
}
