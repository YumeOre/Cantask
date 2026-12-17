#nullable enable
using System;
using System.Collections.Generic;

public interface IServicioPensamientos
{
	IReadOnlyList<Pensamiento> Listar(Guid proyectoId, bool incluirArchivados);
	IReadOnlyList<Pensamiento> Buscar(string texto, Guid? proyectoId, bool incluirArchivados);
	Resultado<Pensamiento> Crear(Guid proyectoId, TipoPensamiento tipo, string titulo, string contenido, string? url);
	Resultado Editar(Guid id, TipoPensamiento tipo, string titulo, string contenido, string? url);
	Resultado MarcarCompletado(Guid id, bool completado);
	Resultado Archivar(Guid id);
	Resultado Restaurar(Guid id);
	Resultado<Pensamiento> ConvertirNota(Guid notaId, Guid proyectoId, TipoPensamiento tipo);
	bool EsUrlAbrible(string? url);
	IReadOnlyList<VistaRelacion> ListarRelaciones(Guid pensamientoId);
	Resultado<Relacion> AgregarRelacion(Guid origenId, Guid destinoId, TipoRelacion tipo);
	Resultado QuitarRelacion(Guid relacionId);
}
