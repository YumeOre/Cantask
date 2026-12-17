using System;
using System.Linq;
using System.Text.Json;
using Xunit;

public sealed class ServicioEstadoTests
{
	private static readonly DateTimeOffset Ahora = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

	[Fact]
	public void GuardaVentanasEnProyectosIndependientes()
	{
		var repositorio = new RepositorioContador();
		var servicio = new ServicioEstado(repositorio);
		Guid primerProyecto = AgregarProyecto(repositorio, "Primero");
		Guid segundoProyecto = AgregarProyecto(repositorio, "Segundo");
		var ventanaPrimerProyecto = CrearVentana(TipoVentana.Notas, 10, 20);
		var ventanaSegundoProyecto = CrearVentana(TipoVentana.Gastos, 30, 40);

		Assert.True(servicio.GuardarVentana(primerProyecto, ventanaPrimerProyecto).Exito);
		Assert.True(servicio.GuardarVentana(segundoProyecto, ventanaSegundoProyecto).Exito);

		Assert.Equal(ventanaPrimerProyecto.Tipo, Assert.Single(servicio.ObtenerVentanas(primerProyecto)).Tipo);
		Assert.Equal(ventanaSegundoProyecto.Tipo, Assert.Single(servicio.ObtenerVentanas(segundoProyecto)).Tipo);
		Assert.Empty(servicio.ObtenerVentanas(Guid.NewGuid()));
	}

	[Fact]
	public void SobrescribirTipoConservaPosicionYNoDuplica()
	{
		var repositorio = new RepositorioContador();
		var servicio = new ServicioEstado(repositorio);
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		var notas = CrearVentana(TipoVentana.Notas, 1, 2);
		var pensamientos = CrearVentana(TipoVentana.Pensamientos, 3, 4);
		var gastos = CrearVentana(TipoVentana.Gastos, 5, 6);
		Assert.True(servicio.GuardarVentana(proyectoId, notas).Exito);
		Assert.True(servicio.GuardarVentana(proyectoId, pensamientos).Exito);
		Assert.True(servicio.GuardarVentana(proyectoId, gastos).Exito);

		var reemplazo = CrearVentana(TipoVentana.Pensamientos, 33, 44);
		Assert.True(servicio.GuardarVentana(proyectoId, reemplazo).Exito);

		var ventanas = servicio.ObtenerVentanas(proyectoId);
		Assert.Equal(new[] { TipoVentana.Notas, TipoVentana.Pensamientos, TipoVentana.Gastos }, ventanas.Select(ventana => ventana.Tipo));
		Assert.Equal(3, ventanas.Count);
		Assert.Equal(33, ventanas[1].X);
		Assert.Equal(44, ventanas[1].Y);
	}

	[Fact]
	public void ModoVisualSeGuardaYRechazaValoresInvalidosSinEscribir()
	{
		var repositorio = new RepositorioContador();
		var servicio = new ServicioEstado(repositorio);

		Assert.Equal(ModoVisual.NeoCyberRetro, servicio.ObtenerModo());
		Assert.True(servicio.GuardarModo(ModoVisual.WebCore).Exito);
		Assert.Equal(ModoVisual.WebCore, servicio.ObtenerModo());
		repositorio.LlamadasAplicar = 0;

		Resultado invalido = servicio.GuardarModo((ModoVisual)99);

		Assert.Equal(CodigoError.ValidacionFallida, invalido.Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);
		Assert.Equal(ModoVisual.WebCore, servicio.ObtenerModo());
	}

	[Fact]
	public void UltimoProyectoSoloSeDevuelveSiExisteYNoEstaArchivado()
	{
		var repositorio = new RepositorioContador();
		var servicio = new ServicioEstado(repositorio);
		Guid proyectoId = AgregarProyecto(repositorio, "Vigente");
		Guid archivadoId = AgregarProyecto(repositorio, "Archivado", Ahora);
		Guid inexistente = Guid.NewGuid();
		Assert.Null(servicio.ObtenerUltimoProyecto());

		repositorio.Aplicar(datos => datos.Estado.UltimoProyectoId = proyectoId);
		Assert.Equal(proyectoId, servicio.ObtenerUltimoProyecto());
		repositorio.Aplicar(datos => datos.Estado.UltimoProyectoId = archivadoId);
		Assert.Null(servicio.ObtenerUltimoProyecto());
		repositorio.Aplicar(datos => datos.Estado.UltimoProyectoId = inexistente);
		Assert.Null(servicio.ObtenerUltimoProyecto());
	}

	[Fact]
	public void ValidacionesYProyectoInexistenteNoLlamanAplicar()
	{
		var repositorio = new RepositorioContador();
		var servicio = new ServicioEstado(repositorio);
		Guid proyectoId = AgregarProyecto(repositorio, "Existente");
		repositorio.LlamadasAplicar = 0;
		var ventanasInvalidas = new[]
		{
			CrearVentana((TipoVentana)99),
			CrearVentana(TipoVentana.Notas, x: double.NaN),
			CrearVentana(TipoVentana.Notas, y: double.PositiveInfinity),
			CrearVentana(TipoVentana.Notas, ancho: double.NegativeInfinity),
			CrearVentana(TipoVentana.Notas, alto: double.NaN),
			CrearVentana(TipoVentana.Notas, ancho: 0),
			CrearVentana(TipoVentana.Notas, alto: 0)
		};

		foreach (EstadoVentana ventana in ventanasInvalidas)
			Assert.Equal(CodigoError.ValidacionFallida, servicio.GuardarVentana(proyectoId, ventana).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.GuardarVentana(Guid.NewGuid(), CrearVentana(TipoVentana.Notas)).Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);
		Assert.Empty(servicio.ObtenerVentanas(proyectoId));
	}

	[Fact]
	public void GuardarVentanaAceptaProyectoArchivado()
	{
		var repositorio = new RepositorioContador();
		var servicio = new ServicioEstado(repositorio);
		Guid proyectoId = AgregarProyecto(repositorio, "Archivado", Ahora);

		Resultado resultado = servicio.GuardarVentana(proyectoId, CrearVentana(TipoVentana.Notas));

		Assert.True(resultado.Exito);
		Assert.Single(servicio.ObtenerVentanas(proyectoId));
	}

	[Fact]
	public void GuardarYObtenerVentanasUsanCopiasYSoloCambianGeometria()
	{
		var repositorio = new RepositorioContador();
		var servicio = new ServicioEstado(repositorio);
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		Guid ultimoProyectoId = AgregarProyecto(repositorio, "Ultimo");
		DateTimeOffset interaccion = repositorio.Datos.Proyectos.Single(proyecto => proyecto.Id == proyectoId).UltimaInteraccionUtc;
		repositorio.Aplicar(datos => datos.Estado.UltimoProyectoId = ultimoProyectoId);
		var entrada = CrearVentana(TipoVentana.Historial, 7, 8);
		string datosAntes = JsonSerializer.Serialize(repositorio.Datos);
		repositorio.LlamadasAplicar = 0;

		Assert.True(servicio.GuardarModo(ModoVisual.WebCore).Exito);
		Assert.True(servicio.GuardarVentana(proyectoId, entrada).Exito);

		EstadoVentana guardada = servicio.ObtenerVentanas(proyectoId).Single();
		EstadoVentana otraLectura = servicio.ObtenerVentanas(proyectoId).Single();
		Assert.Equal(2, repositorio.LlamadasAplicar);
		Assert.NotSame(entrada, guardada);
		Assert.NotSame(guardada, otraLectura);
		Assert.Equal(7, guardada.X);
		Assert.Equal(8, guardada.Y);
		DatosCantask datosDespues = repositorio.Datos;
		Assert.Equal(interaccion, datosDespues.Proyectos.Single(proyecto => proyecto.Id == proyectoId).UltimaInteraccionUtc);
		Assert.Equal(ultimoProyectoId, datosDespues.Estado.UltimoProyectoId);
		Assert.Equal(ModoVisual.WebCore, datosDespues.Estado.ModoVisual);
		Assert.NotEqual(datosAntes, JsonSerializer.Serialize(datosDespues));
	}

	[Fact]
	public void FalloDeEscrituraDevuelveResultadoYDejaDatosIntactos()
	{
		var repositorio = new RepositorioContador();
		var servicio = new ServicioEstado(repositorio);
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		string antes = JsonSerializer.Serialize(repositorio.Datos);
		repositorio.FallarAplicar = true;

		Resultado resultadoModo = servicio.GuardarModo(ModoVisual.WebCore);
		Resultado resultadoVentana = servicio.GuardarVentana(proyectoId, CrearVentana(TipoVentana.Notas));

		Assert.Equal(CodigoError.FalloEscritura, resultadoModo.Codigo);
		Assert.Equal(CodigoError.FalloEscritura, resultadoVentana.Codigo);
		Assert.Equal(antes, JsonSerializer.Serialize(repositorio.Datos));
	}

	private static Guid AgregarProyecto(RepositorioContador repositorio, string nombre, DateTimeOffset? archivadoEn = null)
	{
		Guid id = Guid.NewGuid();
		repositorio.Aplicar(datos => datos.Proyectos.Add(new Proyecto
		{
			Id = id,
			Nombre = nombre,
			CreadoEnUtc = Ahora,
			UltimaInteraccionUtc = Ahora,
			ArchivadoEnUtc = archivadoEn
		}));
		return id;
	}

	private static EstadoVentana CrearVentana(
		TipoVentana tipo,
		double x = 1,
		double y = 2,
		double ancho = 300,
		double alto = 200,
		bool abierta = true)
		=> new()
		{
			Tipo = tipo,
			X = x,
			Y = y,
			Ancho = ancho,
			Alto = alto,
			Abierta = abierta
		};

	private sealed class RepositorioContador : IRepositorio
	{
		private readonly RepositorioMemoria _interno = new();
		public int LlamadasAplicar { get; set; }
		public bool FallarAplicar { get; set; }
		public DatosCantask Datos => _interno.Datos;

		public ResultadoCarga Cargar() => _interno.Cargar();
		public Resultado Aplicar(Action<DatosCantask> cambio)
		{
			LlamadasAplicar++;
			return FallarAplicar
				? new Resultado(false, CodigoError.FalloEscritura, "Fallo de prueba.")
				: _interno.Aplicar(cambio);
		}
		public Resultado Exportar(string rutaDestino) => _interno.Exportar(rutaDestino);
	}
}
