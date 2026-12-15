public sealed class Proyecto
{
	public string Id { get; init; }
	public string Nombre { get; set; }
	public string MascotaId { get; set; }
	public CicloVital Ciclo { get; set; } = CicloVital.Germinando;

	// Vitalidad visible, de 0 a 100. Informa, no penaliza: no baja por inactividad.
	// Su fórmula real sigue pendiente (DEC-004).
	public int Vitalidad { get; set; }
}