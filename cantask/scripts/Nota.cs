using Godot;

// Una Nota ES una VentanaFlotante (hereda arrastre, pin, minimizar y cierre)
// a la que se añade: botón +, menú de tres puntos, título editable y área de texto.
public partial class Nota : VentanaFlotante
{
	private const string RutaEscena = "res://ui/componentes/Nota.tscn";
	private const int IdDuplicar = 0;
	private const int IdCopiar = 1;

	private Label _etiqueta;
	private LineEdit _campoTitulo;
	private TextEdit _area;

	public override void _Ready()
	{
		base._Ready(); // configura todo lo de VentanaFlotante

		CustomMinimumSize = new Vector2(260, 180);

		const string fila = "Contenedor/BarraTitulo/FilaTitulo/";
		var filaTitulo = GetNode<HBoxContainer>("Contenedor/BarraTitulo/FilaTitulo");
		var botonPin = GetNode<Button>(fila + "BotonPin");
		GetNode<Button>(fila + "BotonMaximizar").Visible = false;

		_etiqueta = GetNode<Label>("%Titulo");
		_etiqueta.Text = "Nota";

		// Botón + (nueva nota), al inicio de la barra
		var botonNueva = new Button
		{
			Text = "+",
			TooltipText = "Nueva nota",
			CustomMinimumSize = new Vector2(22, 22),
			ThemeTypeVariation = "BotonVentana"
		};
		botonNueva.Pressed += CrearOtraNota;
		filaTitulo.AddChild(botonNueva);
		filaTitulo.MoveChild(botonNueva, 0);

		// Menú de tres puntos, justo antes del pin
		var menu = new MenuButton
		{
			Text = "...",
			TooltipText = "Más opciones",
			Flat = false,
			CustomMinimumSize = new Vector2(22, 22),
			ThemeTypeVariation = "BotonMenuVentana"
		};
		var popup = menu.GetPopup();
		popup.AddItem("Duplicar nota", IdDuplicar);
		popup.AddItem("Copiar texto", IdCopiar);
		popup.IdPressed += AlElegirOpcion;
		filaTitulo.AddChild(menu);
		filaTitulo.MoveChild(menu, botonPin.GetIndex());

		// Campo para renombrar (oculto hasta hacer doble clic en la barra)
		_campoTitulo = new LineEdit
		{
			Visible = false,
			ThemeTypeVariation = "CampoTitulo",
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			CustomMinimumSize = new Vector2(60, 0)
		};
		_campoTitulo.TextSubmitted += _ => TerminarRenombrar();
		_campoTitulo.FocusExited += TerminarRenombrar;
		filaTitulo.AddChild(_campoTitulo);
		filaTitulo.MoveChild(_campoTitulo, _etiqueta.GetIndex() + 1);
		GetNode<Control>("%BarraTitulo").GuiInput += AlEntradaBarraNota;

		// Área de texto: sustituye al texto de prueba de la ventana base
		GetNodeOrNull("Contenedor/Contenido/Prueba")?.QueueFree();
		_area = new TextEdit
		{
			ThemeTypeVariation = "AreaNota",
			PlaceholderText = "Escribe aquí...",
			WrapMode = TextEdit.LineWrappingMode.Boundary,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			SizeFlagsVertical = SizeFlags.ExpandFill
		};
		_area.GuiInput += AlEntradaArea;
		GetNode<Control>("Contenedor/Contenido").AddChild(_area);
	}

	public void Establecer(string titulo, string texto)
	{
		_etiqueta.Text = titulo;
		_area.Text = texto;
	}

	public void EnfocarTexto() => _area.GrabFocus();

	// ---------- Crear y duplicar ----------

	private void CrearOtraNota() => AbrirNota("Nota", "");

	private void AbrirNota(string titulo, string texto)
	{
		var capa = GetTree().GetFirstNodeInGroup(NivelVentana.Normal.Grupo()) as Control;
		if (capa == null) return;

		var nueva = GD.Load<PackedScene>(RutaEscena).Instantiate<Nota>();
		capa.AddChild(nueva);
		nueva.Establecer(titulo, texto);

		// Cascada: un poco abajo y a la derecha; si se sale de la pantalla, reinicia.
		Vector2 destino = GlobalPosition + new Vector2(30, 30);
		Rect2 pantalla = GetViewportRect();
		if (destino.X + 200 > pantalla.End.X || destino.Y + 150 > pantalla.End.Y)
			destino = new Vector2(60, 60);
		nueva.GlobalPosition = destino;
		nueva.EnfocarTexto();
	}

	private void AlElegirOpcion(long id)
	{
		switch ((int)id)
		{
			case IdDuplicar:
				AbrirNota(_etiqueta.Text, _area.Text);
				break;
			case IdCopiar:
				DisplayServer.ClipboardSet(_area.Text);
				break;
		}
	}

	// ---------- Renombrar ----------

	private void AlEntradaBarraNota(InputEvent evento)
	{
		if (evento is InputEventMouseButton boton && boton.Pressed
			&& boton.ButtonIndex == MouseButton.Left && boton.DoubleClick)
			EmpezarRenombrar();
	}

	private void EmpezarRenombrar()
	{
		_campoTitulo.Text = _etiqueta.Text;
		_etiqueta.Visible = false;
		_campoTitulo.Visible = true;
		_campoTitulo.GrabFocus();
		_campoTitulo.SelectAll();
	}

	private void TerminarRenombrar()
	{
		if (!_campoTitulo.Visible) return;

		string nombre = _campoTitulo.Text.Trim();
		if (nombre.Length > 0) _etiqueta.Text = nombre;
		_campoTitulo.Visible = false;
		_etiqueta.Visible = true;
	}

	// Clic dentro del área de texto: la ventana pasa al frente.
	private void AlEntradaArea(InputEvent evento)
	{
		if (evento is InputEventMouseButton boton && boton.Pressed && boton.ButtonIndex == MouseButton.Left)
			TraerAlFrente();
	}
}