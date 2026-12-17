#nullable enable
using System;
using System.Collections.Generic;

public interface IServicioCronometro
{
	SituacionCronometro ObtenerSituacion();
	IReadOnlyList<CategoriaTiempo> ListarCategorias(bool incluirArchivadas);
	Resultado<CategoriaTiempo> CrearCategoria(string nombre);
	Resultado RenombrarCategoria(Guid id, string nombre);
	Resultado ArchivarCategoria(Guid id);
	Resultado Iniciar(Guid categoriaId);
	Resultado CambiarA(Guid categoriaId);
	Resultado Pausar();
	Resultado Reanudar();
	Resultado Finalizar();
	Resultado RegistrarLatido();
	IntervaloLargo? DetectarIntervaloLargo();
	Resultado ResolverIntervaloLargo(OpcionRecuperacion opcion, DateTimeOffset? finElegidoUtc);
}
