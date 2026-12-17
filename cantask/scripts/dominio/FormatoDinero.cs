using System;
using System.Globalization;

public static class FormatoDinero
{
	public static string Formatear(long centavos)
	{
		decimal importe = Math.Abs(centavos / 100m);
		string importeFormateado = importe.ToString("#,##0.00", CultureInfo.InvariantCulture);
		return centavos < 0 ? $"-${importeFormateado}" : $"${importeFormateado}";
	}
}
