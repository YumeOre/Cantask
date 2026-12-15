// Nivel de apilamiento de una ventana. Cada nivel vive en su propia capa
// y tiene su propia regla de comportamiento.

public enum NivelVentana
{
	Normal,
	Fijada
}

public static class NivelesVentana
{
	// Grupo del rectángulo que delimita el movimiento de las ventanas.
	public const string GrupoArea = "area_escritorio";
	// Grupo de Godot que identifica la capa de cada nivel (lo registra Escritorio).
	public static string Grupo(this NivelVentana nivel) => nivel switch
	{
		NivelVentana.Fijada => "capa_fijadas",
		_ => "capa_ventanas"
	};

	// ¿Sube al frente de su capa al hacer clic?
	public static bool SubeAlFrenteAlClic(this NivelVentana nivel) => nivel == NivelVentana.Normal;
}