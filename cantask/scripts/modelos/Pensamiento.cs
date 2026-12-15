public sealed class Pensamiento
{
	public string Id { get; init; }
	public string ProyectoId { get; init; }

	// null = pensamiento raíz. Solo jerarquía; las relaciones semánticas son DEC-007.
	public string PadreId { get; set; }

	public string Titulo { get; set; }
	public string Contenido { get; set; } = "";
	public TipoPensamiento Tipo { get; set; } = TipoPensamiento.Idea;
}