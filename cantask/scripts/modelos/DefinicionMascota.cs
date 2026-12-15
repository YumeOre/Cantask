using Godot;

// Una entrada del catálogo de avatares. El color es un marcador temporal:
// luego aquí irá la referencia al sprite o modelo real.
public sealed class DefinicionMascota
{
	public string Id { get; init; }
	public string Nombre { get; init; }
	public Color ColorMarcador { get; init; }
}