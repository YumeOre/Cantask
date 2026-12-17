using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

public sealed class RepositorioMemoria : IRepositorio
{
	private static readonly JsonSerializerOptions OpcionesJson = CrearOpcionesJson();
	private DatosCantask _datos = new();
	private bool _cargado;

	public DatosCantask Datos => Copiar(_datos);

	public ResultadoCarga Cargar()
	{
		if (_cargado)
			return new ResultadoCarga(EstadoCarga.Normal, "Datos en memoria disponibles.", string.Empty);

		_datos = CrearDatosNuevos();
		_cargado = true;
		return new ResultadoCarga(EstadoCarga.Nuevo, "Datos en memoria inicializados.", string.Empty);
	}

	public Resultado Aplicar(Action<DatosCantask> cambio)
	{
		if (cambio == null)
			return new Resultado(false, CodigoError.ValidacionFallida, "El cambio no puede estar vacío.");

		try
		{
			DatosCantask origen = _cargado ? _datos : CrearDatosNuevos();
			DatosCantask copia = Copiar(origen);
			cambio(copia);
			_datos = Copiar(copia);
			_cargado = true;
			return new Resultado(true, CodigoError.Ninguno, string.Empty);
		}
		catch (Exception)
		{
			return new Resultado(false, CodigoError.FalloEscritura, "No se pudieron aplicar los cambios en memoria.");
		}
	}

	public Resultado Exportar(string rutaDestino)
		=> new(false, CodigoError.FalloEscritura, "El repositorio en memoria no permite exportar datos.");

	private static DatosCantask CrearDatosNuevos()
	{
		var categorias = new List<CategoriaTiempo>
		{
			new() { Id = Guid.NewGuid(), Nombre = "Trabajando", Orden = 0 },
			new() { Id = Guid.NewGuid(), Nombre = "Transporte", Orden = 1 },
			new() { Id = Guid.NewGuid(), Nombre = "Comiendo", Orden = 2 },
			new() { Id = Guid.NewGuid(), Nombre = "Durmiendo", Orden = 3 },
			new() { Id = Guid.NewGuid(), Nombre = "Descansando", Orden = 4 },
			new() { Id = Guid.NewGuid(), Nombre = "Ocio", Orden = 5 }
		};

		return new DatosCantask { Categorias = categorias };
	}

	private static DatosCantask Copiar(DatosCantask datos)
	{
		byte[] json = JsonSerializer.SerializeToUtf8Bytes(datos, OpcionesJson);
		return JsonSerializer.Deserialize<DatosCantask>(json, OpcionesJson)
			?? throw new InvalidOperationException("No se pudieron copiar los datos en memoria.");
	}

	private static JsonSerializerOptions CrearOpcionesJson()
	{
		var opciones = new JsonSerializerOptions();
		opciones.Converters.Add(new JsonStringEnumConverter());
		return opciones;
	}
}
