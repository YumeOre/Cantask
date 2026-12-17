using System;

public sealed record SituacionCronometro(
	FaseCronometro Fase,
	Guid? CategoriaId,
	DateTimeOffset? InicioUtc,
	TimeSpan Duracion,
	bool RelojAtrasado);
