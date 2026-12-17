#nullable enable
using System;

public sealed class Pensamiento
{
	public Guid Id { get; init; }
	public Guid ProyectoId { get; init; }
	public TipoPensamiento Tipo { get; init; } = TipoPensamiento.Idea;
	public string Titulo { get; init; } = string.Empty;
	public string Contenido { get; init; } = string.Empty;
	public string? Url { get; init; }
	public DateTimeOffset? CompletadoEnUtc { get; init; }
	public DateTimeOffset CreadoEnUtc { get; init; }
	public DateTimeOffset ModificadoEnUtc { get; init; }
	public DateTimeOffset? ArchivadoEnUtc { get; init; }
}
