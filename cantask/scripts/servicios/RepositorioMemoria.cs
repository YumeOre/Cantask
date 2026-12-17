using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// TEMPORAL: datos falsos en memoria. Nada se guarda al cerrar.
public sealed class RepositorioMemoria : IRepositorio
{
	private readonly List<Proyecto> _proyectos = new();
	private readonly List<Pensamiento> _pensamientos = new();
	private readonly List<DefinicionMascota> _mascotas = new();

	public RepositorioMemoria()
	{
		_mascotas.Add(new DefinicionMascota { Id = "conejo", Nombre = "Conejo", ColorHex = "#E8E8E8" });
		_mascotas.Add(new DefinicionMascota { Id = "zorro", Nombre = "Zorro", ColorHex = "#D9824B" });
		_mascotas.Add(new DefinicionMascota { Id = "rana", Nombre = "Rana", ColorHex = "#7FB069" });

		Guid novelaId = Guid.Parse("00000000-0000-0000-0000-000000000001");
		Guid juegoId = Guid.Parse("00000000-0000-0000-0000-000000000002");
		Guid tesisId = Guid.Parse("00000000-0000-0000-0000-000000000003");
		_proyectos.Add(new Proyecto { Id = novelaId, Nombre = "Novela", Etapa = CicloVital.Creciendo });
		_proyectos.Add(new Proyecto { Id = juegoId, Nombre = "Juego", Etapa = CicloVital.Germinando });
		_proyectos.Add(new Proyecto { Id = tesisId, Nombre = "Tesis", Etapa = CicloVital.Hibernando });

		Agregar(novelaId, "Personajes", TipoPensamiento.Concepto);
		Agregar(novelaId, "Protagonista", TipoPensamiento.Idea);
		Agregar(novelaId, "Antagonista", TipoPensamiento.Idea);
		Agregar(novelaId, "Trama", TipoPensamiento.Concepto);
		Agregar(novelaId, "¿Cómo termina?", TipoPensamiento.Pregunta);
		Agregar(novelaId, "Escribir capítulo 1", TipoPensamiento.Tarea);
		Agregar(novelaId, "Referencias de estilo", TipoPensamiento.Recurso);

		Agregar(juegoId, "Mecánicas", TipoPensamiento.Concepto);
		Agregar(juegoId, "Salto doble", TipoPensamiento.Idea);
		Agregar(juegoId, "Prototipo", TipoPensamiento.Tarea);

		Agregar(tesisId, "Marco teórico", TipoPensamiento.Concepto);
		Agregar(tesisId, "Fuentes", TipoPensamiento.Recurso);
	}

	private void Agregar(Guid proyectoId, string titulo, TipoPensamiento tipo)
	{
		_pensamientos.Add(new Pensamiento
		{
			Id = Guid.NewGuid(),
			ProyectoId = proyectoId,
			Titulo = titulo,
			Tipo = tipo
		});
	}

	public IReadOnlyList<Proyecto> ObtenerProyectos() => _proyectos;

	public IReadOnlyList<Pensamiento> ObtenerPensamientos(Guid proyectoId)
		=> _pensamientos.Where(p => p.ProyectoId == proyectoId).ToList();

	public IReadOnlyList<DefinicionMascota> ObtenerMascotas() => _mascotas;

	public DefinicionMascota ObtenerMascota(string id) => _mascotas.FirstOrDefault(m => m.Id == id);
}
