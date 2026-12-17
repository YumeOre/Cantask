#nullable enable
using System;
using System.Collections.Generic;

public interface IServicioGastos
{
	IReadOnlyList<Gasto> Listar(PeriodoTiempo periodo, bool incluirAnulados);
	Resultado<Gasto> Crear(string importeTexto, string descripcion, string? fecha);
	Resultado Editar(Guid id, string importeTexto, string descripcion, string fecha);
	Resultado Anular(Guid id);
	long TotalCentavos(PeriodoTiempo periodo);
}
