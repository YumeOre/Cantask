using System;
using System.Linq;
using System.Text.Json;
using Xunit;

public sealed class ServicioNotasTests
{
	private static readonly DateTimeOffset Ahora = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

	[Fact]
	public void CrearAceptaTextoVacioRecortaYActualizaProyectoEnLaMismaEscritura()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto", Ahora - TimeSpan.FromDays(1));
		Guid otroProyectoId = AgregarProyecto(repositorio, "Otro", Ahora - TimeSpan.FromDays(2));
		var reloj = new RelojFalso { AhoraUtc = Ahora };
		var servicio = new ServicioNotas(repositorio, reloj);
		repositorio.LlamadasAplicar = 0;

		Resultado<NotaDatos> resultado = servicio.Crear(proyectoId, "  nota recortada  ");

		Assert.True(resultado.Exito);
		Assert.Equal("nota recortada", resultado.Valor.Texto);
		Assert.Equal(proyectoId, resultado.Valor.ProyectoId);
		Assert.Equal(Ahora, resultado.Valor.CreadaEnUtc);
		Assert.Equal(Ahora, resultado.Valor.ModificadaEnUtc);
		Assert.Null(resultado.Valor.ConvertidaEnId);
		Assert.Null(resultado.Valor.ArchivadoEnUtc);
		Assert.NotSame(resultado.Valor, repositorio.Datos.Notas.Single());
		Assert.Equal(1, repositorio.LlamadasAplicar);
		Assert.Equal(Ahora, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
		Assert.Equal(Ahora - TimeSpan.FromDays(2), BuscarProyecto(repositorio, otroProyectoId).UltimaInteraccionUtc);
	}

	[Fact]
	public void TextoNuloYVacioSeAceptanYVeinteMilCaracteresSonValidos()
	{
		var repositorio = new RepositorioFalso();
		var servicio = CrearServicio(repositorio);

		Resultado<NotaDatos> nulo = servicio.Crear(null, null);
		Resultado<NotaDatos> vacioLiteral = servicio.Crear(null, string.Empty);
		Resultado<NotaDatos> vacio = servicio.Crear(null, "   ");
		Resultado<NotaDatos> maximo = servicio.Crear(null, new string('x', 20000));

		Assert.True(nulo.Exito);
		Assert.Equal(string.Empty, nulo.Valor.Texto);
		Assert.True(vacioLiteral.Exito);
		Assert.Equal(string.Empty, vacioLiteral.Valor.Texto);
		Assert.True(vacio.Exito);
		Assert.Equal(string.Empty, vacio.Valor.Texto);
		Assert.True(maximo.Exito);
		Assert.Equal(20000, maximo.Valor.Texto.Length);
	}

	[Fact]
	public void TextoDemasiadoLargoYProyectosInexistentesNoEscriben()
	{
		var repositorio = new RepositorioFalso();
		var servicio = CrearServicio(repositorio);
		Guid inexistente = Guid.NewGuid();

		Assert.Equal(CodigoError.ValidacionFallida, servicio.Crear(null, new string('x', 20001)).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Crear(inexistente, "texto").Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.Editar(Guid.NewGuid(), new string('x', 20001), null).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Editar(Guid.NewGuid(), "texto", inexistente).Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);
	}

	[Fact]
	public void EditarActualizaNotaYProyectoDestinoPeroNoElProyectoAnterior()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoAnterior = AgregarProyecto(repositorio, "Anterior", Ahora - TimeSpan.FromDays(3));
		Guid proyectoDestino = AgregarProyecto(repositorio, "Destino", Ahora - TimeSpan.FromDays(2));
		Guid otroProyecto = AgregarProyecto(repositorio, "Sin cambios", Ahora - TimeSpan.FromDays(4));
		Guid notaId = Guid.NewGuid();
		DateTimeOffset creada = Ahora - TimeSpan.FromDays(5);
		DateTimeOffset modificada = Ahora - TimeSpan.FromDays(1);
		repositorio.Aplicar(datos => datos.Notas.Add(new NotaDatos
		{
			Id = notaId,
			ProyectoId = proyectoAnterior,
			Texto = "antes",
			CreadaEnUtc = creada,
			ModificadaEnUtc = modificada
		}));
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		Resultado resultado = servicio.Editar(notaId, "  texto nuevo  ", proyectoDestino);

		Assert.True(resultado.Exito);
		Assert.Equal(1, repositorio.LlamadasAplicar);
		NotaDatos editada = repositorio.Datos.Notas.Single();
		Assert.Equal("texto nuevo", editada.Texto);
		Assert.Equal(proyectoDestino, editada.ProyectoId);
		Assert.Equal(creada, editada.CreadaEnUtc);
		Assert.Equal(Ahora, editada.ModificadaEnUtc);
		Assert.Equal(Ahora - TimeSpan.FromDays(3), BuscarProyecto(repositorio, proyectoAnterior).UltimaInteraccionUtc);
		Assert.Equal(Ahora, BuscarProyecto(repositorio, proyectoDestino).UltimaInteraccionUtc);
		Assert.Equal(Ahora - TimeSpan.FromDays(4), BuscarProyecto(repositorio, otroProyecto).UltimaInteraccionUtc);
	}

	[Fact]
	public void ListarFiltraArchivadasProyectoYSinProyectoOrdenaYDevuelveCopias()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto", Ahora);
		Guid otroProyectoId = AgregarProyecto(repositorio, "Otro", Ahora);
		Guid notaProyecto = AgregarNota(repositorio, proyectoId, "proyecto", Ahora - TimeSpan.FromDays(3));
		Guid notaSinProyecto = AgregarNota(repositorio, null, "sin proyecto", Ahora - TimeSpan.FromDays(2));
		Guid notaArchivada = AgregarNota(repositorio, proyectoId, "archivada", Ahora - TimeSpan.FromDays(1), Ahora);
		AgregarNota(repositorio, otroProyectoId, "otro", Ahora);
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		var actuales = servicio.Listar(proyectoId, false);
		var todas = servicio.Listar(proyectoId, true);
		var sinProyecto = servicio.Listar(null, true);

		Assert.Equal(new[] { notaSinProyecto, notaProyecto }, actuales.Select(nota => nota.Id));
		Assert.Equal(new[] { notaArchivada, notaSinProyecto, notaProyecto }, todas.Select(nota => nota.Id));
		Assert.Equal(new[] { notaSinProyecto }, sinProyecto.Select(nota => nota.Id));
		Assert.NotSame(repositorio.Datos.Notas.Single(nota => nota.Id == notaProyecto), actuales.Single(nota => nota.Id == notaProyecto));
		Assert.Equal(0, repositorio.LlamadasAplicar);
	}

	[Fact]
	public void ArchivarYRestaurarNoCambianModificacionNiInteraccionDelProyecto()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto", Ahora - TimeSpan.FromDays(2));
		Guid notaId = AgregarNota(repositorio, proyectoId, "nota", Ahora - TimeSpan.FromDays(1));
		DateTimeOffset interaccionAntes = BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc;
		DateTimeOffset modificacionAntes = repositorio.Datos.Notas.Single().ModificadaEnUtc;
		var servicio = CrearServicio(repositorio);

		Assert.True(servicio.Archivar(notaId).Exito);
		NotaDatos archivada = repositorio.Datos.Notas.Single();
		Assert.Equal(modificacionAntes, archivada.ModificadaEnUtc);
		Assert.Equal(Ahora, archivada.ArchivadoEnUtc);
		Assert.Equal(interaccionAntes, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
		Assert.True(servicio.Restaurar(notaId).Exito);
		NotaDatos restaurada = repositorio.Datos.Notas.Single();
		Assert.Null(restaurada.ArchivadoEnUtc);
		Assert.Equal(modificacionAntes, restaurada.ModificadaEnUtc);
		Assert.Equal(interaccionAntes, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
	}

	[Fact]
	public void NotaConvertidaNoSeRestauraYLaValidacionTienePrecedencia()
	{
		var repositorio = new RepositorioFalso();
		Guid convertidaEnId = Guid.NewGuid();
		Guid notaId = Guid.NewGuid();
		repositorio.Aplicar(datos => datos.Notas.Add(new NotaDatos
		{
			Id = notaId,
			Texto = "convertida",
			ModificadaEnUtc = Ahora,
			ConvertidaEnId = convertidaEnId
		}));
		var servicio = CrearServicio(repositorio);
		string antes = JsonSerializer.Serialize(repositorio.Datos);
		repositorio.LlamadasAplicar = 0;

		Resultado resultado = servicio.Restaurar(notaId);

		Assert.Equal(CodigoError.ValidacionFallida, resultado.Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);
		Assert.Equal(antes, JsonSerializer.Serialize(repositorio.Datos));
	}

	[Fact]
	public void ErroresDeExistenciaYEstadosArchivadosNoLlamanAplicar()
	{
		var repositorio = new RepositorioFalso();
		Guid archivadaId = AgregarNota(repositorio, null, "archivada", Ahora, Ahora);
		Guid activaId = AgregarNota(repositorio, null, "activa", Ahora);
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		Assert.Equal(CodigoError.NoEncontrado, servicio.Editar(Guid.NewGuid(), "texto", null).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Archivar(Guid.NewGuid()).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Restaurar(Guid.NewGuid()).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Editar(archivadaId, "texto", null).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Archivar(archivadaId).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Restaurar(activaId).Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);
	}

	[Fact]
	public void FalloDeEscrituraSeDevuelveYSusDatosQuedanIntactos()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto", Ahora);
		Guid notaId = AgregarNota(repositorio, proyectoId, "nota", Ahora);
		string antes = JsonSerializer.Serialize(repositorio.Datos);
		var servicio = CrearServicio(repositorio);
		repositorio.FallarAplicar = true;

		Resultado<NotaDatos> crear = servicio.Crear(proyectoId, "nueva");
		Resultado editar = servicio.Editar(notaId, "editada", proyectoId);
		Resultado archivar = servicio.Archivar(notaId);
		Assert.Equal(antes, JsonSerializer.Serialize(repositorio.Datos));
		repositorio.FallarAplicar = false;
		Assert.True(servicio.Archivar(notaId).Exito);
		string archivadoAntesDeFallo = JsonSerializer.Serialize(repositorio.Datos);
		repositorio.FallarAplicar = true;
		Resultado restaurar = servicio.Restaurar(notaId);

		Assert.Equal(CodigoError.FalloEscritura, crear.Codigo);
		Assert.Equal(CodigoError.FalloEscritura, editar.Codigo);
		Assert.Equal(CodigoError.FalloEscritura, archivar.Codigo);
		Assert.Equal(CodigoError.FalloEscritura, restaurar.Codigo);
		Assert.Equal(archivadoAntesDeFallo, JsonSerializer.Serialize(repositorio.Datos));
		Assert.NotEqual(antes, archivadoAntesDeFallo);
	}

	private static ServicioNotas CrearServicio(RepositorioFalso repositorio)
		=> new(repositorio, new RelojFalso { AhoraUtc = Ahora });

	private static Guid AgregarProyecto(RepositorioFalso repositorio, string nombre, DateTimeOffset ultimaInteraccion)
	{
		Guid id = Guid.NewGuid();
		repositorio.Aplicar(datos => datos.Proyectos.Add(new Proyecto
		{
			Id = id,
			Nombre = nombre,
			CreadoEnUtc = ultimaInteraccion,
			UltimaInteraccionUtc = ultimaInteraccion
		}));
		return id;
	}

	private static Guid AgregarNota(
		RepositorioFalso repositorio,
		Guid? proyectoId,
		string texto,
		DateTimeOffset modificada,
		DateTimeOffset? archivada = null)
	{
		Guid id = Guid.NewGuid();
		repositorio.Aplicar(datos => datos.Notas.Add(new NotaDatos
		{
			Id = id,
			ProyectoId = proyectoId,
			Texto = texto,
			CreadaEnUtc = modificada - TimeSpan.FromDays(1),
			ModificadaEnUtc = modificada,
			ArchivadoEnUtc = archivada
		}));
		return id;
	}

	private static Proyecto BuscarProyecto(RepositorioFalso repositorio, Guid id)
		=> repositorio.Datos.Proyectos.Single(proyecto => proyecto.Id == id);

	private sealed class RelojFalso : IReloj
	{
		public DateTimeOffset AhoraUtc { get; set; }
		public TimeZoneInfo ZonaLocal => TimeZoneInfo.Utc;
	}

	private sealed class RepositorioFalso : IRepositorio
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
