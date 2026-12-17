using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

public sealed class PruebaSerializacionDatosCantask
{
	[Fact]
	public void SerializaYDeserializaTodosLosModelosConEnumsComoTexto()
	{
		Guid proyectoId = Guid.NewGuid();
		Guid pensamientoId = Guid.NewGuid();
		Guid categoriaId = Guid.NewGuid();
		DateTimeOffset instanteUtc = new(2026, 6, 1, 12, 30, 0, TimeSpan.Zero);

		var datos = new DatosCantask
		{
			Proyectos = new List<Proyecto>
			{
				new()
				{
					Id = proyectoId,
					Nombre = "Proyecto prueba",
					Descripcion = "Descripción",
					Etapa = CicloVital.Creciendo,
					CreadoEnUtc = instanteUtc,
					UltimaInteraccionUtc = instanteUtc,
					ArchivadoEnUtc = instanteUtc
				}
			},
			Notas = new List<NotaDatos>
			{
				new()
				{
					Id = Guid.NewGuid(),
					ProyectoId = proyectoId,
					Texto = "Nota",
					CreadaEnUtc = instanteUtc,
					ModificadaEnUtc = instanteUtc,
					ConvertidaEnId = pensamientoId,
					ArchivadoEnUtc = instanteUtc
				}
			},
			Pensamientos = new List<Pensamiento>
			{
				new()
				{
					Id = pensamientoId,
					ProyectoId = proyectoId,
					Tipo = TipoPensamiento.Tarea,
					Titulo = "Tarea",
					Contenido = "Contenido",
					Url = "https://example.com",
					CompletadoEnUtc = instanteUtc,
					CreadoEnUtc = instanteUtc,
					ModificadoEnUtc = instanteUtc,
					ArchivadoEnUtc = instanteUtc
				}
			},
			Relaciones = new List<Relacion>
			{
				new()
				{
					Id = Guid.NewGuid(),
					OrigenId = pensamientoId,
					DestinoId = Guid.NewGuid(),
					Tipo = TipoRelacion.Precede,
					CreadaEnUtc = instanteUtc
				}
			},
			Categorias = new List<CategoriaTiempo>
			{
				new() { Id = categoriaId, Nombre = "Trabajando", Orden = 1, ArchivadoEnUtc = instanteUtc }
			},
			Intervalos = new List<IntervaloTiempo>
			{
				new()
				{
					Id = Guid.NewGuid(),
					CategoriaId = categoriaId,
					InicioUtc = instanteUtc,
					FinUtc = instanteUtc.AddHours(1),
					AnuladoEnUtc = instanteUtc
				}
			},
			Gastos = new List<Gasto>
			{
				new()
				{
					Id = Guid.NewGuid(),
					ImporteCentavos = 12345,
					Descripcion = "Comida",
					Fecha = "2026-06-01",
					CreadoEnUtc = instanteUtc,
					AnuladoEnUtc = instanteUtc
				}
			},
			Estado = new EstadoSesion
			{
				UltimoProyectoId = proyectoId,
				CategoriaPausadaId = categoriaId,
				UltimoLatidoUtc = instanteUtc,
				ModoVisual = ModoVisual.WebCore,
				VentanasPorProyecto = new Dictionary<Guid, List<EstadoVentana>>
				{
					[proyectoId] = new List<EstadoVentana>
					{
						new()
						{
							Tipo = TipoVentana.Pensamientos,
							X = 10,
							Y = 20,
							Ancho = 640,
							Alto = 480,
							Abierta = true
						}
					}
				}
			}
		};
		var opciones = new JsonSerializerOptions();
		opciones.Converters.Add(new JsonStringEnumConverter());

		string json = JsonSerializer.Serialize(datos, opciones);
		DatosCantask copia = JsonSerializer.Deserialize<DatosCantask>(json, opciones)!;

		Assert.Contains("\"Etapa\":\"Creciendo\"", json);
		Assert.Contains("\"Tipo\":\"Tarea\"", json);
		Assert.Contains("\"Tipo\":\"Precede\"", json);
		Assert.Contains("\"ModoVisual\":\"WebCore\"", json);
		Assert.Equal(1, copia.SchemaVersion);
		Assert.Equal(datos.Proyectos[0].Id, copia.Proyectos[0].Id);
		Assert.Equal(datos.Proyectos[0].ArchivadoEnUtc, copia.Proyectos[0].ArchivadoEnUtc);
		Assert.Equal(datos.Notas[0].ConvertidaEnId, copia.Notas[0].ConvertidaEnId);
		Assert.Equal(datos.Pensamientos[0].Tipo, copia.Pensamientos[0].Tipo);
		Assert.Equal(datos.Pensamientos[0].Url, copia.Pensamientos[0].Url);
		Assert.Equal(datos.Relaciones[0].Tipo, copia.Relaciones[0].Tipo);
		Assert.Equal(datos.Categorias[0].Id, copia.Categorias[0].Id);
		Assert.Equal(datos.Intervalos[0].FinUtc, copia.Intervalos[0].FinUtc);
		Assert.Equal(datos.Gastos[0].ImporteCentavos, copia.Gastos[0].ImporteCentavos);
		Assert.Equal(datos.Estado.ModoVisual, copia.Estado.ModoVisual);
		Assert.Equal(datos.Estado.VentanasPorProyecto[proyectoId][0].Tipo,
			copia.Estado.VentanasPorProyecto[proyectoId][0].Tipo);
	}
}
