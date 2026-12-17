using System;
using System.Collections.Generic;

public interface IServicioEstado
{
	ModoVisual ObtenerModo();
	Resultado GuardarModo(ModoVisual modo);
	Guid? ObtenerUltimoProyecto();
	IReadOnlyList<EstadoVentana> ObtenerVentanas(Guid proyectoId);
	Resultado GuardarVentana(Guid proyectoId, EstadoVentana ventana);
}
