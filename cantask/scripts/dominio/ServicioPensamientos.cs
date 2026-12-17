#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

public sealed class ServicioPensamientos : IServicioPensamientos
{
	private const int LongitudMaximaTitulo = 200;
	private const int LongitudMaximaContenido = 20000;
	private const int LongitudMaximaUrl = 2000;
	private readonly IRepositorio _repositorio;
	private readonly IReloj _reloj;

	public ServicioPensamientos(IRepositorio repositorio, IReloj reloj)
	{
		_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		_reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
	}

	public IReadOnlyList<Pensamiento> Listar(Guid proyectoId, bool incluirArchivados)
	{
		DatosCantask datos = _repositorio.Datos;
		Proyecto? proyecto = datos.Proyectos.FirstOrDefault(elemento => elemento.Id == proyectoId);
		if (proyecto == null)
			return Array.Empty<Pensamiento>();
		if (!incluirArchivados && proyecto.ArchivadoEnUtc != null)
			return Array.Empty<Pensamiento>();

		Pensamiento[] pensamientos = datos.Pensamientos
			.Where(pensamiento => pensamiento.ProyectoId == proyectoId)
			.Where(pensamiento => incluirArchivados || pensamiento.ArchivadoEnUtc == null)
			.OrderByDescending(pensamiento => pensamiento.ModificadoEnUtc)
			.ThenByDescending(pensamiento => pensamiento.CreadoEnUtc)
			.Select(pensamiento => CopiarPensamiento(pensamiento))
			.ToArray();
		return Array.AsReadOnly(pensamientos);
	}

	public IReadOnlyList<Pensamiento> Buscar(string texto, Guid? proyectoId, bool incluirArchivados)
	{
		string busqueda = NormalizarBusqueda(texto);
		if (busqueda.Length == 0)
			return Array.Empty<Pensamiento>();

		DatosCantask datos = _repositorio.Datos;
		if (proyectoId.HasValue && !datos.Proyectos.Any(proyecto => proyecto.Id == proyectoId.Value))
			return Array.Empty<Pensamiento>();

		HashSet<Guid> proyectosArchivados = datos.Proyectos
			.Where(proyecto => proyecto.ArchivadoEnUtc != null)
			.Select(proyecto => proyecto.Id)
			.ToHashSet();
		Pensamiento[] resultados = datos.Pensamientos
			.Where(pensamiento => !proyectoId.HasValue || pensamiento.ProyectoId == proyectoId.Value)
			.Where(pensamiento => ContieneBusqueda(pensamiento, busqueda))
			.Where(pensamiento => incluirArchivados
				|| (pensamiento.ArchivadoEnUtc == null && !proyectosArchivados.Contains(pensamiento.ProyectoId)))
			.OrderByDescending(pensamiento => pensamiento.ModificadoEnUtc)
			.ThenByDescending(pensamiento => pensamiento.CreadoEnUtc)
			.Select(pensamiento => CopiarPensamiento(pensamiento))
			.ToArray();
		return Array.AsReadOnly(resultados);
	}

	public Resultado<Pensamiento> Crear(Guid proyectoId, TipoPensamiento tipo, string titulo, string contenido, string? url)
	{
		if (!ValidarCampos(tipo, titulo, contenido, url, out string tituloNormalizado, out string contenidoNormalizado, out string? urlNormalizada, out Resultado error))
			return ResultadoFallido<Pensamiento>(error);

		Proyecto? proyecto = BuscarProyecto(proyectoId);
		if (proyecto == null)
			return ResultadoFallido<Pensamiento>(NoEncontrado("No se encontró el proyecto."));
		if (proyecto.ArchivadoEnUtc != null)
			return ResultadoFallido<Pensamiento>(TransicionInvalida("No se puede crear un pensamiento en un proyecto archivado."));

		DateTimeOffset ahora = _reloj.AhoraUtc;
		var pensamiento = new Pensamiento
		{
			Id = Guid.NewGuid(),
			ProyectoId = proyectoId,
			Tipo = tipo,
			Titulo = tituloNormalizado,
			Contenido = contenidoNormalizado,
			Url = tipo == TipoPensamiento.Recurso ? urlNormalizada : null,
			CompletadoEnUtc = null,
			CreadoEnUtc = ahora,
			ModificadoEnUtc = ahora,
			ArchivadoEnUtc = null
		};

		Resultado escritura = _repositorio.Aplicar(datos =>
		{
			datos.Pensamientos.Add(CopiarPensamiento(pensamiento));
			ActualizarInteraccion(datos, proyectoId, ahora);
		});
		return escritura.Exito
			? new Resultado<Pensamiento>(true, CodigoError.Ninguno, string.Empty, CopiarPensamiento(pensamiento))
			: ResultadoFallido<Pensamiento>(escritura);
	}

	public Resultado Editar(Guid id, TipoPensamiento tipo, string titulo, string contenido, string? url)
	{
		if (!ValidarCampos(tipo, titulo, contenido, url, out string tituloNormalizado, out string contenidoNormalizado, out string? urlNormalizada, out Resultado error))
			return error;

		Pensamiento? existente = BuscarPensamiento(id);
		if (existente == null)
			return NoEncontrado("No se encontró el pensamiento.");
		if (existente.ArchivadoEnUtc != null)
			return TransicionInvalida("No se puede editar un pensamiento archivado.");

		DateTimeOffset ahora = _reloj.AhoraUtc;
		return _repositorio.Aplicar(datos =>
		{
			int indice = datos.Pensamientos.FindIndex(elemento => elemento.Id == id);
			if (indice < 0 || datos.Pensamientos[indice].ArchivadoEnUtc != null)
				return;

			Pensamiento actual = datos.Pensamientos[indice];
			datos.Pensamientos[indice] = new Pensamiento
			{
				Id = actual.Id,
				ProyectoId = actual.ProyectoId,
				Tipo = tipo,
				Titulo = tituloNormalizado,
				Contenido = contenidoNormalizado,
				Url = tipo == TipoPensamiento.Recurso ? urlNormalizada : actual.Url,
				CompletadoEnUtc = actual.CompletadoEnUtc,
				CreadoEnUtc = actual.CreadoEnUtc,
				ModificadoEnUtc = ahora,
				ArchivadoEnUtc = actual.ArchivadoEnUtc
			};
			ActualizarInteraccion(datos, actual.ProyectoId, ahora);
		});
	}

	public Resultado MarcarCompletado(Guid id, bool completado)
	{
		Pensamiento? pensamiento = BuscarPensamiento(id);
		if (pensamiento == null)
			return NoEncontrado("No se encontró el pensamiento.");
		if (pensamiento.ArchivadoEnUtc != null)
			return TransicionInvalida("No se puede cambiar un pensamiento archivado.");
		if (pensamiento.Tipo != TipoPensamiento.Tarea)
			return ValidacionFallida("Solo las tareas se pueden completar.");
		if (completado && pensamiento.CompletadoEnUtc.HasValue)
			return Exito();
		if (!completado && !pensamiento.CompletadoEnUtc.HasValue)
			return Exito();

		DateTimeOffset ahora = _reloj.AhoraUtc;
		return _repositorio.Aplicar(datos =>
		{
			int indice = datos.Pensamientos.FindIndex(elemento => elemento.Id == id);
			if (indice < 0)
				return;

			Pensamiento actual = datos.Pensamientos[indice];
			if (actual.ArchivadoEnUtc != null || actual.Tipo != TipoPensamiento.Tarea)
				return;
			datos.Pensamientos[indice] = new Pensamiento
			{
				Id = actual.Id,
				ProyectoId = actual.ProyectoId,
				Tipo = actual.Tipo,
				Titulo = actual.Titulo,
				Contenido = actual.Contenido,
				Url = actual.Url,
				CompletadoEnUtc = completado ? ahora : null,
				CreadoEnUtc = actual.CreadoEnUtc,
				ModificadoEnUtc = ahora,
				ArchivadoEnUtc = actual.ArchivadoEnUtc
			};
			ActualizarInteraccion(datos, actual.ProyectoId, ahora);
		});
	}

	public Resultado Archivar(Guid id)
	{
		Pensamiento? pensamiento = BuscarPensamiento(id);
		if (pensamiento == null)
			return NoEncontrado("No se encontró el pensamiento.");
		if (pensamiento.ArchivadoEnUtc != null)
			return TransicionInvalida("El pensamiento ya está archivado.");

		DateTimeOffset ahora = _reloj.AhoraUtc;
		return _repositorio.Aplicar(datos =>
		{
			int indice = datos.Pensamientos.FindIndex(elemento => elemento.Id == id);
			if (indice < 0 || datos.Pensamientos[indice].ArchivadoEnUtc != null)
				return;

			Pensamiento actual = datos.Pensamientos[indice];
			datos.Pensamientos[indice] = CopiarPensamiento(actual, archivadoEnUtc: ahora);
		});
	}

	public Resultado Restaurar(Guid id)
	{
		Pensamiento? pensamiento = BuscarPensamiento(id);
		if (pensamiento == null)
			return NoEncontrado("No se encontró el pensamiento.");
		if (pensamiento.ArchivadoEnUtc == null)
			return TransicionInvalida("El pensamiento no está archivado.");

		return _repositorio.Aplicar(datos =>
		{
			int indice = datos.Pensamientos.FindIndex(elemento => elemento.Id == id);
			if (indice < 0 || datos.Pensamientos[indice].ArchivadoEnUtc == null)
				return;

			Pensamiento actual = datos.Pensamientos[indice];
			datos.Pensamientos[indice] = CopiarPensamiento(actual, conservarArchivado: false);
		});
	}

	public Resultado<Pensamiento> ConvertirNota(Guid notaId, Guid proyectoId, TipoPensamiento tipo)
	{
		NotaDatos? nota = BuscarNota(notaId);
		Proyecto? proyecto = BuscarProyecto(proyectoId);
		if (nota == null)
			return ResultadoFallido<Pensamiento>(NoEncontrado("No se encontró la nota."));
		if (proyecto == null)
			return ResultadoFallido<Pensamiento>(NoEncontrado("No se encontró el proyecto."));
		if (nota.ConvertidaEnId != null)
			return ResultadoFallido<Pensamiento>(ValidacionFallida("La nota ya fue convertida."));
		if (nota.ArchivadoEnUtc != null)
			return ResultadoFallido<Pensamiento>(TransicionInvalida("No se puede convertir una nota archivada."));
		if (proyecto.ArchivadoEnUtc != null)
			return ResultadoFallido<Pensamiento>(TransicionInvalida("No se puede convertir una nota en un proyecto archivado."));
		if (!Enum.IsDefined(tipo))
			return ResultadoFallido<Pensamiento>(ValidacionFallida("El tipo de pensamiento no es válido."));

		string? titulo = ObtenerPrimeraLinea(nota.Texto);
		if (titulo == null)
			return ResultadoFallido<Pensamiento>(ValidacionFallida("La nota no contiene una línea de título."));

		DateTimeOffset ahora = _reloj.AhoraUtc;
		var pensamiento = new Pensamiento
		{
			Id = Guid.NewGuid(),
			ProyectoId = proyectoId,
			Tipo = tipo,
			Titulo = titulo.Length > LongitudMaximaTitulo ? titulo[..LongitudMaximaTitulo] : titulo,
			Contenido = nota.Texto,
			Url = null,
			CompletadoEnUtc = null,
			CreadoEnUtc = ahora,
			ModificadoEnUtc = ahora,
			ArchivadoEnUtc = null
		};

		Resultado escritura = _repositorio.Aplicar(datos =>
		{
			int indiceNota = datos.Notas.FindIndex(elemento => elemento.Id == notaId);
			int indiceProyecto = datos.Proyectos.FindIndex(elemento => elemento.Id == proyectoId);
			if (indiceNota < 0 || indiceProyecto < 0)
				return;
			NotaDatos actual = datos.Notas[indiceNota];
			if (actual.ConvertidaEnId != null || actual.ArchivadoEnUtc != null || datos.Proyectos[indiceProyecto].ArchivadoEnUtc != null)
				return;

			datos.Pensamientos.Add(CopiarPensamiento(pensamiento));
			datos.Notas[indiceNota] = new NotaDatos
			{
				Id = actual.Id,
				ProyectoId = actual.ProyectoId,
				Texto = actual.Texto,
				CreadaEnUtc = actual.CreadaEnUtc,
				ModificadaEnUtc = actual.ModificadaEnUtc,
				ConvertidaEnId = pensamiento.Id,
				ArchivadoEnUtc = ahora
			};
			ActualizarInteraccion(datos, proyectoId, ahora);
		});
		return escritura.Exito
			? new Resultado<Pensamiento>(true, CodigoError.Ninguno, string.Empty, CopiarPensamiento(pensamiento))
			: ResultadoFallido<Pensamiento>(escritura);
	}

	public bool EsUrlAbrible(string? url)
	{
		if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url.Trim(), UriKind.Absolute, out Uri? uri))
			return false;
		return string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
			|| string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
	}

	public IReadOnlyList<VistaRelacion> ListarRelaciones(Guid pensamientoId)
		=> Array.Empty<VistaRelacion>();

	public Resultado<Relacion> AgregarRelacion(Guid origenId, Guid destinoId, TipoRelacion tipo)
		=> ResultadoFallido<Relacion>(ValidacionFallida("Relaciones pendientes de T11."));

	public Resultado QuitarRelacion(Guid relacionId)
		=> ValidacionFallida("Relaciones pendientes de T11.");

	private Pensamiento? BuscarPensamiento(Guid id)
		=> _repositorio.Datos.Pensamientos.FirstOrDefault(pensamiento => pensamiento.Id == id);

	private NotaDatos? BuscarNota(Guid id)
		=> _repositorio.Datos.Notas.FirstOrDefault(nota => nota.Id == id);

	private Proyecto? BuscarProyecto(Guid id)
		=> _repositorio.Datos.Proyectos.FirstOrDefault(proyecto => proyecto.Id == id);

	private static bool ValidarCampos(
		TipoPensamiento tipo,
		string titulo,
		string contenido,
		string? url,
		out string tituloNormalizado,
		out string contenidoNormalizado,
		out string? urlNormalizada,
		out Resultado error)
	{
		tituloNormalizado = (titulo ?? string.Empty).Trim();
		contenidoNormalizado = (contenido ?? string.Empty).Trim();
		urlNormalizada = null;

		if (!Enum.IsDefined(tipo))
		{
			error = ValidacionFallida("El tipo de pensamiento no es válido.");
			return false;
		}
		if (tituloNormalizado.Length == 0)
		{
			error = ValidacionFallida("El título es obligatorio.");
			return false;
		}
		if (tituloNormalizado.Length > LongitudMaximaTitulo)
		{
			error = ValidacionFallida("El título no puede superar 200 caracteres.");
			return false;
		}
		if (contenidoNormalizado.Length > LongitudMaximaContenido)
		{
			error = ValidacionFallida("El contenido no puede superar 20 000 caracteres.");
			return false;
		}
		if (tipo == TipoPensamiento.Recurso)
		{
			urlNormalizada = string.IsNullOrWhiteSpace(url) ? null : url.Trim();
			if (urlNormalizada?.Length > LongitudMaximaUrl)
			{
				error = ValidacionFallida("La URL no puede superar 2 000 caracteres.");
				return false;
			}
		}

		error = Exito();
		return true;
	}

	private static string? ObtenerPrimeraLinea(string texto)
	{
		foreach (string linea in texto.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None))
		{
			string recortada = linea.Trim();
			if (recortada.Length > 0)
				return recortada;
		}
		return null;
	}

	private static bool ContieneBusqueda(Pensamiento pensamiento, string busqueda)
		=> NormalizarBusqueda(pensamiento.Titulo).Contains(busqueda, StringComparison.Ordinal)
			|| NormalizarBusqueda(pensamiento.Contenido).Contains(busqueda, StringComparison.Ordinal)
			|| NormalizarBusqueda(pensamiento.Url).Contains(busqueda, StringComparison.Ordinal);

	private static string NormalizarBusqueda(string? texto)
	{
		if (string.IsNullOrWhiteSpace(texto))
			return string.Empty;

		string descompuesto = texto.Trim().Normalize(NormalizationForm.FormD);
		var resultado = new StringBuilder(descompuesto.Length);
		foreach (char caracter in descompuesto)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark)
				resultado.Append(char.ToLowerInvariant(caracter));
		}
		return resultado.ToString().Normalize(NormalizationForm.FormC);
	}

	private static Pensamiento CopiarPensamiento(Pensamiento pensamiento, DateTimeOffset? archivadoEnUtc = null, bool conservarArchivado = true)
		=> new()
		{
			Id = pensamiento.Id,
			ProyectoId = pensamiento.ProyectoId,
			Tipo = pensamiento.Tipo,
			Titulo = pensamiento.Titulo,
			Contenido = pensamiento.Contenido,
			Url = pensamiento.Url,
			CompletadoEnUtc = pensamiento.CompletadoEnUtc,
			CreadoEnUtc = pensamiento.CreadoEnUtc,
			ModificadoEnUtc = pensamiento.ModificadoEnUtc,
			ArchivadoEnUtc = conservarArchivado ? archivadoEnUtc ?? pensamiento.ArchivadoEnUtc : null
		};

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

	private static Resultado Exito() => new(true, CodigoError.Ninguno, string.Empty);
	private static Resultado NoEncontrado(string mensaje) => new(false, CodigoError.NoEncontrado, mensaje);
	private static Resultado ValidacionFallida(string mensaje) => new(false, CodigoError.ValidacionFallida, mensaje);
	private static Resultado TransicionInvalida(string mensaje) => new(false, CodigoError.TransicionInvalida, mensaje);
	private static Resultado<T> ResultadoFallido<T>(Resultado resultado)
		=> new(false, resultado.Codigo, resultado.Mensaje, default!);
}
