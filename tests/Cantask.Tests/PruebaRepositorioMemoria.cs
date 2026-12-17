using System;
using Xunit;

public sealed class PruebaRepositorioMemoria
{
	[Fact]
	public void CargaCategoriasSoloLaPrimeraVez()
	{
		var repositorio = new RepositorioMemoria();

		ResultadoCarga primeraCarga = repositorio.Cargar();

		Assert.Equal(EstadoCarga.Nuevo, primeraCarga.Estado);
		Assert.Collection(
			repositorio.Datos.Categorias,
			categoria => Assert.Equal("Trabajando", categoria.Nombre),
			categoria => Assert.Equal("Transporte", categoria.Nombre),
			categoria => Assert.Equal("Comiendo", categoria.Nombre),
			categoria => Assert.Equal("Durmiendo", categoria.Nombre),
			categoria => Assert.Equal("Descansando", categoria.Nombre),
			categoria => Assert.Equal("Ocio", categoria.Nombre));

		Resultado resultado = repositorio.Aplicar(datos => datos.Proyectos.Add(new Proyecto
		{
			Id = Guid.NewGuid(),
			Nombre = "Proyecto"
		}));

		Assert.True(resultado.Exito);
		Assert.Equal(EstadoCarga.Normal, repositorio.Cargar().Estado);
		Assert.Equal(6, repositorio.Datos.Categorias.Count);
	}

	[Fact]
	public void AplicarUsaCopiaProfundaYConservaLaMemoriaTrasExcepcion()
	{
		var repositorio = new RepositorioMemoria();
		repositorio.Cargar();
		DatosCantask copiaRetenida = null;

		Resultado resultado = repositorio.Aplicar(datos =>
		{
			datos.Proyectos.Add(new Proyecto { Id = Guid.NewGuid(), Nombre = "Proyecto válido" });
			copiaRetenida = datos;
		});

		Assert.True(resultado.Exito);
		copiaRetenida.Proyectos.Clear();
		Assert.Single(repositorio.Datos.Proyectos);

		Resultado resultadoFallido = repositorio.Aplicar(datos =>
		{
			datos.Proyectos.Clear();
			throw new InvalidOperationException("Fallo de prueba");
		});

		Assert.False(resultadoFallido.Exito);
		Assert.Equal(CodigoError.FalloEscritura, resultadoFallido.Codigo);
		Assert.Single(repositorio.Datos.Proyectos);
	}

	[Fact]
	public void DatosDevuelveUnaCopiaQueNoSePuedeUsarParaMutarElRepositorio()
	{
		var repositorio = new RepositorioMemoria();
		repositorio.Cargar();

		DatosCantask datos = repositorio.Datos;
		datos.Categorias.Clear();

		Assert.Equal(6, repositorio.Datos.Categorias.Count);
	}

	[Fact]
	public void ExportarEnMemoriaDevuelveFalloEscritura()
	{
		var repositorio = new RepositorioMemoria();

		Resultado resultado = repositorio.Exportar("no-se-usa.json");

		Assert.False(resultado.Exito);
		Assert.Equal(CodigoError.FalloEscritura, resultado.Codigo);
	}
}
