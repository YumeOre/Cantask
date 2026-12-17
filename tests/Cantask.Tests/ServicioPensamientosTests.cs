using System;
using System.Linq;
using System.Text.Json;
using Xunit;

public sealed class ServicioPensamientosTests
{
	private static readonly DateTimeOffset Ahora = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

	[Fact]
	public void CrearValidaCamposYGuardaTextoRecortado()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		var reloj = new RelojFalso { AhoraUtc = Ahora };
		var servicio = new ServicioPensamientos(repositorio, reloj);
		repositorio.LlamadasAplicar = 0;

		Resultado<Pensamiento> resultado = servicio.Crear(proyectoId, TipoPensamiento.Recurso, "  Título  ", "  Contenido  ", "  https://ejemplo.test/r  ");

		Assert.True(resultado.Exito);
		Assert.Equal("Título", resultado.Valor.Titulo);
		Assert.Equal("Contenido", resultado.Valor.Contenido);
		Assert.Equal("https://ejemplo.test/r", resultado.Valor.Url);
		Assert.Equal(Ahora, resultado.Valor.CreadoEnUtc);
		Assert.Equal(Ahora, resultado.Valor.ModificadoEnUtc);
		Assert.Null(resultado.Valor.CompletadoEnUtc);
		Assert.Null(resultado.Valor.ArchivadoEnUtc);
		Assert.NotSame(resultado.Valor, repositorio.Datos.Pensamientos.Single());
		Assert.Equal(1, repositorio.LlamadasAplicar);
		Assert.Equal(Ahora, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
	}

	[Fact]
	public void CrearRechazaCamposInvalidosYProyectosNoDisponiblesSinEscribir()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Archivado", Ahora);
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		Assert.Equal(CodigoError.ValidacionFallida, servicio.Crear(proyectoId, TipoPensamiento.Idea, "  ", "", null).Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.Crear(proyectoId, TipoPensamiento.Idea, new string('x', 201), "", null).Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.Crear(proyectoId, TipoPensamiento.Idea, "título", new string('x', 20001), null).Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.Crear(proyectoId, TipoPensamiento.Recurso, "título", "", new string('x', 2001)).Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.Crear(proyectoId, (TipoPensamiento)99, "título", "", null).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Crear(Guid.NewGuid(), TipoPensamiento.Idea, "título", "", null).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Crear(proyectoId, TipoPensamiento.Idea, "título", "", null).Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);

		Resultado<Pensamiento> tituloMaximo = servicio.Crear(AgregarProyecto(repositorio, "Activo"), TipoPensamiento.Idea, new string('t', 200), "", null);
		Resultado<Pensamiento> contenidoMaximo = servicio.Crear(tituloMaximo.Valor.ProyectoId, TipoPensamiento.Idea, "título", new string('c', 20000), null);
		Resultado<Pensamiento> urlMaxima = servicio.Crear(tituloMaximo.Valor.ProyectoId, TipoPensamiento.Recurso, "recurso", "", new string('u', 2000));
		Assert.True(tituloMaximo.Exito);
		Assert.True(contenidoMaximo.Exito);
		Assert.True(urlMaxima.Exito);
		Assert.Equal(200, tituloMaximo.Valor.Titulo.Length);
		Assert.Equal(20000, contenidoMaximo.Valor.Contenido.Length);
		Assert.Equal(2000, urlMaxima.Valor.Url.Length);
	}

	[Fact]
	public void EditarConservaUrlYCompletadoAlCambiarATipoQueLosOculta()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		Guid pensamientoId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Recurso, "Recurso", "texto", "https://ejemplo.test", Ahora - TimeSpan.FromDays(1), completado: Ahora - TimeSpan.FromHours(2));
		var servicio = CrearServicio(repositorio);

		Resultado resultado = servicio.Editar(pensamientoId, TipoPensamiento.Idea, "  Idea  ", "  contenido nuevo  ", new string('x', 3000));

		Assert.True(resultado.Exito);
		Pensamiento editado = repositorio.Datos.Pensamientos.Single();
		Assert.Equal(TipoPensamiento.Idea, editado.Tipo);
		Assert.Equal("Idea", editado.Titulo);
		Assert.Equal("contenido nuevo", editado.Contenido);
		Assert.Equal("https://ejemplo.test", editado.Url);
		Assert.Equal(Ahora - TimeSpan.FromHours(2), editado.CompletadoEnUtc);
		Assert.Equal(Ahora, editado.ModificadoEnUtc);
	}

	[Fact]
	public void EditarRecortaCamposYActualizaInteraccionDelProyectoDelPensamiento()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto", ultimaInteraccion: Ahora - TimeSpan.FromDays(3));
		Guid otroProyecto = AgregarProyecto(repositorio, "Otro", ultimaInteraccion: Ahora - TimeSpan.FromDays(4));
		Guid pensamientoId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Anterior", "texto", null, Ahora - TimeSpan.FromDays(1));
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		Resultado resultado = servicio.Editar(pensamientoId, TipoPensamiento.Pregunta, "  ¿Nuevo?  ", "  respuesta  ", null);

		Assert.True(resultado.Exito);
		Assert.Equal(1, repositorio.LlamadasAplicar);
		Pensamiento editado = BuscarPensamiento(repositorio, pensamientoId);
		Assert.Equal("¿Nuevo?", editado.Titulo);
		Assert.Equal("respuesta", editado.Contenido);
		Assert.Equal(Ahora, editado.ModificadoEnUtc);
		Assert.Equal(Ahora, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
		Assert.Equal(Ahora - TimeSpan.FromDays(4), BuscarProyecto(repositorio, otroProyecto).UltimaInteraccionUtc);
	}

	[Fact]
	public void MarcarCompletadoSoloAfectaTareasYFijaLaFechaUnaVez()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto", ultimaInteraccion: Ahora - TimeSpan.FromDays(2));
		Guid tareaId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Tarea, "Tarea", "", null, Ahora - TimeSpan.FromDays(1));
		Guid ideaId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Idea", "", null, Ahora - TimeSpan.FromDays(1));
		var reloj = new RelojFalso { AhoraUtc = Ahora };
		var servicio = new ServicioPensamientos(repositorio, reloj);
		repositorio.LlamadasAplicar = 0;

		Assert.True(servicio.MarcarCompletado(tareaId, true).Exito);
		Pensamiento completada = BuscarPensamiento(repositorio, tareaId);
		Assert.Equal(Ahora, completada.CompletadoEnUtc);
		Assert.Equal(Ahora, completada.ModificadoEnUtc);
		Assert.Equal(Ahora, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
		Assert.Equal(1, repositorio.LlamadasAplicar);
		reloj.AhoraUtc = Ahora + TimeSpan.FromHours(1);
		Assert.True(servicio.MarcarCompletado(tareaId, true).Exito);
		Assert.Equal(1, repositorio.LlamadasAplicar);
		Assert.Equal(Ahora, BuscarPensamiento(repositorio, tareaId).CompletadoEnUtc);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.MarcarCompletado(ideaId, true).Codigo);
		Assert.True(servicio.MarcarCompletado(tareaId, false).Exito);
		Assert.Null(BuscarPensamiento(repositorio, tareaId).CompletadoEnUtc);
		Assert.Equal(Ahora + TimeSpan.FromHours(1), BuscarPensamiento(repositorio, tareaId).ModificadoEnUtc);
		Assert.Equal(Ahora + TimeSpan.FromHours(1), BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
	}

	[Fact]
	public void MarcarCompletadoArchivadoDevuelveTransicionInvalida()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		Guid tareaId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Tarea, "Tarea", "", null, Ahora, Ahora);
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		Assert.Equal(CodigoError.TransicionInvalida, servicio.MarcarCompletado(tareaId, true).Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);
	}

	[Fact]
	public void ListarFiltraPensamientosYProyectosArchivadosOrdenaYDevuelveCopias()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		Guid otroProyectoId = AgregarProyecto(repositorio, "Otro");
		Guid reciente = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Reciente", "", null, Ahora);
		Guid antiguo = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Antiguo", "", null, Ahora - TimeSpan.FromDays(1));
		Guid archivado = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Archivado", "", null, Ahora, Ahora);
		AgregarPensamiento(repositorio, otroProyectoId, TipoPensamiento.Idea, "Otro proyecto", "", null, Ahora);
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		var visibles = servicio.Listar(proyectoId, false);
		var todos = servicio.Listar(proyectoId, true);
		Assert.Equal(new[] { reciente, antiguo }, visibles.Select(pensamiento => pensamiento.Id));
		Assert.Equal(new[] { reciente, archivado, antiguo }, todos.Select(pensamiento => pensamiento.Id));
		Assert.Empty(servicio.Listar(Guid.NewGuid(), true));
		Assert.NotSame(BuscarPensamiento(repositorio, reciente), visibles[0]);
		Assert.Equal(0, repositorio.LlamadasAplicar);

		repositorio.Aplicar(datos => datos.Proyectos[datos.Proyectos.FindIndex(proyecto => proyecto.Id == proyectoId)] = CopiarProyectoArchivado(datos.Proyectos.Single(proyecto => proyecto.Id == proyectoId)));
		Assert.Empty(servicio.Listar(proyectoId, false));
		Assert.Equal(3, servicio.Listar(proyectoId, true).Count);
	}

	[Fact]
	public void BuscarIgnoraMayusculasYDiacriticosEnTituloContenidoYUrl()
	{
		var repositorio = new RepositorioFalso();
		Guid primerProyecto = AgregarProyecto(repositorio, "Primero");
		Guid segundoProyecto = AgregarProyecto(repositorio, "Segundo");
		Guid tituloId = AgregarPensamiento(repositorio, primerProyecto, TipoPensamiento.Idea, "Café en la mañana", "", null, Ahora);
		Guid contenidoId = AgregarPensamiento(repositorio, primerProyecto, TipoPensamiento.Concepto, "Contenido", "Información ÚTIL", null, Ahora - TimeSpan.FromMinutes(1));
		Guid urlId = AgregarPensamiento(repositorio, segundoProyecto, TipoPensamiento.Recurso, "Sitio", "", "https://ejemplo.test/résumé", Ahora - TimeSpan.FromMinutes(2));
		var servicio = CrearServicio(repositorio);

		Assert.Equal(tituloId, Assert.Single(servicio.Buscar(" CAFE ", primerProyecto, false)).Id);
		Assert.Equal(contenidoId, Assert.Single(servicio.Buscar("util", primerProyecto, false)).Id);
		Assert.Equal(urlId, Assert.Single(servicio.Buscar("RESUME", null, false)).Id);
		Assert.Empty(servicio.Buscar("", primerProyecto, true));
		Assert.Empty(servicio.Buscar("   ", null, true));
		Assert.Empty(servicio.Buscar("cafe", Guid.NewGuid(), true));
	}

	[Fact]
	public void BuscarIncluyeArchivadosSoloCuandoSeSolicita()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoActivo = AgregarProyecto(repositorio, "Activo");
		Guid proyectoArchivado = AgregarProyecto(repositorio, "Archivado", Ahora);
		Guid pensamientoArchivado = AgregarPensamiento(repositorio, proyectoActivo, TipoPensamiento.Idea, "Coincide archivado", "", null, Ahora, Ahora);
		Guid pensamientoDeProyectoArchivado = AgregarPensamiento(repositorio, proyectoArchivado, TipoPensamiento.Idea, "Coincide proyecto archivado", "", null, Ahora);
		var servicio = CrearServicio(repositorio);

		Assert.Empty(servicio.Buscar("coincide", null, false));
		Assert.Equal(new[] { pensamientoArchivado, pensamientoDeProyectoArchivado }, servicio.Buscar("coincide", null, true).Select(pensamiento => pensamiento.Id));
	}

	[Fact]
	public void ConvertirNotaCreaPensamientoYArchivaNotaEnUnaAplicacion()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto", ultimaInteraccion: Ahora - TimeSpan.FromDays(2));
		string titulo = new string('t', 205);
		string texto = "  \r\n  " + titulo + "  \r\ncontenido completo";
		Guid notaId = AgregarNota(repositorio, proyectoId, texto, Ahora - TimeSpan.FromDays(1));
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		Resultado<Pensamiento> resultado = servicio.ConvertirNota(notaId, proyectoId, TipoPensamiento.Tarea);

		Assert.True(resultado.Exito);
		Assert.Equal(1, repositorio.LlamadasAplicar);
		Assert.Equal(new string('t', 200), resultado.Valor.Titulo);
		Assert.Equal(texto, resultado.Valor.Contenido);
		Assert.Equal(proyectoId, resultado.Valor.ProyectoId);
		Assert.Null(resultado.Valor.Url);
		Assert.NotSame(resultado.Valor, BuscarPensamiento(repositorio, resultado.Valor.Id));
		NotaDatos convertida = BuscarNota(repositorio, notaId);
		Assert.Equal(resultado.Valor.Id, convertida.ConvertidaEnId);
		Assert.Equal(Ahora, convertida.ArchivadoEnUtc);
		Assert.Equal(Ahora - TimeSpan.FromDays(1), convertida.ModificadaEnUtc);
		Assert.Equal(Ahora, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
	}

	[Fact]
	public void ConvertirNotaRechazaCasosInvalidosSinAplicar()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		Guid proyectoArchivado = AgregarProyecto(repositorio, "Archivado", Ahora);
		Guid notaId = AgregarNota(repositorio, null, "línea", Ahora);
		Guid notaVacia = AgregarNota(repositorio, null, "   ", Ahora);
		Guid notaArchivada = AgregarNota(repositorio, null, "archivada", Ahora, Ahora);
		Guid notaConvertida = AgregarNota(repositorio, null, "convertida", Ahora);
		repositorio.Aplicar(datos =>
		{
			int indice = datos.Notas.FindIndex(nota => nota.Id == notaConvertida);
			datos.Notas[indice] = CopiarNotaConvertida(datos.Notas[indice], Guid.NewGuid());
		});
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;

		Assert.Equal(CodigoError.NoEncontrado, servicio.ConvertirNota(Guid.NewGuid(), proyectoId, TipoPensamiento.Idea).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.ConvertirNota(notaId, Guid.NewGuid(), TipoPensamiento.Idea).Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.ConvertirNota(notaConvertida, proyectoId, TipoPensamiento.Idea).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.ConvertirNota(notaArchivada, proyectoId, TipoPensamiento.Idea).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.ConvertirNota(notaId, proyectoArchivado, TipoPensamiento.Idea).Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.ConvertirNota(notaVacia, proyectoId, TipoPensamiento.Idea).Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.ConvertirNota(notaId, proyectoId, (TipoPensamiento)99).Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);
	}

	[Fact]
	public void UrlAbribleSoloPermiteUriAbsolutasHttpYHttps()
	{
		var servicio = CrearServicio(new RepositorioFalso());

		Assert.True(servicio.EsUrlAbrible("  HTTPS://ejemplo.test/ruta  "));
		Assert.True(servicio.EsUrlAbrible("http://ejemplo.test"));
		Assert.False(servicio.EsUrlAbrible(null));
		Assert.False(servicio.EsUrlAbrible("  "));
		Assert.False(servicio.EsUrlAbrible("/ruta/relativa"));
		Assert.False(servicio.EsUrlAbrible("file:///tmp/archivo"));
		Assert.False(servicio.EsUrlAbrible("javascript:alert(1)"));
		Assert.False(servicio.EsUrlAbrible("ftp://ejemplo.test"));
	}

	[Fact]
	public void ArchivarYRestaurarNoCambianInteraccionNiModificacion()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto", ultimaInteraccion: Ahora - TimeSpan.FromDays(2));
		DateTimeOffset interaccionOriginal = BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc;
		Guid pensamientoId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Idea", "", null, Ahora - TimeSpan.FromDays(1));
		var servicio = CrearServicio(repositorio);

		Assert.True(servicio.Archivar(pensamientoId).Exito);
		Assert.Equal(Ahora - TimeSpan.FromDays(1), BuscarPensamiento(repositorio, pensamientoId).ModificadoEnUtc);
		Assert.Equal(interaccionOriginal, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
		Assert.True(servicio.Restaurar(pensamientoId).Exito);
		Assert.Null(BuscarPensamiento(repositorio, pensamientoId).ArchivadoEnUtc);
		Assert.Equal(Ahora - TimeSpan.FromDays(1), BuscarPensamiento(repositorio, pensamientoId).ModificadoEnUtc);
		Assert.Equal(interaccionOriginal, BuscarProyecto(repositorio, proyectoId).UltimaInteraccionUtc);
	}

	[Fact]
	public void ErroresDeEscrituraYTransicionNoMutanDatosNiLlamanAplicar()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		Guid pensamientoId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Idea", "", null, Ahora);
		Guid archivadoId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Archivado", "", null, Ahora, archivado: Ahora);
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;
		string antes = JsonSerializer.Serialize(repositorio.Datos);

		Assert.Equal(CodigoError.NoEncontrado, servicio.Editar(Guid.NewGuid(), TipoPensamiento.Idea, "Título", "", null).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.MarcarCompletado(Guid.NewGuid(), true).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Archivar(Guid.NewGuid()).Codigo);
		Assert.Equal(CodigoError.NoEncontrado, servicio.Restaurar(Guid.NewGuid()).Codigo);
		Assert.Equal(CodigoError.ValidacionFallida, servicio.MarcarCompletado(pensamientoId, true).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Restaurar(pensamientoId).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Editar(archivadoId, TipoPensamiento.Idea, "Título", "", null).Codigo);
		Assert.Equal(CodigoError.TransicionInvalida, servicio.Archivar(archivadoId).Codigo);
		Assert.Equal(0, repositorio.LlamadasAplicar);

		repositorio.FallarAplicar = true;
		Resultado<Pensamiento> crear = servicio.Crear(proyectoId, TipoPensamiento.Idea, "Nuevo", "", null);
		Assert.Equal(CodigoError.FalloEscritura, crear.Codigo);
		Assert.Equal(antes, JsonSerializer.Serialize(repositorio.Datos));
	}

	[Fact]
	public void FalloEscrituraEnOperacionesDePensamientosNoMutaDatos()
	{
		var repositorio = new RepositorioFalso();
		Guid proyectoId = AgregarProyecto(repositorio, "Proyecto");
		Guid pensamientoId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Tarea, "Tarea", "texto", null, Ahora);
		Guid pensamientoArchivadoId = AgregarPensamiento(repositorio, proyectoId, TipoPensamiento.Idea, "Archivado", "texto", null, Ahora, archivado: Ahora);
		Guid notaId = AgregarNota(repositorio, proyectoId, "Nota para convertir", Ahora);
		var servicio = CrearServicio(repositorio);
		repositorio.LlamadasAplicar = 0;
		repositorio.FallarAplicar = true;

		string antesEditar = JsonSerializer.Serialize(repositorio.Datos);
		Assert.Equal(CodigoError.FalloEscritura, servicio.Editar(pensamientoId, TipoPensamiento.Idea, "Editada", "nuevo texto", null).Codigo);
		Assert.Equal(antesEditar, JsonSerializer.Serialize(repositorio.Datos));

		string antesCompletar = JsonSerializer.Serialize(repositorio.Datos);
		Assert.Equal(CodigoError.FalloEscritura, servicio.MarcarCompletado(pensamientoId, true).Codigo);
		Assert.Equal(antesCompletar, JsonSerializer.Serialize(repositorio.Datos));

		string antesArchivar = JsonSerializer.Serialize(repositorio.Datos);
		Assert.Equal(CodigoError.FalloEscritura, servicio.Archivar(pensamientoId).Codigo);
		Assert.Equal(antesArchivar, JsonSerializer.Serialize(repositorio.Datos));

		string antesRestaurar = JsonSerializer.Serialize(repositorio.Datos);
		Assert.Equal(CodigoError.FalloEscritura, servicio.Restaurar(pensamientoArchivadoId).Codigo);
		Assert.Equal(antesRestaurar, JsonSerializer.Serialize(repositorio.Datos));

		int pensamientosAntesConvertir = repositorio.Datos.Pensamientos.Count;
		string antesConvertir = JsonSerializer.Serialize(repositorio.Datos);
		Assert.Equal(CodigoError.FalloEscritura, servicio.ConvertirNota(notaId, proyectoId, TipoPensamiento.Idea).Codigo);
		Assert.Equal(antesConvertir, JsonSerializer.Serialize(repositorio.Datos));
		Assert.Null(BuscarNota(repositorio, notaId).ArchivadoEnUtc);
		Assert.Null(BuscarNota(repositorio, notaId).ConvertidaEnId);
		Assert.Equal(pensamientosAntesConvertir, repositorio.Datos.Pensamientos.Count);
	}

	private static ServicioPensamientos CrearServicio(RepositorioFalso repositorio)
		=> new(repositorio, new RelojFalso { AhoraUtc = Ahora });

	private static Guid AgregarProyecto(
		RepositorioFalso repositorio,
		string nombre,
		DateTimeOffset? archivado = null,
		DateTimeOffset? ultimaInteraccion = null)
	{
		Guid id = Guid.NewGuid();
		repositorio.Aplicar(datos => datos.Proyectos.Add(new Proyecto
		{
			Id = id,
			Nombre = nombre,
			CreadoEnUtc = Ahora,
			UltimaInteraccionUtc = ultimaInteraccion ?? Ahora,
			ArchivadoEnUtc = archivado
		}));
		return id;
	}

	private static Guid AgregarPensamiento(
		RepositorioFalso repositorio,
		Guid proyectoId,
		TipoPensamiento tipo,
		string titulo,
		string contenido,
		string url,
		DateTimeOffset modificado,
		DateTimeOffset? archivado = null,
		DateTimeOffset? completado = null)
	{
		Guid id = Guid.NewGuid();
		repositorio.Aplicar(datos => datos.Pensamientos.Add(new Pensamiento
		{
			Id = id,
			ProyectoId = proyectoId,
			Tipo = tipo,
			Titulo = titulo,
			Contenido = contenido,
			Url = url,
			CreadoEnUtc = modificado - TimeSpan.FromDays(1),
			ModificadoEnUtc = modificado,
			ArchivadoEnUtc = archivado,
			CompletadoEnUtc = completado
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

	private static Pensamiento BuscarPensamiento(RepositorioFalso repositorio, Guid id)
		=> repositorio.Datos.Pensamientos.Single(pensamiento => pensamiento.Id == id);

	private static NotaDatos BuscarNota(RepositorioFalso repositorio, Guid id)
		=> repositorio.Datos.Notas.Single(nota => nota.Id == id);

	private static Proyecto CopiarProyectoArchivado(Proyecto proyecto)
		=> new()
		{
			Id = proyecto.Id,
			Nombre = proyecto.Nombre,
			Descripcion = proyecto.Descripcion,
			Etapa = proyecto.Etapa,
			CreadoEnUtc = proyecto.CreadoEnUtc,
			UltimaInteraccionUtc = proyecto.UltimaInteraccionUtc,
			ArchivadoEnUtc = Ahora
		};

	private static NotaDatos CopiarNotaConvertida(NotaDatos nota, Guid pensamientoId)
		=> new()
		{
			Id = nota.Id,
			ProyectoId = nota.ProyectoId,
			Texto = nota.Texto,
			CreadaEnUtc = nota.CreadaEnUtc,
			ModificadaEnUtc = nota.ModificadaEnUtc,
			ConvertidaEnId = pensamientoId,
			ArchivadoEnUtc = nota.ArchivadoEnUtc
		};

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
