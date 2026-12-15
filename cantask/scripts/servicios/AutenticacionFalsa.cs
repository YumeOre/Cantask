using System;

// TEMPORAL: acepta cualquier nombre no vacío. Se sustituirá por la real con el backend.
public sealed class AutenticacionFalsa : IAutenticacion
{
	public Usuario IniciarSesion(string nombre, string clave)
	{
		if (string.IsNullOrWhiteSpace(nombre)) return null;
		return new Usuario { Id = Guid.NewGuid().ToString(), Nombre = nombre.Trim() };
	}
}