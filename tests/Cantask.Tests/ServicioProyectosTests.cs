using System;
using System.Linq;
using System.Text.Json;
using Xunit;

public sealed class ServicioProyectosTests
{
	private static readonly DateTimeOffset Ahora = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

	[Theory]
	[InlineData(13, 0, IndicadorActividad.Activo)]
	[InlineData(14, 0, IndicadorActividad.Activo)]
	[InlineData(14, 1, IndicadorActividad.Aletargado)]
	public void IndicadorRespetaElLimiteDeCatorceDias(int dias, int ticksAdicionales, IndicadorActividad esperado)
	{
		var repositorio = new RepositorioContador();
		var servicio = CrearServicio(repositorio);
		Guid id = AgregarProyecto(repositorio, Ahora - TimeSpan.FromDays(dias) - TimeSpan.FromTicks(ticksAdicionales));

		Assert.Equal(esperado, servicio.ObtenerIndicador(id));
		Assert.Equal(IndicadorActividad.Aletargado, servicio.ObtenerIndicador(Guid.NewGuid()));
	}

	[Fact]
	public void ArchivarYRestaurarConservanHijosYUltimaInteraccion()
	{
		var repositorio = new RepositorioContador();
		var servicio = CrearServicio(repositorio);
		Guid id = Guid.NewGuid();
		var nota = new NotaDatos { Id = Guid.NewGuid(), ProyectoId = id, Texto = "nota" };
		var pensamiento = new Pensamiento { Id = Guid.NewGuid(), ProyectoId = id, Titulo = "idea" };
		var relacion = new Relacion { Id = Guid.NewGuid(), OrigenId = pensamiento.Id, DestinoId = Guid.NewGuid() };
		var intervalo = new IntervaloTiempo { Id = Guid.NewGuid(), InicioUtc = Ahora };
		repositorio.Aplicar(datos =>
		{
			datos.Proyectos.Add(CrearProyecto(id, Ahora - TimeSpan.FromDays(3)));
			datos.Notas.Add(nota);
			datos.Pensamientos.Add(pensamiento);
			datos.Relaciones.Add(relacion);
			datos.Intervalos.Add(intervalo);
		});
		string notasAntes = JsonSerializer.Serialize(repositorio.Datos.Notas);
		string pensamientosAntes = JsonSerializer.Serialize(repositorio.Datos.Pensamientos);
		string relacionesAntes = JsonSerializer.Serialize(repositorio.Datos.Relaciones);
		string intervalosAntes = JsonSerializer.Serialize(repositorio.Datos.Intervalos);
		DateTimeOffset interaccionAntes = repositorio.Datos.Proyectos.Single().UltimaInteraccionUtc;

		Assert.True(servicio.Archivar(id).Exito);
		Assert.Empty(servicio.Listar(false));
		Assert.Equal(interaccionAntes, repositorio.Datos.Proyectos.Single().UltimaInteraccionUtc);
		Assert.True(servicio.Restaurar(id).Exito);
		Assert.Single(servicio.Listar(false));
		Assert.Equal(interaccionAntes, repositorio.Datos.Proyectos.Single().UltimaInteraccionUtc);
		Assert.Equal(notasAntes, JsonSerializer.Serialize(repositorio.Datos.Notas));
		Assert.Equal(pensamientosAntes, JsonSerializer.Serialize(repositorio.Datos.Pensamientos));
		Assert.Equal(relacionesAntes, JsonSerializer.Serialize(repositorio.Datos.Relaciones));
		Assert.Equal(intervalosAntes, JsonSerializer.Serialize(repositorio.Datos.Intervalos));
	}

	[Fact]
	public void AbrirActualizaInteraccionYUltimoProyectoEnUnaAplicacion()
	{
		var repositorio = new RepositorioContador();
		var reloj = new RelojFalso { AhoraUtc = Ahora };
		var servicio = new ServicioProyectos(repositorio, reloj);
		Guid id = AgregarProyecto(repositorio, Ahora - TimeSpan.FromDays(20));
		repositorio.LlamadasAplicar = 0;
		DateTimeOffset ahora = Ahora + TimeSpan.FromMinutes(5);
		reloj.AhoraUtc = ahora;

		Resultado resultado = servicio.Abrir(id);

		Assert.True(resultado.Exito);
		Assert.Equal(1, repositorio.LlamadasAplicar);
		Assert.Equal(ahora, repositorio.Datos.Proyectos.Single().UltimaInteraccionUtc);
		Assert.Equal(id, repositorio.Datos.Estado.UltimoProyectoId);
	}

	[Fact]
	public void CrearFelizInicializaEtapaYFechasYDevuelveCopia()
	{
		var repositorio = new RepositorioContador();
		var reloj = new RelojFalso { AhoraUtc = Ahora };
		var servicio = new ServicioProyectos(repositorio, reloj);

		Resultado<Proyecto> resultado = servicio.Crear("  Nuevo proyecto  ", "Descripción");

		Assert.True(resultado.Exito);
		Assert.Equal(CicloVital.Germinando, resultado.Valor.Etapa);
		Assert.Equal(Ahora, resultado.Valor.CreadoEnUtc);
		Assert.Equal(Ahora, resultado.Valor.UltimaInteraccionUtc);
		Proyecto guardado = repositorio.Datos.Proyectos.Single();
		Assert.Equal(resultado.Valor.Id, guardado.Id);
		Assert.NotSame(resultado.Valor, guardado);
	}

	[Fact]
	public void EditarFelizRecortaTextosYPreservaInteraccionYEtapa()
	{
		var repositorio = new RepositorioContador();
		var servicio = CrearServicio(repositorio);
		Guid id = Guid.NewGuid();
		DateTimeOffset interaccionOriginal = Ahora - TimeSpan.FromDays(4);
		DateTimeOffset creacionOriginal = Ahora - TimeSpan.FromDays(10);
		repositorio.Aplicar(datos => datos.Proyectos.Add(new Proyecto
		{
			Id = id,
			Nombre = "Nombre anterior",
			Descripcion = "Descripción anterior",
			Etapa = CicloVital.Floreciendo,
			CreadoEnUtc = creacionOriginal,
			UltimaInteraccionUtc = interaccionOriginal
		}));

		Resultado resultado = servicio.Editar(id, "  Nombre nuevo  ", "  Descripción nueva  ");

		Assert.True(resultado.Exito);
		Proyecto guardado = repositorio.Datos.Proyectos.Single();
		Assert.Equal("Nombre nuevo", guardado.Nombre);
		Assert.Equal("Descripción nueva", guardado.Descripcion);
		Assert.Equal(interaccionOriginal, guardado.UltimaInteraccionUtc);
		Assert.Equal(CicloVital.Floreciendo, guardado.Etapa);
		Assert.Equal(creacionOriginal, guardado.CreadoEnUtc);
	}

	[Theory]
	[InlineData(null, CodigoError.ValidacionFallida)]
	[InlineData("", CodigoError.ValidacionFallida)]
	[InlineData("   ", CodigoError.ValidacionFallida)]
	[InlineData("200", CodigoError.Ninguno)]
	[InlineData("201", CodigoError.ValidacionFallida)]
	public void CrearValidaLongitudYNormalizaNombre(string nombre, CodigoError esperado)
	{
		var repositorio = new RepositorioContador();
		var servicio = CrearServicio(repositorio);
		string entrada = nombre switch
		{
			"200" => new string('x', 200),
			"201" => new string('x', 201),
			_ => nombre
		};

		Resultado<Proyecto> resultado = servicio.Crear(entrada, null);

		Assert.Equal(esperado, resultado.Codigo);
		Assert.Equal(esperado == CodigoError.Ninguno ? 1 : 0, repositorio.LlamadasAplicar);
		if (resultado.Exito)
		{
			Assert.Equal(200, resultado.Valor.Nombre.Length);
			Assert.Equal(string.Empty, resultado.Valor.Descripcion);
			Assert.NotSame(resultado.Valor, repositorio.Datos.Proyectos.Single());
		}
	}

	[Fact]
	public void ValidacionDeDescripcionYNoEncontradosNoLlamanAplicar()
	{
		var repositorio = new RepositorioContador();
		var servicio = CrearServicio(repositorio);

		Assert.Equal(CodigoError.ValidacionFallida, servicio.Crear("Nombre", new string('x', 20001)).Codigo);
		Guid ausente = Guid.NewGuid();
		Assert.Equal(CodigoError.NoEncontrado, servicio.Editar(ausente, "Nombre", "").Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.CambiarEtapa(ausente, CicloVital.Germinando).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Archivar(ausente).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Restaurar(ausente).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Abrir(ausente).Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);
	}

	[Fact]
	public void RechazaTransicionesInvalidasYSoloCambiaEtapaCuandoEsDistinta()
	{
		var repositorio = new RepositorioContador();
		var servicio = CrearServicio(repositorio);
		Guid id = AgregarProyecto(repositorio, Ahora);
		repositorio.LlamadasAplicar = 0;

		Assert.Equal(CodigoError.ValidacionFallida, servicio.CambiarEtapa(id, (CicloVital)99).Codigo);
		Assert.True(servicio.CambiarEtapa(id, CicloVital.Germinando).Exito);
		Assert.Equal(0, repositorio.LlamadasAplicar);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Restaurar(id).Codigo);
		Assert.True(servicio.Archivar(id).Exito);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Archivar(id).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Editar(id, "Nombre", "").Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.CambiarEtapa(id, CicloVital.Creciendo).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Abrir(id).Codigo);
		Assert.True(servicio.Restaurar(id).Exito);
	}

	[Fact]
	public void FalloDeAplicarNoAlteraDatos()
	{
		var repositorio = new RepositorioContador();
		var servicio = CrearServicio(repositorio);
		Guid id = AgregarProyecto(repositorio, Ahora);
		string antes = JsonSerializer.Serialize(repositorio.Datos);
		repositorio.FallarAplicar = true;

		Resultado resultado = servicio.Archivar(id);

		Assert.False(resultado.Exito);
		Assert.Equal(CodigoError.FalloEscritura, resultado.Codigo);
		Assert.Equal(antes, JsonSerializer.Serialize(repositorio.Datos));
	}

	[Fact]
	public void ListarOrdenaDevuelveCopiasYSoloIncluyeArchivadosCuandoSeSolicita()
	{
		var repositorio = new RepositorioContador();
		var servicio = CrearServicio(repositorio);
		Guid antiguo = Guid.NewGuid();
		Guid reciente = Guid.NewGuid();
		Guid archivado = Guid.NewGuid();
		repositorio.Aplicar(datos =>
		{
			datos.Proyectos.Add(CrearProyecto(antiguo, Ahora - TimeSpan.FromDays(2)));
			datos.Proyectos.Add(CrearProyecto(reciente, Ahora));
			datos.Proyectos.Add(new Proyecto
			{
				Id = archivado,
				Nombre = "Archivado",
				CreadoEnUtc = Ahora,
				UltimaInteraccionUtc = Ahora,
				ArchivadoEnUtc = Ahora
			});
		});

		var activos = servicio.Listar(false);
		Assert.Equal(new[] { reciente, antiguo }, activos.Select(proyecto => proyecto.Id));
		Assert.Equal(3, servicio.Listar(true).Count);
		Assert.NotSame(repositorio.Datos.Proyectos.Single(proyecto => proyecto.Id == reciente), activos[0]);
	}

	private static IServicioProyectos CrearServicio(RepositorioContador repositorio)
		=> new ServicioProyectos(repositorio, new RelojFalso { AhoraUtc = Ahora });

	private static Guid AgregarProyecto(RepositorioContador repositorio, DateTimeOffset interaccion)
	{
		Guid id = Guid.NewGuid();
		repositorio.Aplicar(datos => datos.Proyectos.Add(CrearProyecto(id, interaccion)));
		return id;
	}

	private static Proyecto CrearProyecto(Guid id, DateTimeOffset interaccion)
		=> new()
		{
			Id = id,
			Nombre = "Proyecto",
			CreadoEnUtc = interaccion,
			UltimaInteraccionUtc = interaccion
		};

	private sealed class RelojFalso : IReloj
	{
		public DateTimeOffset AhoraUtc { get; set; }
		public TimeZoneInfo ZonaLocal => TimeZoneInfo.Utc;
	}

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
