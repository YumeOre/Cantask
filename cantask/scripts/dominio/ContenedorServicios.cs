public sealed class ContenedorServicios
{
	public IServicioProyectos Proyectos { get; }
	public IServicioNotas Notas { get; }
	public IServicioPensamientos Pensamientos { get; }
	public IServicioCronometro Cronometro { get; }
	public IServicioHistorial Historial { get; }
	public IServicioGastos Gastos { get; }
	public IServicioEstado Estado { get; }

	public ContenedorServicios(
		IServicioProyectos proyectos,
		IServicioNotas notas,
		IServicioPensamientos pensamientos,
		IServicioCronometro cronometro,
		IServicioHistorial historial,
		IServicioGastos gastos,
		IServicioEstado estado)
	{
		Proyectos = proyectos;
		Notas = notas;
		Pensamientos = pensamientos;
		Cronometro = cronometro;
		Historial = historial;
		Gastos = gastos;
		Estado = estado;
	}
}
