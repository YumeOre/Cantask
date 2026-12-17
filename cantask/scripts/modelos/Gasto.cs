using System;

public sealed class Gasto
{
	public Guid Id { get; init; }
	public long ImporteCentavos { get; init; }
	public string Descripcion { get; init; } = string.Empty;
	public string Fecha { get; init; } = string.Empty;
	public DateTimeOffset CreadoEnUtc { get; init; }
	public DateTimeOffset? AnuladoEnUtc { get; init; }
}
