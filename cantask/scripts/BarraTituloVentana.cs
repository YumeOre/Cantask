using System;
using Godot;

// Barra de título reutilizable de las ventanas flotantes.
// Anuncia con eventos; no sabe qué hace cada botón. La altura se decide aquí (Altura).
public partial class BarraTituloVentana : PanelContainer
{
	[Export] public int Altura { get; set; } = 15;

	public event Action CerrarPresionado;
	public event Action MinimizarPresionado;
	public event Action MaximizarPresionado;
	public event Action<bool> PinAlternado;

	private HBoxContainer _fila;
	private Label _titulo;
	private Button _btnPin, _btnMinimizar, _btnMaximizar, _btnCerrar;

	public Label EtiquetaTitulo => _titulo;
	public string Texto { get => _titulo.Text; set => _titulo.Text = value; }

	// Los botones son más bajos que la barra para dejar aire arriba y abajo.
	private int TamBoton => Altura - 2;

    // Letras proporcionales a la altura (con Altura 28: título 20, botones 16).
	private int FuenteTitulo => Mathf.Max(8, Altura - 8);
	private int FuenteBoton => Mathf.Max(8, Altura - 12);

	public override void _Ready()
	{
		_fila = GetNode<HBoxContainer>("%Fila");
		_titulo = GetNode<Label>("%Titulo");
		_btnPin = GetNode<Button>("%BtnPin");
		_btnMinimizar = GetNode<Button>("%BtnMinimizar");
		_btnMaximizar = GetNode<Button>("%BtnMaximizar");
		_btnCerrar = GetNode<Button>("%BtnCerrar");

		ThemeTypeVariation = "BarraTitulo";
		CustomMinimumSize = new Vector2(0, Altura);
		_fila.AddThemeConstantOverride("separation", 4);

		_titulo.ThemeTypeVariation = "EtiquetaTitulo";
		_titulo.VerticalAlignment = VerticalAlignment.Center;
		_titulo.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;

		_titulo.AddThemeFontSizeOverride("font_size", FuenteTitulo);

		ConfigurarBoton(_btnPin, "P", "Fijar ventana", "BotonVentana");
		ConfigurarBoton(_btnMinimizar, "_", "Minimizar", "BotonVentana");
		ConfigurarBoton(_btnMaximizar, "□", "Maximizar", "BotonVentana");
		ConfigurarBoton(_btnCerrar, "X", "Cerrar", "BotonCerrar");

		_btnPin.ToggleMode = true;
		_btnPin.Toggled += fijada =>
		{
			_btnPin.TooltipText = fijada ? "Soltar ventana" : "Fijar ventana";
			PinAlternado?.Invoke(fijada);
		};
		_btnMinimizar.Pressed += () => MinimizarPresionado?.Invoke();
		_btnMaximizar.Pressed += () => MaximizarPresionado?.Invoke();
		_btnCerrar.Pressed += () => CerrarPresionado?.Invoke();
	}

	// ---------- Para quien quiera añadir controles propios (ej. Nota) ----------

	public void OcultarMaximizar() => _btnMaximizar.Visible = false;

	public void AgregarAlInicio(Control control)
	{
		Dimensionar(control);
		_fila.AddChild(control);
		_fila.MoveChild(control, 0);
	}

	public void AgregarAntesDePin(Control control)
	{
		Dimensionar(control);
		_fila.AddChild(control);
		_fila.MoveChild(control, _btnPin.GetIndex());
	}

	// Sin tamaño forzado: pensado para campos de texto (ej. renombrar).
	public void AgregarTrasTitulo(Control control)
	{
		control.AddThemeFontSizeOverride("font_size", FuenteTitulo - 2);
		_fila.AddChild(control);
		_fila.MoveChild(control, _titulo.GetIndex() + 1);
	}

	private void Dimensionar(Control control)
	{
		control.CustomMinimumSize = new Vector2(TamBoton, TamBoton);
		control.AddThemeFontSizeOverride("font_size", FuenteBoton);
	}

	private void ConfigurarBoton(Button boton, string texto, string tooltip, string variacion)
	{
		boton.Text = texto;
		boton.TooltipText = tooltip;
		boton.ThemeTypeVariation = variacion;
		Dimensionar(boton);
	}
}