using System;
using System.Collections.Generic;
using System.Linq;

public sealed class ServicioEstado : IServicioEstado
{
	private readonly IRepositorio _repositorio;

	public ServicioEstado(IRepositorio repositorio)
	{
		_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
	}

	public ModoVisual ObtenerModo() => _repositorio.Datos.Estado.ModoVisual;

	public Resultado GuardarModo(ModoVisual modo)
	{
		if (!Enum.IsDefined(modo))
			return ValidacionFallida("El modo visual no es válido.");

		return _repositorio.Aplicar(datos => datos.Estado.ModoVisual = modo);
	}

	public Guid? ObtenerUltimoProyecto()
	{
		DatosCantask datos = _repositorio.Datos;
		Guid? ultimoProyectoId = datos.Estado.UltimoProyectoId;
		if (!ultimoProyectoId.HasValue)
			return null;

		Proyecto proyecto = datos.Proyectos.FirstOrDefault(elemento => elemento.Id == ultimoProyectoId.Value);
		return proyecto == null || proyecto.ArchivadoEnUtc != null ? null : ultimoProyectoId;
	}

	public IReadOnlyList<EstadoVentana> ObtenerVentanas(Guid proyectoId)
	{
		DatosCantask datos = _repositorio.Datos;
		if (!datos.Proyectos.Any(proyecto => proyecto.Id == proyectoId)
			|| !datos.Estado.VentanasPorProyecto.TryGetValue(proyectoId, out List<EstadoVentana> ventanas))
			return Array.Empty<EstadoVentana>();

		EstadoVentana[] copias = ventanas.Select(CopiarVentana).ToArray();
		return Array.AsReadOnly(copias);
	}

	public Resultado GuardarVentana(Guid proyectoId, EstadoVentana ventana)
	{
		if (!EsValida(ventana))
			return ValidacionFallida("Los datos de la ventana no son válidos.");
		if (!_repositorio.Datos.Proyectos.Any(proyecto => proyecto.Id == proyectoId))
			return NoEncontrado();

		EstadoVentana copia = CopiarVentana(ventana);
		return _repositorio.Aplicar(datos =>
		{
			if (!datos.Estado.VentanasPorProyecto.TryGetValue(proyectoId, out List<EstadoVentana> ventanas))
			{
				ventanas = new List<EstadoVentana>();
				datos.Estado.VentanasPorProyecto.Add(proyectoId, ventanas);
			}

			int indice = ventanas.FindIndex(elemento => elemento.Tipo == copia.Tipo);
			if (indice >= 0)
				ventanas[indice] = CopiarVentana(copia);
			else
				ventanas.Add(CopiarVentana(copia));
		});
	}

	private static bool EsValida(EstadoVentana ventana)
		=> ventana != null
			&& Enum.IsDefined(ventana.Tipo)
			&& double.IsFinite(ventana.X)
			&& double.IsFinite(ventana.Y)
			&& double.IsFinite(ventana.Ancho)
			&& double.IsFinite(ventana.Alto)
			&& ventana.Ancho > 0
			&& ventana.Alto > 0;

	private static EstadoVentana CopiarVentana(EstadoVentana ventana)
		=> new()
		{
			Tipo = ventana.Tipo,
			X = ventana.X,
			Y = ventana.Y,
			Ancho = ventana.Ancho,
			Alto = ventana.Alto,
			Abierta = ventana.Abierta
		};

	private static Resultado ValidacionFallida(string mensaje)
		=> new(false, CodigoError.ValidacionFallida, mensaje);

	private static Resultado NoEncontrado()
		=> new(false, CodigoError.NoEncontrado, "No se encontró el proyecto.");
}
