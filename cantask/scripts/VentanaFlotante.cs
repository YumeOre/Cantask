using Godot;

public partial class VentanaFlotante : PanelContainer
{
	[Export] public string Titulo { get; set; } = "Ventana";

	// Nivel de apilamiento actual (decide su capa y si sube al frente al hacer clic).
	public NivelVentana Nivel { get; private set; } = NivelVentana.Normal;

	protected BarraTituloVentana Barra;
	private Control _contenido;

	private bool _arrastrando;
	private Vector2 _desfase;

	// Redimensionado: Banda = grosor del borde sensible; Esquina = zona ampliada de las esquinas.
	private const int Banda = 5;
	private const int Esquina = 14;
	private bool _redimensionando;
	private Vector2I _zona; // -1 izquierda/arriba, 1 derecha/abajo, 0 ninguno
	private Vector2 _mouseInicial;
	private Rect2 _rectInicial;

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
		Barra = GetNode<BarraTituloVentana>("%BarraTitulo");
		_contenido = GetNode<Control>("Contenedor/Contenido");

		Barra.Texto = Titulo;
		ThemeTypeVariation = "VentanaMarco";

		Barra.GuiInput += AlEntradaBarra;
		Barra.CerrarPresionado += AlCerrar;
		Barra.MinimizarPresionado += AlMinimizar;
		Barra.PinAlternado += AlAlternarPin;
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
		if (evento is InputEventMouseButton boton && boton.ButtonIndex == MouseButton.Left)
		{
			if (boton.Pressed)
			{
				TraerAlFrente();
				var zona = ZonaBorde(boton.Position);
				if (zona != Vector2I.Zero)
				{
					_redimensionando = true;
					_zona = zona;
					_mouseInicial = GetGlobalMousePosition();
					_rectInicial = GetGlobalRect();
				}
			}
			else
			{
				_redimensionando = false;
			}
		}
		else if (evento is InputEventMouseMotion && _redimensionando)
		{
			Redimensionar();
		}
	}

	// Qué borde o esquina está bajo el ratón (posición local a la ventana).
	private Vector2I ZonaBorde(Vector2 p)
	{
		if (_minimizada) return Vector2I.Zero;

		bool izq = p.X < Banda, der = p.X > Size.X - Banda;
		bool arr = p.Y < Banda, abj = p.Y > Size.Y - Banda;

		// Cerca de una esquina, el borde se amplía para que sea fácil agarrarla.
		if (!(izq || der) && (arr || abj))
		{
			if (p.X < Esquina) izq = true;
			else if (p.X > Size.X - Esquina) der = true;
		}
		if (!(arr || abj) && (izq || der))
		{
			if (p.Y < Esquina) arr = true;
			else if (p.Y > Size.Y - Esquina) abj = true;
		}

		return new Vector2I(izq ? -1 : der ? 1 : 0, arr ? -1 : abj ? 1 : 0);
	}

	// Godot pregunta aquí qué cursor mostrar según la posición del ratón.
	public override int _GetCursorShape(Vector2 atPosition = default)
	{
		 var z = ZonaBorde(atPosition);

			if (z == Vector2I.Zero) return (int)CursorShape.Arrow;
			if (z.Y == 0) return (int)CursorShape.Hsize;
			if (z.X == 0) return (int)CursorShape.Vsize;

			return (int)(z.X == z.Y
				? CursorShape.Fdiagsize
				: CursorShape.Bdiagsize);
	}

	private void Redimensionar()
	{
		Rect2 area = RectanguloArea();
		Vector2 min = GetCombinedMinimumSize();
		Vector2 d = GetGlobalMousePosition() - _mouseInicial;

		float izq = _rectInicial.Position.X, arr = _rectInicial.Position.Y;
		float der = _rectInicial.End.X, abj = _rectInicial.End.Y;

		// Cada lado se mueve entre el límite del área y el tamaño mínimo de la ventana.
		if (_zona.X < 0) izq = Mathf.Clamp(izq + d.X, area.Position.X, der - min.X);
		if (_zona.X > 0) der = Mathf.Clamp(der + d.X, izq + min.X, area.End.X);
		if (_zona.Y < 0) arr = Mathf.Clamp(arr + d.Y, area.Position.Y, abj - min.Y);
		if (_zona.Y > 0) abj = Mathf.Clamp(abj + d.Y, arr + min.Y, area.End.Y);

		GlobalPosition = new Vector2(izq, arr);
		Size = new Vector2(der - izq, abj - arr);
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