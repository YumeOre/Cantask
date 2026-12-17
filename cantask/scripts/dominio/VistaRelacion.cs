using System;

public sealed record VistaRelacion(
	Relacion Relacion,
	DireccionRelacion Direccion,
	Guid OtroId,
	string OtroTitulo,
	bool OtroArchivado);
