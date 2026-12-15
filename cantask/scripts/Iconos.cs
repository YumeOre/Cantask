using System.Collections.Generic;
using Godot;

// Entrega iconos por nombre. Prioridad: archivo propio en recursos/iconos/
// (nombre.svg o nombre.png); si no existe, dibuja uno temporal en blanco.
// Los iconos son blancos porque el Theme los tiñe con el color del modo.
public static class Iconos
{
	private const string Carpeta = "res://recursos/iconos/";
	private const int Tam = 24;
	private static readonly Dictionary<string, Texture2D> _cache = new();

	public static Texture2D Obtener(string nombre)
	{
		if (_cache.TryGetValue(nombre, out var icono)) return icono;
		icono = Propio(nombre) ?? Temporal(nombre);
		_cache[nombre] = icono;
		return icono;
	}

	private static Texture2D Propio(string nombre)
	{
		foreach (var ext in new[] { ".svg", ".png" })
		{
			string ruta = Carpeta + nombre + ext;
			if (ResourceLoader.Exists(ruta)) return GD.Load<Texture2D>(ruta);
		}
		return null;
	}

	private static Texture2D Temporal(string nombre)
	{
		var img = Image.CreateEmpty(Tam, Tam, false, Image.Format.Rgba8);

		switch (nombre)
		{
			case "nota": // +
				Linea(img, 12, 4, 12, 19, 2);
				Linea(img, 4, 12, 19, 12, 2);
				break;
			case "nodo": // asterisco de tres líneas
				Linea(img, 11, 3, 11, 20, 2);
				Linea(img, 4, 7, 19, 16, 2);
				Linea(img, 4, 16, 19, 7, 2);
				break;
			case "buscar": // lupa
				Circulo(img, 10, 10, 7, 2);
				Linea(img, 15, 15, 21, 21, 3);
				break;
			case "tema": // sol
				Circulo(img, 12, 12, 4, 4);
				for (int i = 0; i < 8; i++)
				{
					float a = i * Mathf.Pi / 4f;
					Linea(img,
						12 + Mathf.RoundToInt(7 * Mathf.Cos(a)), 12 + Mathf.RoundToInt(7 * Mathf.Sin(a)),
						12 + Mathf.RoundToInt(10.5f * Mathf.Cos(a)), 12 + Mathf.RoundToInt(10.5f * Mathf.Sin(a)), 2);
				}
				break;
			case "panel": // marco con columna a la derecha
				Linea(img, 3, 4, 20, 4, 2);
				Linea(img, 3, 19, 20, 19, 2);
				Linea(img, 3, 4, 3, 19, 2);
				Linea(img, 19, 4, 19, 19, 2);
				Linea(img, 14, 4, 14, 19, 2);
				break;
			default: // icono desconocido: cuadrado
				Circulo(img, 12, 12, 6, 6);
				break;
		}

		return ImageTexture.CreateFromImage(img);
	}

	// ---------- Dibujo mínimo ----------

	private static void Punto(Image img, int x, int y, int grosor)
	{
		for (int dx = 0; dx < grosor; dx++)
			for (int dy = 0; dy < grosor; dy++)
			{
				int px = x + dx, py = y + dy;
				if (px >= 0 && py >= 0 && px < img.GetWidth() && py < img.GetHeight())
					img.SetPixel(px, py, Colors.White);
			}
	}

	private static void Linea(Image img, int x0, int y0, int x1, int y1, int grosor)
	{
		int pasos = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
		for (int i = 0; i <= pasos; i++)
		{
			float t = pasos == 0 ? 0 : (float)i / pasos;
			Punto(img, Mathf.RoundToInt(Mathf.Lerp(x0, x1, t)), Mathf.RoundToInt(Mathf.Lerp(y0, y1, t)), grosor);
		}
	}

	// grosor == radio -> círculo relleno
	private static void Circulo(Image img, int cx, int cy, int radio, int grosor)
	{
		for (int x = 0; x < img.GetWidth(); x++)
			for (int y = 0; y < img.GetHeight(); y++)
			{
				float d = new Vector2(x - cx, y - cy).Length();
				if (d <= radio && d >= radio - grosor) img.SetPixel(x, y, Colors.White);
			}
	}
}