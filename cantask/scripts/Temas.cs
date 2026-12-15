using Godot;

public static class Temas
{
	public static Color ColorEscritorio(bool neo)
		=> Color.FromHtml(neo ? "#0E0B24" : "#3A6EA5");

	public static Theme Crear(bool neo)
	{
		// ---------- Paleta ----------
		Color cuerpo       = Color.FromHtml(neo ? "#1B1838" : "#ECE9D8");
		Color marco        = Color.FromHtml(neo ? "#00F0FF" : "#0831D9");
		Color tituloOscuro = Color.FromHtml(neo ? "#3B1A7A" : "#0058E6");
		Color tituloClaro  = Color.FromHtml(neo ? "#00C8E6" : "#3A93FF");
		Color acento       = Color.FromHtml(neo ? "#FF2E97" : "#E0442B");
		Color textoCuerpo  = Color.FromHtml(neo ? "#E6F7FF" : "#000000");
		Color textoTitulo  = Color.FromHtml(neo ? "#E6F7FF" : "#FFFFFF");
		Color botonFondo   = Color.FromHtml(neo ? "#241F4D" : "#F6F4EA");
		Color botonBorde   = Color.FromHtml(neo ? "#00F0FF" : "#003C74");
		Color botonHover   = Color.FromHtml(neo ? "#FF2E97" : "#FFC83C");
		Color ventanaFondo = Color.FromHtml(neo ? "#241F4D" : "#2F6BE0");
		Color ventanaBorde = Color.FromHtml(neo ? "#00F0FF" : "#FFFFFF");

		var t = new Theme();

		// ---------- Base ----------
		t.SetStylebox("panel", "PanelContainer", Caja(cuerpo, marco, 1, 0));
		t.SetColor("font_color", "Label", textoCuerpo);
		t.SetConstant("margin_left", "MarginContainer", 8);
		t.SetConstant("margin_top", "MarginContainer", 8);
		t.SetConstant("margin_right", "MarginContainer", 8);
		t.SetConstant("margin_bottom", "MarginContainer", 8);
		EstiloBoton(t, "Button", botonFondo, botonBorde, botonHover, textoCuerpo);

		// ---------- Ventana flotante ----------
		var marcoVentana = Caja(cuerpo, marco, neo ? 2 : 3, 0);
		if (!neo)
		{
			marcoVentana.CornerRadiusTopLeft = 8;
			marcoVentana.CornerRadiusTopRight = 8;
		}
		t.SetTypeVariation("VentanaMarco", "PanelContainer");
		t.SetStylebox("panel", "VentanaMarco", marcoVentana);

		t.SetTypeVariation("BarraTitulo", "PanelContainer");
		t.SetStylebox("panel", "BarraTitulo", Degradado(tituloClaro, tituloOscuro));

		t.SetTypeVariation("EtiquetaTitulo", "Label");
		t.SetColor("font_color", "EtiquetaTitulo", textoTitulo);

		t.SetTypeVariation("BotonVentana", "Button");
		EstiloBoton(t, "BotonVentana", ventanaFondo, ventanaBorde, botonHover, textoTitulo);

		t.SetTypeVariation("BotonCerrar", "Button");
		EstiloBoton(t, "BotonCerrar", acento, ventanaBorde, botonHover, textoTitulo);

		return t;
	}

	private static StyleBoxFlat Caja(Color fondo, Color borde, int grosor, int radio, int margen = -1)
	{
		var s = new StyleBoxFlat { BgColor = fondo, BorderColor = borde };
		s.SetBorderWidthAll(grosor);
		s.SetCornerRadiusAll(radio);
		if (margen >= 0) s.SetContentMarginAll(margen);
		return s;
	}

	private static StyleBoxTexture Degradado(Color arriba, Color abajo)
	{
		var g = new Gradient();
		g.SetColor(0, arriba);
		g.SetColor(1, abajo);
		var tex = new GradientTexture2D
		{
			Gradient = g,
			Width = 4,
			Height = 32,
			FillFrom = new Vector2(0, 0),
			FillTo = new Vector2(0, 1)
		};
		var s = new StyleBoxTexture { Texture = tex };
		s.SetContentMarginAll(4);
		return s;
	}

	private static void EstiloBoton(Theme t, string tipo, Color fondo, Color borde, Color hover, Color texto)
	{
		t.SetStylebox("normal", tipo, Caja(fondo, borde, 1, 3, 4));
		t.SetStylebox("hover", tipo, Caja(fondo.Lightened(0.1f), hover, 2, 3, 4));
		t.SetStylebox("pressed", tipo, Caja(fondo.Darkened(0.15f), borde, 1, 3, 4));
		t.SetStylebox("focus", tipo, new StyleBoxEmpty());
		t.SetColor("font_color", tipo, texto);
		t.SetColor("font_hover_color", tipo, texto);
		t.SetColor("font_pressed_color", tipo, texto);
		t.SetColor("font_focus_color", tipo, texto);
	}
}