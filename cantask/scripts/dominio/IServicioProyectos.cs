using System;
using System.Collections.Generic;

public interface IServicioProyectos
{
	IReadOnlyList<Proyecto> Listar(bool incluirArchivados);
	Resultado<Proyecto> Crear(string nombre, string descripcion);
	Resultado Editar(Guid id, string nombre, string descripcion);
	Resultado CambiarEtapa(Guid id, CicloVital etapa);
	Resultado Archivar(Guid id);
	Resultado Restaurar(Guid id);
	Resultado Abrir(Guid id);
	IndicadorActividad ObtenerIndicador(Guid id);
}
