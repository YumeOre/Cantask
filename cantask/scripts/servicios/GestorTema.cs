using System;
using Godot;

// Autoload: vive durante toda la aplicación y es el único que decide
// qué modo visual está activo y aplica su Theme a toda la interfaz.
public partial class GestorTema : Node
{
	public static GestorTema Instancia { get; private set; }

	public ModoVisual Modo { get; private set; } = ModoVisual.NeoCyberRetro;

	// Quien necesite reaccionar al cambio de modo se suscribe aquí.
	public event Action<ModoVisual> ModoCambiado;

	public override void _Ready()
	{
		Instancia = this;
		Aplicar();
	}

	// Atajo de desarrollo: F1 alterna entre los dos modos.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is InputEventKey tecla && tecla.Pressed && !tecla.Echo && tecla.Keycode == Key.F1)
			Alternar();
	}

	public void Alternar()
	{
		CambiarModo(Modo == ModoVisual.NeoCyberRetro ? ModoVisual.WebCore : ModoVisual.NeoCyberRetro);
	}

	public void CambiarModo(ModoVisual nuevo)
	{
		if (nuevo == Modo) return;
		Modo = nuevo;
		Aplicar();
	}

	private void Aplicar()
	{
		// El Theme se asigna a la ventana raíz: todos los Control lo heredan.
		GetTree().Root.Theme = ConstructorTema.Crear(Modo);
		ModoCambiado?.Invoke(Modo);
	}
}