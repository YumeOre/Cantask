using System;

public interface IRepositorio
{
	ResultadoCarga Cargar();
	DatosCantask Datos { get; }
	Resultado Aplicar(Action<DatosCantask> cambio);
	Resultado Exportar(string rutaDestino);
}
