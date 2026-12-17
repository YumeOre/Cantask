using System;

public sealed class IntervaloTiempo
{
	public Guid Id { get; init; }
	public Guid CategoriaId { get; init; }
	public DateTimeOffset InicioUtc { get; init; }
	public DateTimeOffset? FinUtc { get; init; }
	public DateTimeOffset? AnuladoEnUtc { get; init; }
}
