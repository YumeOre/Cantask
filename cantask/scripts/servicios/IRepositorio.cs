using System;
using System.Collections.Generic;

// Contrato de acceso a datos. Hoy lo cumple una clase en memoria;
// mañana, una que hable con el backend.
public interface IRepositorio
{
	IReadOnlyList<Proyecto> ObtenerProyectos();
	IReadOnlyList<Pensamiento> ObtenerPensamientos(Guid proyectoId);
	IReadOnlyList<DefinicionMascota> ObtenerMascotas();
	DefinicionMascota ObtenerMascota(string id);
}
