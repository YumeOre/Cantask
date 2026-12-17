using System;
using System.Collections.Generic;
using System.Linq;

public sealed class ServicioNotas : IServicioNotas
{
	private const int LongitudMaximaTexto = 20000;
	private readonly IRepositorio _repositorio;
	private readonly IReloj _reloj;

	public ServicioNotas(IRepositorio repositorio, IReloj reloj)
	{
		_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		_reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
	}

	public IReadOnlyList<NotaDatos> Listar(Guid? proyectoActualId, bool incluirArchivadas)
	{
		NotaDatos[] notas = _repositorio.Datos.Notas
			.Where(nota => nota.ProyectoId == proyectoActualId || nota.ProyectoId == null)
			.Where(nota => incluirArchivadas || nota.ArchivadoEnUtc == null)
			.OrderByDescending(nota => nota.ModificadaEnUtc)
			.Select(CopiarNota)
			.ToArray();
		return Array.AsReadOnly(notas);
	}

	public Resultado<NotaDatos> Crear(Guid? proyectoId, string texto)
	{
		if (!ValidarTexto(texto, out string textoNormalizado, out Resultado errorTexto))
			return new Resultado<NotaDatos>(false, errorTexto.Codigo, errorTexto.Mensaje, null);
		if (proyectoId.HasValue && BuscarProyecto(proyectoId.Value) == null)
			return new Resultado<NotaDatos>(false, CodigoError.NoEncontrado, "No se encontró el proyecto.", null);

		DateTimeOffset ahora = _reloj.AhoraUtc;
		var nota = new NotaDatos
		{
			Id = Guid.NewGuid(),
			ProyectoId = proyectoId,
			Texto = textoNormalizado,
			CreadaEnUtc = ahora,
			ModificadaEnUtc = ahora,
			ConvertidaEnId = null,
			ArchivadoEnUtc = null
		};

		Resultado escritura = _repositorio.Aplicar(datos =>
		{
			datos.Notas.Add(CopiarNota(nota));
			if (proyectoId.HasValue)
				ActualizarInteraccion(datos, proyectoId.Value, ahora);
		});
		return escritura.Exito
			? new Resultado<NotaDatos>(true, CodigoError.Ninguno, string.Empty, CopiarNota(nota))
			: new Resultado<NotaDatos>(false, escritura.Codigo, escritura.Mensaje, null);
	}

	public Resultado Editar(Guid id, string texto, Guid? proyectoId)
	{
		if (!ValidarTexto(texto, out string textoNormalizado, out Resultado errorTexto))
			return errorTexto;
		if (proyectoId.HasValue && BuscarProyecto(proyectoId.Value) == null)
			return NoEncontrado("No se encontró el proyecto.");

		NotaDatos nota = BuscarNota(id);
		if (nota == null)
			return NoEncontrado("No se encontró la nota.");
		if (nota.ArchivadoEnUtc != null)
			return TransicionInvalida("No se puede editar una nota archivada.");

		DateTimeOffset ahora = _reloj.AhoraUtc;
		return _repositorio.Aplicar(datos =>
		{
			int indice = datos.Notas.FindIndex(elemento => elemento.Id == id);
			if (indice < 0)
				return;

			NotaDatos actual = datos.Notas[indice];
			if (actual.ArchivadoEnUtc != null)
				return;

			datos.Notas[indice] = new NotaDatos
			{
				Id = actual.Id,
				ProyectoId = proyectoId,
				Texto = textoNormalizado,
				CreadaEnUtc = actual.CreadaEnUtc,
				ModificadaEnUtc = ahora,
				ConvertidaEnId = actual.ConvertidaEnId,
				ArchivadoEnUtc = actual.ArchivadoEnUtc
			};
			if (proyectoId.HasValue)
				ActualizarInteraccion(datos, proyectoId.Value, ahora);
		});
	}

	public Resultado Archivar(Guid id)
	{
		NotaDatos nota = BuscarNota(id);
		if (nota == null)
			return NoEncontrado("No se encontró la nota.");
		if (nota.ArchivadoEnUtc != null)
			return TransicionInvalida("La nota ya está archivada.");

		DateTimeOffset ahora = _reloj.AhoraUtc;
		return _repositorio.Aplicar(datos =>
		{
			int indice = datos.Notas.FindIndex(elemento => elemento.Id == id);
			if (indice < 0 || datos.Notas[indice].ArchivadoEnUtc != null)
				return;

			NotaDatos actual = datos.Notas[indice];
			datos.Notas[indice] = new NotaDatos
			{
				Id = actual.Id,
				ProyectoId = actual.ProyectoId,
				Texto = actual.Texto,
				CreadaEnUtc = actual.CreadaEnUtc,
				ModificadaEnUtc = actual.ModificadaEnUtc,
				ConvertidaEnId = actual.ConvertidaEnId,
				ArchivadoEnUtc = ahora
			};
		});
	}

	public Resultado Restaurar(Guid id)
	{
		NotaDatos nota = BuscarNota(id);
		if (nota == null)
			return NoEncontrado("No se encontró la nota.");
		if (nota.ConvertidaEnId != null)
			return ValidacionFallida("Una nota convertida no se puede restaurar.");
		if (nota.ArchivadoEnUtc == null)
			return TransicionInvalida("La nota no está archivada.");

		return _repositorio.Aplicar(datos =>
		{
			int indice = datos.Notas.FindIndex(elemento => elemento.Id == id);
			if (indice < 0)
				return;

			NotaDatos actual = datos.Notas[indice];
			if (actual.ConvertidaEnId != null || actual.ArchivadoEnUtc == null)
				return;

			datos.Notas[indice] = new NotaDatos
			{
				Id = actual.Id,
				ProyectoId = actual.ProyectoId,
				Texto = actual.Texto,
				CreadaEnUtc = actual.CreadaEnUtc,
				ModificadaEnUtc = actual.ModificadaEnUtc,
				ConvertidaEnId = actual.ConvertidaEnId,
				ArchivadoEnUtc = null
			};
		});
	}

	private NotaDatos BuscarNota(Guid id)
		=> _repositorio.Datos.Notas.FirstOrDefault(nota => nota.Id == id);

	private Proyecto BuscarProyecto(Guid id)
		=> _repositorio.Datos.Proyectos.FirstOrDefault(proyecto => proyecto.Id == id);

	private static void ActualizarInteraccion(DatosCantask datos, Guid proyectoId, DateTimeOffset ahora)
	{
		int indice = datos.Proyectos.FindIndex(proyecto => proyecto.Id == proyectoId);
		if (indice < 0)
			return;

		Proyecto proyecto = datos.Proyectos[indice];
		datos.Proyectos[indice] = new Proyecto
		{
			Id = proyecto.Id,
			Nombre = proyecto.Nombre,
			Descripcion = proyecto.Descripcion,
			Etapa = proyecto.Etapa,
			CreadoEnUtc = proyecto.CreadoEnUtc,
			UltimaInteraccionUtc = ahora,
			ArchivadoEnUtc = proyecto.ArchivadoEnUtc
		};
	}

	private static bool ValidarTexto(string texto, out string normalizado, out Resultado error)
	{
		normalizado = (texto ?? string.Empty).Trim();
		if (normalizado.Length > LongitudMaximaTexto)
		{
			error = ValidacionFallida("El texto de la nota no puede superar 20 000 caracteres.");
			return false;
		}

		error = Exito();
		return true;
	}

	private static NotaDatos CopiarNota(NotaDatos nota)
		=> new()
		{
			Id = nota.Id,
			ProyectoId = nota.ProyectoId,
			Texto = nota.Texto,
			CreadaEnUtc = nota.CreadaEnUtc,
			ModificadaEnUtc = nota.ModificadaEnUtc,
			ConvertidaEnId = nota.ConvertidaEnId,
			ArchivadoEnUtc = nota.ArchivadoEnUtc
		};

	private static Resultado Exito() => new(true, CodigoError.Ninguno, string.Empty);
	private static Resultado NoEncontrado(string mensaje) => new(false, CodigoError.NoEncontrado, mensaje);
	private static Resultado ValidacionFallida(string mensaje) => new(false, CodigoError.ValidacionFallida, mensaje);
	private static Resultado TransicionInvalida(string mensaje) => new(false, CodigoError.TransicionInvalida, mensaje);
}
