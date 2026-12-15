using Godot;

public partial class VentanaFlotante : PanelContainer
{
	[Export] public string Titulo { get; set; } = "Ventana";

	// Nivel de apilamiento actual (decide su capa y si sube al frente al hacer clic).
	public NivelVentana Nivel { get; private set; } = NivelVentana.Normal;

	private Label _etiquetaTitulo;
	private Control _barraTitulo;
	private Control _contenido;
	private Button _botonCerrar;
	private Button _botonPin;
	private Button _botonMinimizar;

	private bool _arrastrando;
	private Vector2 _desfase;

	private bool _minimizada;
	private Vector2 _tamanoPrevio;
	private Vector2 _minimoPrevio;

	// Rectángulo (AreaEscritorio) que delimita el movimiento de la ventana.
	private Control _area;

	// Se ejecuta cada vez que la ventana entra al árbol (incluido tras un Reparent).
	public override void _EnterTree()
	{
		_area = GetTree().GetFirstNodeInGroup(NivelesVentana.GrupoArea) as Control;
		if (_area != null)
			_area.Resized += AlCambiarArea;
	}

	public override void _ExitTree()
	{
		if (_area != null)
		{
			_area.Resized -= AlCambiarArea;
			_area = null;
		}
	}

	public override void _Ready()
	{
		const string fila = "Contenedor/BarraTitulo/FilaTitulo/";

		_etiquetaTitulo = GetNode<Label>("%Titulo");
		_barraTitulo = GetNode<Control>("%BarraTitulo");
		_botonCerrar = GetNode<Button>("%BotonCerrar");
		_contenido = GetNode<Control>("Contenedor/Contenido");
		_botonPin = GetNode<Button>(fila + "BotonPin");
		_botonMinimizar = GetNode<Button>(fila + "BotonMinimizar");
		var botonMaximizar = GetNode<Button>(fila + "BotonMaximizar");

		_etiquetaTitulo.Text = Titulo;

		// Variaciones de tema (los estilos los define ConstructorTema)
		ThemeTypeVariation = "VentanaMarco";
		_barraTitulo.ThemeTypeVariation = "BarraTitulo";
		_etiquetaTitulo.ThemeTypeVariation = "EtiquetaTitulo";
		_botonCerrar.ThemeTypeVariation = "BotonCerrar";
		_botonMinimizar.ThemeTypeVariation = "BotonVentana";
		botonMaximizar.ThemeTypeVariation = "BotonVentana";
		_botonPin.ThemeTypeVariation = "BotonVentana";

		// Botón de pin: de tipo interruptor (queda pulsado o no)
		_botonPin.ToggleMode = true;
		_botonPin.Text = "P";
		_botonPin.TooltipText = "Fijar ventana";
		_botonPin.CustomMinimumSize = new Vector2(22, 22);

		_barraTitulo.GuiInput += AlEntradaBarra;
		_botonCerrar.Pressed += AlCerrar;
		_botonMinimizar.Pressed += AlMinimizar;
		_botonPin.Toggled += AlAlternarPin;
		GuiInput += AlEntradaVentana;

		// Diferido: espera a que el diseño de la pantalla ya tenga sus tamaños finales.
		Callable.From(Reajustar).CallDeferred();
	}

	// ---------- Límites del área ----------

	private void AlCambiarArea() => Reajustar();

	private Rect2 RectanguloArea()
		=> (_area ?? GetParentControl())?.GetGlobalRect() ?? GetViewportRect();

	// Devuelve la posición más cercana a 'objetivo' con la ventana ENTERA dentro del área.
	private Vector2 Limitar(Vector2 objetivo)
	{
		Rect2 area = RectanguloArea();

		// Si el área aún no tiene tamaño (primer fotograma), no tocar nada.
		if (area.Size.X <= 0 || area.Size.Y <= 0) return objetivo;

		// Si la ventana es más grande que el área, se alinea con su esquina superior izquierda.
		float xMax = Mathf.Max(area.Position.X, area.End.X - Size.X);
		float yMax = Mathf.Max(area.Position.Y, area.End.Y - Size.Y);

		return new Vector2(
			Mathf.Clamp(objetivo.X, area.Position.X, xMax),
			Mathf.Clamp(objetivo.Y, area.Position.Y, yMax));
	}

	private void Reajustar()
	{
		GlobalPosition = Limitar(GlobalPosition);
	}

	// ---------- Arrastre ----------

	private void AlEntradaBarra(InputEvent evento)
	{
		if (evento is InputEventMouseButton boton && boton.ButtonIndex == MouseButton.Left)
		{
			_arrastrando = boton.Pressed;
			if (_arrastrando)
			{
				_desfase = GlobalPosition - GetGlobalMousePosition();
				TraerAlFrente();
			}
		}
		else if (evento is InputEventMouseMotion && _arrastrando)
		{
			GlobalPosition = Limitar(GetGlobalMousePosition() + _desfase);
		}
	}

	private void AlEntradaVentana(InputEvent evento)
	{
		if (evento is InputEventMouseButton boton && boton.Pressed && boton.ButtonIndex == MouseButton.Left)
			TraerAlFrente();
	}

	// Sube la ventana al frente de su capa, salvo que su nivel lo prohíba.
	protected void TraerAlFrente()
	{
		if (!Nivel.SubeAlFrenteAlClic()) return;
		GetParent().MoveChild(this, -1);
	}

	// ---------- Pin ----------

	private void AlAlternarPin(bool fijada)
	{
		_botonPin.TooltipText = fijada ? "Soltar ventana" : "Fijar ventana";
		Nivel = fijada ? NivelVentana.Fijada : NivelVentana.Normal;

		var destino = GetTree().GetFirstNodeInGroup(Nivel.Grupo()) as Control;
		if (destino == null || destino == GetParent()) return;

		// Reparent la añade al final de la capa destino: queda encima de las demás
		// de ese nivel. Diferido: se ejecuta al final del fotograma, no en medio del clic.
		Callable.From(() => Reparent(destino)).CallDeferred();
	}

	// ---------- Minimizar ----------

	private void AlMinimizar()
	{
		_minimizada = !_minimizada;

		if (_minimizada)
		{
			_tamanoPrevio = Size;
			_minimoPrevio = CustomMinimumSize;
			_contenido.Visible = false;
			CustomMinimumSize = new Vector2(_minimoPrevio.X, 0);
			Callable.From(ResetSize).CallDeferred();
		}
		else
		{
			_contenido.Visible = true;
			CustomMinimumSize = _minimoPrevio;
			Size = _tamanoPrevio;
			// Al crecer de nuevo puede salirse del área: se reajusta.
			Callable.From(Reajustar).CallDeferred();
		}
	}

	private void AlCerrar()
	{
		QueueFree();
	}
}