using System;
using System.Collections.Generic;

public sealed class EstadoSesion
{
	public Guid? UltimoProyectoId { get; init; }
	public Guid? CategoriaPausadaId { get; init; }
	public DateTimeOffset UltimoLatidoUtc { get; init; }
	public ModoVisual ModoVisual { get; init; } = ModoVisual.NeoCyberRetro;
	public Dictionary<Guid, List<EstadoVentana>> VentanasPorProyecto { get; init; } = new();
}
