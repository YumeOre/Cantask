using Godot;

public partial class Escritorio : Control
{
	// Se asigna en el Inspector (arrastrando Nota.tscn).
	[Export] public PackedScene EscenaNota { get; set; }

	private ColorRect _fondo;
	private Control _panelLateral;
	private BarraSuperior _barra;
	private RelojWidget _reloj;
	private int _contadorNotas;

	// Se registra aquí (antes de que entren los hijos) para que las ventanas
	// ya puedan encontrar las capas y el área al iniciar.
	public override void _EnterTree()
	{
		GetNode<Control>("%CapaVentanas").AddToGroup(NivelVentana.Normal.Grupo());
		GetNode<Control>("%CapaFijadas").AddToGroup(NivelVentana.Fijada.Grupo());
		GetNode<Control>("%AreaEscritorio").AddToGroup(NivelesVentana.GrupoArea);
	}

	public override void _Ready()
	{
	 //SOLO ESTO CUANDO SE ESTE DESARROLLANDO, NO SUBIR A PRODUCCION. ES PARA LOS QUE TIENEN DOS PANTALLAS Y QUIEREN
	 //QUE CORRA EL PROGRAMA EN PRIMERA O SEGUNDA PANTALLA (MI CASO ES PANTALLA 0)
		GD.Print("Monitores detectados: ", DisplayServer.GetScreenCount());
    	GD.Print("Monitor principal: ", DisplayServer.GetPrimaryScreen());
		DisplayServer.WindowSetCurrentScreen(0);
		

     //RESTO DE FUNCIONES PARA FUNCIONAMIENTO
		_fondo = GetNode<ColorRect>("Fondo");
		_panelLateral = GetNode<Control>("%PanelLateral");
		_barra = GetNode<BarraSuperior>("%BarraSuperior");
		_reloj = GetNode<RelojWidget>("%RelojWidget");

		AplicarFondo(GestorTema.Instancia.Modo);
		GestorTema.Instancia.ModoCambiado += AplicarFondo;

		_barra.NuevoPresionado += OnNuevaNota;
		_barra.NodoPresionado += OnNuevoNodo;
		_barra.BuscarPresionado += OnBuscar;
		_barra.TemaPresionado += () => GestorTema.Instancia.Alternar();
		_barra.PanelPresionado += AlternarPanel;

		_reloj.EstadoSeleccionado += estado => GD.Print($"[Reloj] Estado: {estado}");
		
	}

	public override void _ExitTree()
	{
		if (GestorTema.Instancia != null)
			GestorTema.Instancia.ModoCambiado -= AplicarFondo;
	}

	// TEMPORAL (pruebas): F2 colapsa o muestra el panel lateral.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is InputEventKey tecla && tecla.Pressed && !tecla.Echo && tecla.Keycode == Key.F2)
			AlternarPanel();
	}

	private void AlternarPanel()
	{
		_panelLateral.Visible = !_panelLateral.Visible;
	}

	private void OnNuevaNota()
	{
		if (EscenaNota == null)
		{
			GD.PushError("Escritorio: falta asignar EscenaNota en el Inspector.");
			return;
		}

		var nota = EscenaNota.Instantiate<Nota>();
		GetNode<Control>("%CapaVentanas").AddChild(nota);

		// Cascada: cada nota nueva baja y se desplaza; cada 8 vuelve a empezar.
		int desfase = 30 * (_contadorNotas % 8);
		_contadorNotas++;
		nota.Position = new Vector2(40 + desfase, 40 + desfase);
		nota.EnfocarTexto();
	}

	private void OnBuscar() => GD.Print("[Barra] Buscar");
	// Pendiente: se implementará al decidir los tipos de pensamiento (DEC-002).
	private void OnNuevoNodo() => GD.Print("[Barra] Nuevo nodo (pendiente)");
	private void AplicarFondo(ModoVisual modo)
	{
		_fondo.Color = TokensVisuales.De(modo).Fondo;
	}
}