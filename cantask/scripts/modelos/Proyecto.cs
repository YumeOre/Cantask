using System;

public sealed class Proyecto
{
	public Guid Id { get; init; }
	public string Nombre { get; init; } = string.Empty;
	public string Descripcion { get; init; } = string.Empty;
	public CicloVital Etapa { get; init; } = CicloVital.Germinando;
	public DateTimeOffset CreadoEnUtc { get; init; }
	public DateTimeOffset UltimaInteraccionUtc { get; init; }
	public DateTimeOffset? ArchivadoEnUtc { get; init; }
}
