using System;

public sealed class Relacion
{
	public Guid Id { get; init; }
	public Guid OrigenId { get; init; }
	public Guid DestinoId { get; init; }
	public TipoRelacion Tipo { get; init; } = TipoRelacion.Vinculo;
	public DateTimeOffset CreadaEnUtc { get; init; }
}
