using Godot;

// Conjunto de valores visuales de un modo. Aquí no hay lógica,
// solo datos que luego el constructor de temas convierte en un Theme.
public sealed class TokensVisuales
{
	// Colores base
	public Color Fondo { get; init; }
	public Color Superficie { get; init; }
	public Color SuperficieAlta { get; init; }
	public Color FondoCampo { get; init; }
	public Color Borde { get; init; }
	public Color BordeSuave { get; init; }

	// Acentos y texto
	public Color Acento { get; init; }
	public Color AcentoSuave { get; init; }
	public Color Texto { get; init; }
	public Color TextoSuave { get; init; }
	public Color TextoSobreAcento { get; init; }

	// Barra de título (si desde == hasta, es sólida)
	public Color TituloDesde { get; init; }
	public Color TituloHasta { get; init; }

	// Estados
	public Color Error { get; init; }
	public Color Exito { get; init; }
	public Color Aviso { get; init; }

	// Medidas
	public int GrosorBorde { get; init; }
	public int RadioEsquina { get; init; }
	public int MargenInterno { get; init; }

	// Tipografía
	public string RutaFuente { get; init; }
	public int TamanoFuente { get; init; }

	public static readonly TokensVisuales NeoCyberRetro = new()
	{
		Fondo = Color.FromHtml("#13191F"),
		Superficie = Color.FromHtml("#2B2F2E"),
		SuperficieAlta = Color.FromHtml("#594C3D"),
		FondoCampo = Color.FromHtml("#13191F"),
		Borde = Color.FromHtml("#906D4B"),
		BordeSuave = Color.FromHtml("#594C3D"),
		Acento = Color.FromHtml("#CA9C68"),
		AcentoSuave = Color.FromHtml("#906D4B"),
		Texto = Color.FromHtml("#CA9C68"),
		TextoSuave = Color.FromHtml("#AD8559"),
		TextoSobreAcento = Color.FromHtml("#13191F"),
		TituloDesde = Color.FromHtml("#CA9C68"),
		TituloHasta = Color.FromHtml("#CA9C68"),
		Error = Color.FromHtml("#B8442F"),
		Exito = Color.FromHtml("#7F9A52"),
		Aviso = Color.FromHtml("#E0B04F"),
		GrosorBorde = 1,
		RadioEsquina = 0,
		MargenInterno = 8,
		RutaFuente = "res://recursos/fuentes/neo/VT323-Regular.ttf",
		TamanoFuente = 26
	};

	public static readonly TokensVisuales WebCore = new()
	{
		Fondo = Color.FromHtml("#7C9A92"),
		Superficie = Color.FromHtml("#ECE6D0"),
		SuperficieAlta = Color.FromHtml("#F6F1DF"),
		FondoCampo = Color.FromHtml("#F6F1DF"),
		Borde = Color.FromHtml("#5F7A6C"),
		BordeSuave = Color.FromHtml("#A9BDB0"),
		Acento = Color.FromHtml("#0A5FD6"),
		AcentoSuave = Color.FromHtml("#3C8EF0"),
		Texto = Color.FromHtml("#1F2A24"),
		TextoSuave = Color.FromHtml("#4E5F55"),
		TextoSobreAcento = Color.FromHtml("#FFFFFF"),
		TituloDesde = Color.FromHtml("#3C8EF0"),
		TituloHasta = Color.FromHtml("#0A5FD6"),
		Error = Color.FromHtml("#C8553D"),
		Exito = Color.FromHtml("#4F8A4B"),
		Aviso = Color.FromHtml("#F2C94C"),
		GrosorBorde = 2,
		RadioEsquina = 4,
		MargenInterno = 8,
		RutaFuente = "res://recursos/fuentes/web/PixelifySans-Regular.ttf",
		TamanoFuente = 22
	};

	public static TokensVisuales De(ModoVisual modo) => modo switch
	{
		ModoVisual.WebCore => WebCore,
		_ => NeoCyberRetro
	};
}