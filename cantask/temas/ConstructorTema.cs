using Godot;

// Convierte los tokens de un modo en un Theme de Godot.
// Los componentes solo usan los NOMBRES de las variaciones
// (VentanaMarco, BarraTitulo...), nunca colores directos.
public static class ConstructorTema
{
	public static Theme Crear(ModoVisual modo)
	{
		var k = TokensVisuales.De(modo);
		var t = new Theme();

		// ---------- Tipografía ----------
		if (ResourceLoader.Exists(k.RutaFuente))
		{
			t.DefaultFont = GD.Load<Font>(k.RutaFuente);
			t.DefaultFontSize = k.TamanoFuente;
		}
		else
		{
			GD.PushWarning($"No se encontró la fuente: {k.RutaFuente}");
		}

		// ---------- Base ----------
		t.SetStylebox("panel", "PanelContainer", Caja(k.Superficie, k.Borde, k.GrosorBorde, k.RadioEsquina));
		t.SetColor("font_color", "Label", k.Texto);
		foreach (var lado in new[] { "margin_left", "margin_top", "margin_right", "margin_bottom" })
			t.SetConstant(lado, "MarginContainer", k.MargenInterno);
		EstiloBoton(t, "Button", k.Superficie, k.Borde, k.Aviso, k.Texto, k);

		// ---------- Ventana flotante ----------
		var marco = Caja(k.Superficie, k.Borde, k.GrosorBorde + 1, 0, 5);
		marco.CornerRadiusTopLeft = k.RadioEsquina * 2;
		marco.CornerRadiusTopRight = k.RadioEsquina * 2;
		t.SetTypeVariation("VentanaMarco", "PanelContainer");
		t.SetStylebox("panel", "VentanaMarco", marco);

		t.SetTypeVariation("BarraTitulo", "PanelContainer");
		t.SetStylebox("panel", "BarraTitulo", Degradado(k.TituloDesde, k.TituloHasta));

		t.SetTypeVariation("EtiquetaTitulo", "Label");
		t.SetColor("font_color", "EtiquetaTitulo", k.TextoSobreAcento);

		Color fondoBotonVentana = k.TituloHasta.Darkened(0.15f);
		t.SetTypeVariation("BotonVentana", "Button");
		t.SetFontSize("font_size", "BotonVentana", 16);
		EstiloBoton(t, "BotonVentana", fondoBotonVentana, k.TextoSobreAcento, k.Aviso, k.TextoSobreAcento, k, 1);

		t.SetFontSize("font_size", "BotonVentana", 16);


		t.SetTypeVariation("BotonCerrar", "Button");
		EstiloBoton(t, "BotonCerrar", k.Error, k.TextoSobreAcento, k.Aviso, k.TextoSobreAcento, k, 1);

		// ---------- Notas y menús ----------
		t.SetTypeVariation("BotonMenuVentana", "MenuButton");
		EstiloBoton(t, "BotonMenuVentana", fondoBotonVentana, k.TextoSobreAcento, k.Aviso, k.TextoSobreAcento, k, 1);

		t.SetTypeVariation("CampoTitulo", "LineEdit");
		EstiloCampo(t, "CampoTitulo", k, 1, 1);

		t.SetTypeVariation("AreaNota", "TextEdit");
		EstiloCampo(t, "AreaNota", k, 0, 8);

		// Menús desplegables (el de tres puntos y los futuros menús contextuales)
		t.SetStylebox("panel", "PopupMenu", Caja(k.Superficie, k.Borde, k.GrosorBorde, 0, 4));
		t.SetStylebox("hover", "PopupMenu", Caja(k.Acento, k.Acento, 0, 0, 2));
		t.SetColor("font_color", "PopupMenu", k.Texto);
		t.SetColor("font_hover_color", "PopupMenu", k.TextoSobreAcento);
		t.SetConstant("v_separation", "PopupMenu", 6);

		// Campos de texto de formularios (login, búsquedas...)
		t.SetTypeVariation("CampoTexto", "LineEdit");
		EstiloCampo(t, "CampoTexto", k, k.GrosorBorde, 6);

		// ---------- Barra superior ----------
		var barra = Caja(k.Superficie, k.Borde, 0, 0, 4);
		barra.SetBorderWidth(Side.Bottom, k.GrosorBorde + 1);
		t.SetTypeVariation("BarraSuperior", "PanelContainer");
		t.SetStylebox("panel", "BarraSuperior", barra);

		t.SetTypeVariation("BotonBarra", "Button");
		EstiloBoton(t, "BotonBarra", k.Superficie, k.BordeSuave, k.Aviso, k.Texto, k);

		// ---------- Widget del reloj ----------
		t.SetTypeVariation("RelojWidget", "PanelContainer");
		t.SetStylebox("panel", "RelojWidget", Caja(k.SuperficieAlta, k.Borde, k.GrosorBorde + 1, k.RadioEsquina * 2, 4));

		t.SetTypeVariation("HoraReloj", "Label");
		t.SetColor("font_color", "HoraReloj", k.Texto);
		t.SetFontSize("font_size", "HoraReloj", 32);

		// Botón de estado: sin caja hasta pasar el ratón
		t.SetTypeVariation("BotonEstado", "Button");
		t.SetStylebox("normal", "BotonEstado", new StyleBoxEmpty());
		t.SetStylebox("pressed", "BotonEstado", new StyleBoxEmpty());
		t.SetStylebox("focus", "BotonEstado", new StyleBoxEmpty());
		t.SetStylebox("hover", "BotonEstado", Caja(k.Superficie, k.BordeSuave, k.GrosorBorde, k.RadioEsquina, 4));
		t.SetColor("font_color", "BotonEstado", k.TextoSuave);
		t.SetColor("font_hover_color", "BotonEstado", k.Acento);
		t.SetColor("font_pressed_color", "BotonEstado", k.Acento);

		return t;
	}

	private static void EstiloCampo(Theme t, string tipo, TokensVisuales k, int grosor, int margen)
	{
		var caja = Caja(k.FondoCampo, k.Borde, grosor, 0, margen);
		t.SetStylebox("normal", tipo, caja);
		t.SetStylebox("focus", tipo, caja);
		t.SetStylebox("read_only", tipo, caja);
		t.SetColor("font_color", tipo, k.Texto);
		t.SetColor("font_selected_color", tipo, k.Texto);
		t.SetColor("font_placeholder_color", tipo, k.TextoSuave);
		t.SetColor("caret_color", tipo, k.Acento);
		t.SetColor("selection_color", tipo, new Color(k.Acento, 0.45f));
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
		s.SetContentMarginAll(2);
		s.SetContentMargin(Side.Left, 6);
		return s;
	}

	private static void EstiloBoton(Theme t, string tipo, Color fondo, Color borde, Color resalte, Color texto, TokensVisuales k, int margen = 4)
	{
		t.SetStylebox("normal", tipo, Caja(fondo, borde, k.GrosorBorde, k.RadioEsquina, margen));
		t.SetStylebox("hover", tipo, Caja(fondo.Lightened(0.1f), resalte, k.GrosorBorde + 1, k.RadioEsquina, 4));
		t.SetStylebox("pressed", tipo, Caja(fondo.Darkened(0.15f), borde, k.GrosorBorde, k.RadioEsquina, 4));
		t.SetStylebox("hover_pressed", tipo, Caja(fondo.Darkened(0.15f), resalte, k.GrosorBorde + 1, k.RadioEsquina, 4));
		t.SetStylebox("focus", tipo, new StyleBoxEmpty());
		t.SetColor("font_color", tipo, texto);
		t.SetColor("font_hover_color", tipo, texto);
		t.SetColor("font_pressed_color", tipo, texto);
		t.SetColor("font_hover_pressed_color", tipo, texto);
		t.SetColor("font_focus_color", tipo, texto);
		t.SetColor("icon_normal_color", tipo, texto);
		t.SetColor("icon_hover_color", tipo, texto);
		t.SetColor("icon_pressed_color", tipo, texto);
		t.SetColor("icon_hover_pressed_color", tipo, texto);
		t.SetColor("icon_focus_color", tipo, texto);
	}
}