public enum CodigoError
{
	Ninguno,
	ValidacionFallida,
	NoEncontrado,
	Duplicado,
	Solapamiento,
	FechaInvalida,
	TransicionInvalida,
	FalloEscritura
}

public sealed record Resultado(bool Exito, CodigoError Codigo, string Mensaje);

public sealed record Resultado<T>(bool Exito, CodigoError Codigo, string Mensaje, T Valor);
