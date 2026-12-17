using System.Collections.Generic;

public sealed class DatosCantask
{
	public int SchemaVersion { get; init; } = 1;
	public List<Proyecto> Proyectos { get; init; } = new();
	public List<NotaDatos> Notas { get; init; } = new();
	public List<Pensamiento> Pensamientos { get; init; } = new();
	public List<Relacion> Relaciones { get; init; } = new();
	public List<CategoriaTiempo> Categorias { get; init; } = new();
	public List<IntervaloTiempo> Intervalos { get; init; } = new();
	public List<Gasto> Gastos { get; init; } = new();
	public EstadoSesion Estado { get; init; } = new();
}
