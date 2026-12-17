using System;
using System.Collections.Generic;

public interface IServicioHistorial
{
	IReadOnlyList<IntervaloTiempo> Listar(PeriodoTiempo periodo, bool incluirAnulados);
	Resultado EditarIntervalo(Guid id, Guid categoriaId, DateTimeOffset inicioUtc, DateTimeOffset? finUtc);
	Resultado AnularIntervalo(Guid id);
	IReadOnlyList<TotalCategoria> Totales(PeriodoTiempo periodo);
}
