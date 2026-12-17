using Godot;

// Autoload: guarda quién inició sesión, qué proyecto está abierto
// y qué implementaciones de servicios se usan.
public partial class Sesion : Node
{
	public static Sesion Instancia { get; private set; }

	// Aquí (y solo aquí) se decide qué implementación se usa.
	// Con el backend, estas dos líneas cambian y la UI no se entera.
	public IAutenticacion Autenticacion { get; } = new AutenticacionFalsa();
	public IRepositorio Repositorio { get; } = new RepositorioMemoria();

	public Usuario Usuario { get; private set; }
	public Proyecto ProyectoActual { get; set; }

	public bool HaIniciado => Usuario != null;

	public override void _Ready()
	{
		Instancia = this;
	}

	public bool IniciarSesion(string nombre, string clave)
	{
		Usuario = Autenticacion.IniciarSesion(nombre, clave);
		return HaIniciado;
	}

	public void CerrarSesion()
	{
		Usuario = null;
		ProyectoActual = null;
	}
}
