using System;
using System.Collections.Generic;
using System.Linq;

public sealed class ServicioProyectos : IServicioProyectos
{
	private const int LongitudMaximaNombre = 200;
	private const int LongitudMaximaDescripcion = 20000;
	private static readonly TimeSpan LimiteActividad = TimeSpan.FromDays(14);
	private readonly IRepositorio _repositorio;
	private readonly IReloj _reloj;

	public ServicioProyectos(IRepositorio repositorio, IReloj reloj)
	{
		_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		_reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
	}

	public IReadOnlyList<Proyecto> Listar(bool incluirArchivados)
	{
		Proyecto[] proyectos = _repositorio.Datos.Proyectos
			.Where(proyecto => incluirArchivados || proyecto.ArchivadoEnUtc == null)
			.OrderByDescending(proyecto => proyecto.UltimaInteraccionUtc)
			.ThenByDescending(proyecto => proyecto.CreadoEnUtc)
			.Select(CopiarProyecto)
			.ToArray();
		return Array.AsReadOnly(proyectos);
	}

	public Resultado<Proyecto> Crear(string nombre, string descripcion)
	{
		if (!ValidarNombre(nombre, out string nombreNormalizado, out Resultado errorNombre))
			return new Resultado<Proyecto>(false, errorNombre.Codigo, errorNombre.Mensaje, null);
		if (!ValidarDescripcion(descripcion, out string descripcionNormalizada, out Resultado errorDescripcion))
			return new Resultado<Proyecto>(false, errorDescripcion.Codigo, errorDescripcion.Mensaje, null);

		DateTimeOffset ahora = _reloj.AhoraUtc;
		var proyecto = new Proyecto
		{
			Id = Guid.NewGuid(),
			Nombre = nombreNormalizado,
			Descripcion = descripcionNormalizada,
			Etapa = CicloVital.Germinando,
			CreadoEnUtc = ahora,
			UltimaInteraccionUtc = ahora,
			ArchivadoEnUtc = null
		};

		Resultado escritura = _repositorio.Aplicar(datos => datos.Proyectos.Add(CopiarProyecto(proyecto)));
		return escritura.Exito
			? new Resultado<Proyecto>(true, CodigoError.Ninguno, string.Empty, CopiarProyecto(proyecto))
			: new Resultado<Proyecto>(false, escritura.Codigo, escritura.Mensaje, null);
	}

	public Resultado Editar(Guid id, string nombre, string descripcion)
	{
		if (!ValidarNombre(nombre, out string nombreNormalizado, out Resultado errorNombre))
			return errorNombre;
		if (!ValidarDescripcion(descripcion, out string descripcionNormalizada, out Resultado errorDescripcion))
			return errorDescripcion;

		Proyecto proyecto = Buscar(id);
		if (proyecto == null)
			return NoEncontrado();
		if (proyecto.ArchivadoEnUtc != null)
			return TransicionInvalida("No se puede editar un proyecto archivado.");

		return AplicarAProyecto(id, copia => new Proyecto
		{
			Id = copia.Id,
			Nombre = nombreNormalizado,
			Descripcion = descripcionNormalizada,
			Etapa = copia.Etapa,
			CreadoEnUtc = copia.CreadoEnUtc,
			UltimaInteraccionUtc = copia.UltimaInteraccionUtc,
			ArchivadoEnUtc = copia.ArchivadoEnUtc
		});
	}

	public Resultado CambiarEtapa(Guid id, CicloVital etapa)
	{
		if (!Enum.IsDefined(etapa))
			return ValidacionFallida("La etapa del proyecto no es válida.");

		Proyecto proyecto = Buscar(id);
		if (proyecto == null)
			return NoEncontrado();
		if (proyecto.ArchivadoEnUtc != null)
			return TransicionInvalida("No se puede cambiar la etapa de un proyecto archivado.");
		if (proyecto.Etapa == etapa)
			return Exito();

		return AplicarAProyecto(id, copia => new Proyecto
		{
			Id = copia.Id,
			Nombre = copia.Nombre,
			Descripcion = copia.Descripcion,
			Etapa = etapa,
			CreadoEnUtc = copia.CreadoEnUtc,
			UltimaInteraccionUtc = copia.UltimaInteraccionUtc,
			ArchivadoEnUtc = copia.ArchivadoEnUtc
		});
	}

	public Resultado Archivar(Guid id)
	{
		Proyecto proyecto = Buscar(id);
		if (proyecto == null)
			return NoEncontrado();
		if (proyecto.ArchivadoEnUtc != null)
			return TransicionInvalida("El proyecto ya está archivado.");

		DateTimeOffset ahora = _reloj.AhoraUtc;
		return AplicarAProyecto(id, copia => new Proyecto
		{
			Id = copia.Id,
			Nombre = copia.Nombre,
			Descripcion = copia.Descripcion,
			Etapa = copia.Etapa,
			CreadoEnUtc = copia.CreadoEnUtc,
			UltimaInteraccionUtc = copia.UltimaInteraccionUtc,
			ArchivadoEnUtc = ahora
		});
	}

	public Resultado Restaurar(Guid id)
	{
		Proyecto proyecto = Buscar(id);
		if (proyecto == null)
			return NoEncontrado();
		if (proyecto.ArchivadoEnUtc == null)
			return TransicionInvalida("El proyecto no está archivado.");

		return AplicarAProyecto(id, copia => new Proyecto
		{
			Id = copia.Id,
			Nombre = copia.Nombre,
			Descripcion = copia.Descripcion,
			Etapa = copia.Etapa,
			CreadoEnUtc = copia.CreadoEnUtc,
			UltimaInteraccionUtc = copia.UltimaInteraccionUtc,
			ArchivadoEnUtc = null
		});
	}

	public Resultado Abrir(Guid id)
	{
		Proyecto proyecto = Buscar(id);
		if (proyecto == null)
			return NoEncontrado();
		if (proyecto.ArchivadoEnUtc != null)
			return TransicionInvalida("No se puede abrir un proyecto archivado.");

		DateTimeOffset ahora = _reloj.AhoraUtc;
		return _repositorio.Aplicar(datos =>
		{
			int indice = datos.Proyectos.FindIndex(copia => copia.Id == id);
			if (indice < 0 || datos.Proyectos[indice].ArchivadoEnUtc != null)
				return;

			Proyecto copia = datos.Proyectos[indice];
			datos.Proyectos[indice] = new Proyecto
			{
				Id = copia.Id,
				Nombre = copia.Nombre,
				Descripcion = copia.Descripcion,
				Etapa = copia.Etapa,
				CreadoEnUtc = copia.CreadoEnUtc,
				UltimaInteraccionUtc = ahora,
				ArchivadoEnUtc = copia.ArchivadoEnUtc
			};
			datos.Estado.UltimoProyectoId = id;
		});
	}

	public IndicadorActividad ObtenerIndicador(Guid id)
	{
		Proyecto proyecto = Buscar(id);
		if (proyecto == null)
			return IndicadorActividad.Aletargado;

		return _reloj.AhoraUtc - proyecto.UltimaInteraccionUtc <= LimiteActividad
			? IndicadorActividad.Activo
			: IndicadorActividad.Aletargado;
	}

	private Proyecto Buscar(Guid id)
		=> _repositorio.Datos.Proyectos.FirstOrDefault(proyecto => proyecto.Id == id);

	private Resultado AplicarAProyecto(Guid id, Func<Proyecto, Proyecto> transformar)
		=> _repositorio.Aplicar(datos =>
		{
			int indice = datos.Proyectos.FindIndex(proyecto => proyecto.Id == id);
			if (indice >= 0)
				datos.Proyectos[indice] = transformar(datos.Proyectos[indice]);
		});

	private static bool ValidarNombre(string nombre, out string normalizado, out Resultado error)
	{
		normalizado = (nombre ?? string.Empty).Trim();
		if (normalizado.Length == 0)
		{
			error = ValidacionFallida("El nombre del proyecto es obligatorio.");
			return false;
		}
		if (normalizado.Length > LongitudMaximaNombre)
		{
			error = ValidacionFallida("El nombre del proyecto no puede superar 200 caracteres.");
			return false;
		}
		error = Exito();
		return true;
	}

	private static bool ValidarDescripcion(string descripcion, out string normalizada, out Resultado error)
	{
		normalizada = (descripcion ?? string.Empty).Trim();
		if (normalizada.Length > LongitudMaximaDescripcion)
		{
			error = ValidacionFallida("La descripción del proyecto no puede superar 20 000 caracteres.");
			return false;
		}
		error = Exito();
		return true;
	}

	private static Proyecto CopiarProyecto(Proyecto proyecto)
		=> new()
		{
			Id = proyecto.Id,
			Nombre = proyecto.Nombre,
			Descripcion = proyecto.Descripcion,
			Etapa = proyecto.Etapa,
			CreadoEnUtc = proyecto.CreadoEnUtc,
			UltimaInteraccionUtc = proyecto.UltimaInteraccionUtc,
			ArchivadoEnUtc = proyecto.ArchivadoEnUtc
		};

	private static Resultado Exito() => new(true, CodigoError.Ninguno, string.Empty);
	private static Resultado NoEncontrado() => new(false, CodigoError.NoEncontrado, "No se encontró el proyecto.");
	private static Resultado ValidacionFallida(string mensaje) => new(false, CodigoError.ValidacionFallida, mensaje);
	private static Resultado TransicionInvalida(string mensaje) => new(false, CodigoError.TransicionInvalida, mensaje);
}
