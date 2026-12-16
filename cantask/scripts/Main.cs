using Godot;

// Escena raíz: decide qué pantalla se muestra y cambia entre ellas.
// Las pantallas avisan con eventos; Main es el único que sabe el orden del flujo.
public partial class Main : Control
{
	// Se asignan en el Inspector.
	[Export] public PackedScene EscenaLogin { get; set; }
	[Export] public PackedScene EscenaEscritorio { get; set; }

	private Control _pantallas;
	private Control _actual;

	public override void _Ready()
	{
		_pantallas = GetNode<Control>("%Pantallas");

		// SOLO DESARROLLO: abrir en la pantalla 0. En una exportación de producción no se ejecuta.
		if (OS.IsDebugBuild())
		{
			GD.Print("Monitores detectados: ", DisplayServer.GetScreenCount());
			GD.Print("Monitor principal: ", DisplayServer.GetPrimaryScreen());
			DisplayServer.WindowSetCurrentScreen(0);
		}

		MostrarLogin();
	}

	private void MostrarLogin()
	{
		var login = Mostrar<Login>(EscenaLogin);
		login.SesionIniciada += MostrarEscritorio;
	}

	private void MostrarEscritorio()
	{
		Mostrar<Escritorio>(EscenaEscritorio);
	}

	// Quita la pantalla actual y pone la nueva.
	private T Mostrar<T>(PackedScene escena) where T : Control
	{
		if (escena == null)
		{
			GD.PushError($"Main: falta asignar la escena de {typeof(T).Name} en el Inspector.");
			return null;
		}

		if (_actual != null)
		{
			// RemoveChild antes de QueueFree: sale del árbol (y de sus grupos) al instante,
			// así la pantalla nueva no se confunde con la vieja al buscar capas.
			_pantallas.RemoveChild(_actual);
			_actual.QueueFree();
		}

		var pantalla = escena.Instantiate<T>();
		_pantallas.AddChild(pantalla);
		_actual = pantalla;
		return pantalla;
	}
}