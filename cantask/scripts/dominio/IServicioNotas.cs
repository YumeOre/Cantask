using System;
using System.Collections.Generic;

public interface IServicioNotas
{
	IReadOnlyList<NotaDatos> Listar(Guid? proyectoActualId, bool incluirArchivadas);
	Resultado<NotaDatos> Crear(Guid? proyectoId, string texto);
	Resultado Editar(Guid id, string texto, Guid? proyectoId);
	Resultado Archivar(Guid id);
	Resultado Restaurar(Guid id);
}
