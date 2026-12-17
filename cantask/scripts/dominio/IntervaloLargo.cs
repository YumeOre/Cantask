using System;

public sealed record IntervaloLargo(
	Guid IntervaloId,
	DateTimeOffset InicioUtc,
	DateTimeOffset UltimoLatidoUtc);
