using System;
using Godot;

// Componente de la barra superior. No decide qué hace cada botón:
// solo avisa (mediante eventos) de que se pulsó. Quien la use decide la reacción.
public partial class BarraSuperior : PanelContainer
{
	public event Action NuevoPresionado;   // + : nueva nota
	public event Action NodoPresionado;    // * : nuevo pensamiento (pendiente DEC-002)
	public event Action BuscarPresionado;
	public event Action TemaPresionado;
	public event Action PanelPresionado;

	public override void _Ready()
	{
		ThemeTypeVariation = "BarraSuperior";

		Configurar("%BtnNuevo", "nota", () => NuevoPresionado?.Invoke());
		Configurar("%BtnNodo", "nodo", () => NodoPresionado?.Invoke());
		Configurar("%BtnBuscar", "buscar", () => BuscarPresionado?.Invoke());
		Configurar("%BtnTema", "tema", () => TemaPresionado?.Invoke());
		Configurar("%BtnPanel", "panel", () => PanelPresionado?.Invoke());
	}

	// Aplica icono, estilo y evento a un botón. El texto se quita: queda el tooltip.
	private void Configurar(string ruta, string icono, Action alPulsar)
	{
		var boton = GetNode<Button>(ruta);
		boton.Text = "";
		boton.Icon = Iconos.Obtener(icono);
		boton.ThemeTypeVariation = "BotonBarra";
		boton.CustomMinimumSize = new Vector2(40, 40);
		boton.Pressed += alPulsar;
	}
}