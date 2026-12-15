// Contrato de inicio de sesión. La UI solo conoce esto, no cómo se valida.
public interface IAutenticacion
{
	// Devuelve el usuario si las credenciales son válidas; null si no.
	Usuario IniciarSesion(string nombre, string clave);
}