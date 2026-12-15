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
		_mascotas.Add(new DefinicionMascota { Id = "conejo", Nombre = "Conejo", ColorMarcador = new Color("#E8E8E8") });
		_mascotas.Add(new DefinicionMascota { Id = "zorro", Nombre = "Zorro", ColorMarcador = new Color("#D9824B") });
		_mascotas.Add(new DefinicionMascota { Id = "rana", Nombre = "Rana", ColorMarcador = new Color("#7FB069") });

		_proyectos.Add(new Proyecto { Id = "p1", Nombre = "Novela", MascotaId = "conejo", Ciclo = CicloVital.Creciendo, Vitalidad = 80 });
		_proyectos.Add(new Proyecto { Id = "p2", Nombre = "Juego", MascotaId = "zorro", Ciclo = CicloVital.Germinando, Vitalidad = 45 });
		_proyectos.Add(new Proyecto { Id = "p3", Nombre = "Tesis", MascotaId = "rana", Ciclo = CicloVital.Hibernando, Vitalidad = 20 });

		// Árbol de ejemplo para "Novela" (forma parecida al boceto 2)
		Agregar("p1", "n1", null, "Personajes", TipoPensamiento.Concept);
		Agregar("p1", "n2", "n1", "Protagonista", TipoPensamiento.Idea);
		Agregar("p1", "n3", "n1", "Antagonista", TipoPensamiento.Idea);
		Agregar("p1", "n4", null, "Trama", TipoPensamiento.Concept);
		Agregar("p1", "n5", "n4", "¿Cómo termina?", TipoPensamiento.Question);
		Agregar("p1", "n6", "n4", "Escribir capítulo 1", TipoPensamiento.Task);
		Agregar("p1", "n7", "n4", "Referencias de estilo", TipoPensamiento.Resource);

		Agregar("p2", "m1", null, "Mecánicas", TipoPensamiento.Concept);
		Agregar("p2", "m2", "m1", "Salto doble", TipoPensamiento.Idea);
		Agregar("p2", "m3", null, "Prototipo", TipoPensamiento.Task);

		Agregar("p3", "t1", null, "Marco teórico", TipoPensamiento.Concept);
		Agregar("p3", "t2", "t1", "Fuentes", TipoPensamiento.Resource);
	}

	private void Agregar(string proyectoId, string id, string padreId, string titulo, TipoPensamiento tipo)
	{
		_pensamientos.Add(new Pensamiento
		{
			Id = id, ProyectoId = proyectoId, PadreId = padreId, Titulo = titulo, Tipo = tipo
		});
	}

	public IReadOnlyList<Proyecto> ObtenerProyectos() => _proyectos;

	public IReadOnlyList<Pensamiento> ObtenerPensamientos(string proyectoId)
		=> _pensamientos.Where(p => p.ProyectoId == proyectoId).ToList();

	public IReadOnlyList<DefinicionMascota> ObtenerMascotas() => _mascotas;

	public DefinicionMascota ObtenerMascota(string id) => _mascotas.FirstOrDefault(m => m.Id == id);
}