using System;

public sealed class NotaDatos
{
	public Guid Id { get; init; }
	public Guid? ProyectoId { get; init; }
	public string Texto { get; init; } = string.Empty;
	public DateTimeOffset CreadaEnUtc { get; init; }
	public DateTimeOffset ModificadaEnUtc { get; init; }
	public Guid? ConvertidaEnId { get; init; }
	public DateTimeOffset? ArchivadoEnUtc { get; init; }
}
