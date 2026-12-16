using System;
using Godot;

// Pantalla de inicio de sesión. Solo recoge datos y avisa cuando entra;
// no sabe qué pantalla viene después (eso lo decide Main).
public partial class Login : Control
{
	public event Action SesionIniciada;

	private ColorRect _fondo;
	private LineEdit _campoUsuario, _campoClave;
	private Label _mensajeError;

	public override void _Ready()
	{
		_fondo = GetNode<ColorRect>("%Fondo");
		_campoUsuario = GetNode<LineEdit>("%CampoUsuario");
		_campoClave = GetNode<LineEdit>("%CampoClave");
		_mensajeError = GetNode<Label>("%MensajeError");

		GetNode<Label>("%Titulo").AddThemeFontSizeOverride("font_size", 48);
		_campoUsuario.ThemeTypeVariation = "CampoTexto";
		_campoClave.ThemeTypeVariation = "CampoTexto";

		_campoUsuario.TextSubmitted += _ => _campoClave.GrabFocus();
		_campoClave.TextSubmitted += _ => Intentar();
		GetNode<Button>("%BtnEntrar").Pressed += Intentar;

		AplicarFondo(GestorTema.Instancia.Modo);
		GestorTema.Instancia.ModoCambiado += AplicarFondo;

		_campoUsuario.GrabFocus();
	}

	public override void _ExitTree()
	{
		if (GestorTema.Instancia != null)
			GestorTema.Instancia.ModoCambiado -= AplicarFondo;
	}

	private void Intentar()
	{
		if (Sesion.Instancia.IniciarSesion(_campoUsuario.Text, _campoClave.Text))
		{
			SesionIniciada?.Invoke();
			return;
		}

		// El color sale de los tokens del modo actual, no de un valor fijo.
		_mensajeError.AddThemeColorOverride("font_color", TokensVisuales.De(GestorTema.Instancia.Modo).Error);
		_mensajeError.Text = "Escribe un nombre de usuario.";
		_campoUsuario.GrabFocus();
	}

	private void AplicarFondo(ModoVisual modo)
		=> _fondo.Color = TokensVisuales.De(modo).Fondo;
}