using System;
using Godot;

// Panel lateral con pestañas. Por ahora cada pestaña muestra un texto de relleno.
// Solo presenta y avisa: no conoce el contenido real de cada herramienta.
public partial class PanelLateral : PanelContainer
{
	public event Action<string> PestanaCambida;

	// TEMPORAL: pestañas del boceto. (texto del botón, nombre completo)
	private static readonly (string Corto, string Nombre)[] Definiciones =
	{
		("Cmd",  "Terminal"),
		("Apps", "Aplicaciones"),
		("Est",  "Estadísticas"),
		("Gal",  "Galería"),
		("Bib",  "Biblioteca"),
	};

	private Control _pestanas;
	private Control _contenido;
	private Control[] _paginas;

	public override void _Ready()
	{
		_pestanas = GetNode<Control>("%Pestanas");
		_contenido = GetNode<Control>("%Contenido");

		var zonaMascota = GetNode<PanelContainer>("%ZonaMascota");
		zonaMascota.AddChild(new Label { Text = "Mascota (pendiente)" });

		_paginas = new Control[Definiciones.Length];
		var grupo = new ButtonGroup(); // solo una pestaña pulsada a la vez

		for (int i = 0; i < Definiciones.Length; i++)
		{
			int indice = i; // copia local: la lambda no debe usar la variable del bucle
			var (corto, nombre) = Definiciones[i];

			var boton = new Button
			{
				Text = corto,
				TooltipText = nombre,
				ToggleMode = true,
				ButtonGroup = grupo,
				ThemeTypeVariation = "BotonBarra",
				SizeFlagsHorizontal = SizeFlags.ExpandFill,
				CustomMinimumSize = new Vector2(0, 36)
			};
			boton.Toggled += activo => { if (activo) Mostrar(indice); };
			_pestanas.AddChild(boton);

			var pagina = new Label
			{
				Text = $"{nombre}\n\n(pendiente)",
				AutowrapMode = TextServer.AutowrapMode.WordSmart,
				Visible = false
			};
			_contenido.AddChild(pagina);
			_paginas[i] = pagina;
		}

		// Primera pestaña activa, sin disparar el evento Toggled.
		((Button)_pestanas.GetChild(0)).SetPressedNoSignal(true);
		Mostrar(0);
	}

	private void Mostrar(int indice)
	{
		for (int i = 0; i < _paginas.Length; i++)
			_paginas[i].Visible = i == indice;

		PestanaCambida?.Invoke(Definiciones[indice].Nombre);
	}
}