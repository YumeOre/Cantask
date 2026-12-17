using System;

public sealed class CategoriaTiempo
{
	public Guid Id { get; init; }
	public string Nombre { get; init; } = string.Empty;
	public int Orden { get; init; }
	public DateTimeOffset? ArchivadoEnUtc { get; init; }
}
