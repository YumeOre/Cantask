using System;
using System.Collections.Generic;

public sealed class EstadoSesion
{
	public Guid? UltimoProyectoId { get; set; }
	public Guid? CategoriaPausadaId { get; set; }
	public DateTimeOffset UltimoLatidoUtc { get; set; }
	public ModoVisual ModoVisual { get; set; } = ModoVisual.NeoCyberRetro;
	public Dictionary<Guid, List<EstadoVentana>> VentanasPorProyecto { get; set; } = new();
}
