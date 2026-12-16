using System;
using System.Globalization;
using Godot;

// Widget de hora y selector de estado. Solo presenta y avisa:
// no guarda nada ni conoce CanTime. Quien lo use decide qué hacer con el estado elegido.
public partial class RelojWidget : PanelContainer
{
	public event Action<string> EstadoSeleccionado;

	// TEMPORAL: estados del boceto. Las categorías definitivas dependen de DEC-031.
	private static readonly string[] EstadosPrueba = { "Descanso", "Trabajo", "Ocio", "Dormir" };

	private Label _hora;
	private Button _btnEstado;
	private Control _opciones;
	private string _ultimaHora = "";

	public override void _Ready()
	{
		_hora = GetNode<Label>("%Hora");
		_btnEstado = GetNode<Button>("%BtnEstado");
		_opciones = GetNode<Control>("%Opciones");

		ThemeTypeVariation = "RelojWidget";
		_hora.ThemeTypeVariation = "HoraReloj";
		_btnEstado.ThemeTypeVariation = "BotonEstado";


		foreach (var estado in EstadosPrueba)
		{
			var boton = new Button { Text = estado };
			boton.Pressed += () => Elegir(estado);
			_opciones.AddChild(boton);
		}

		_btnEstado.Text = EstadosPrueba[0];
		_btnEstado.Pressed += () => _opciones.Visible = !_opciones.Visible;

		ActualizarHora();

		Callable.From(() => GD.Print($"[Reloj] Tamaño: {Size}")).CallDeferred(); // TEMPORAL
	}

	// Se ejecuta cada fotograma; solo toca el Label cuando el texto cambia.
	public override void _Process(double delta) => ActualizarHora();

	private void Elegir(string estado)
	{
		_btnEstado.Text = estado;
		_opciones.Visible = false;
		EstadoSeleccionado?.Invoke(estado);
	}

	private void ActualizarHora()
	{
		string actual = DateTime.Now.ToString("h:mm tt", CultureInfo.InvariantCulture);
		if (actual == _ultimaHora) return;
		_ultimaHora = actual;
		_hora.Text = actual;
	}
}