# Inventario del estado actual

Revisión T00 de `cantask/`, contrastada con `cantask_documentos/CANTASK_SPEC_V1.md`. Este documento describe el estado observado; no se modificó código. Los artefactos generados dentro de `cantask/.godot/` no se consideran código fuente.

## Versiones y estructura

- Godot .NET SDK: `Godot.NET.Sdk/4.8.0`, declarado en `cantask/Cantask.csproj`.
- Framework destino: `net10.0`, en el mismo archivo.
- `cantask/project.godot` declara Godot `4.8`, C#, Forward Plus. La escena principal es `res://escenas/Main.tscn` (`uid://da7xwr7f8j8kn`).
- Autoloads: `GestorTema` y `Sesion`.
- La carpeta `cantask/` contiene `escenas/`, `scripts/`, `scripts/modelos/`, `scripts/servicios/`, `temas/`, `ui/componentes/` y fuentes. No hay `scripts/dominio/`, menú de proyectos, ventanas funcionales de pensamientos/cronómetro/historial/gastos, sprites importados ni repositorio JSON.
- `Cantask.csproj.old` existe; la especificación prohíbe editarlo.

## Navegación actual

`Main.tscn` instancia `Main.cs`. `Main` muestra `Login.tscn`; un inicio simulado satisfactorio emite `SesionIniciada` y `Main` reemplaza Login directamente por `Escritorio.tscn`. No existe el paso intermedio Menú de proyectos ni regreso al menú. En compilación Debug, `Main.cs` intenta mover la ventana a la pantalla de índice 1.

En el escritorio hay barra superior con acciones para nota, nodo (pendiente), búsqueda (solo salida de depuración), tema y panel. Hay un widget que expone selección de estado, pero `Escritorio.cs` solo imprime el estado. El panel lateral crea cinco pestañas de relleno (Terminal, Aplicaciones, Estadísticas, Galería y Biblioteca) y un marcador “Mascota (pendiente)”. Las escenas de ventana flotante y nota permiten una base visual e interacción temporal, no persistencia.

## Contrato de `IRepositorio`

`cantask/scripts/servicios/IRepositorio.cs` declara:

```csharp
IReadOnlyList<Proyecto> ObtenerProyectos();
IReadOnlyList<Pensamiento> ObtenerPensamientos(string proyectoId);
IReadOnlyList<DefinicionMascota> ObtenerMascotas();
DefinicionMascota ObtenerMascota(string id);
```

No expone operaciones de escritura, notas, relaciones, categorías de tiempo, intervalos, gastos ni estado persistente. `RepositorioMemoria` implementa esas cuatro consultas y construye datos de muestra; no guarda al cerrar.

## Modelos existentes

| Archivo | Campos/valores actuales | Diferencia relevante |
|---|---|---|
| `scripts/modelos/Proyecto.cs` | `string Id` (init), `string Nombre`, `string MascotaId`, `CicloVital Ciclo` (inicial `Germinando`), `int Vitalidad` | La especificación requiere `Guid`, descripción, etapa, fechas UTC e `ArchivadoEnUtc`; no contempla mascota ni vitalidad guardada. |
| `scripts/modelos/Pensamiento.cs` | `string Id`, `string ProyectoId`, `string PadreId`, `string Titulo`, `string Contenido` (inicial `""`), `TipoPensamiento Tipo` (inicial `Idea`) | Requiere `Guid`, tipo con nombres en español, fechas, URL, completado y archivado; no define jerarquía padre-hijo. |
| `scripts/modelos/CicloVital.cs` | `Germinando`, `Creciendo`, `Floreciendo`, `Hibernando`, `Archivado` | `Archivado` debe dejar de ser etapa; archivado es una fecha opcional. |
| `scripts/modelos/TipoPensamiento.cs` | `Task`, `Idea`, `Question`, `Resource`, `Concept` | Los valores requeridos son `Tarea`, `Idea`, `Pregunta`, `Recurso`, `Concepto`. |
| `scripts/modelos/DefinicionMascota.cs` | `string Id`, `string Nombre`, `Godot.Color ColorMarcador` | No es un tipo de datos persistentes en la tabla 4.1; avatar se integra como componente/recursos según la tarea T08. Usa Godot dentro de `modelos/`. |
| `scripts/modelos/Usuario.cs` | `string Id`, `string Nombre` | No aparece como modelo persistente requerido; se usa en la sesión de autenticación simulada. |

Los miembros de los modelos actuales son propiedades autoimplementadas; solo `Id`/nombres de usuario tienen `init`, y varios campos son mutables. No hay modelos de nota de datos, relación, tiempo, gasto o datos globales.

## Componentes solicitados por T00

- `scripts/Nota.cs`: ventana flotante temporal. Permite crear otra nota, duplicarla, copiar su texto, editar el título con doble clic y escribir texto. Los datos viven solo en controles; no llama a dominio ni repositorio y desaparecen al cerrar.
- `scripts/Main.cs`: coordina el reemplazo de pantallas Login y Escritorio mediante eventos y escenas asignadas. No conoce repositorio ni menú de proyectos. En Debug consulta monitores e intenta seleccionar el monitor 1.
- `scripts/modelos/DefinicionMascota.cs`: definición temporal de catálogo con ID, nombre y color marcador Godot; aún no carga sprites.
- `scripts/PanelLateral.cs`: genera pestañas de relleno y un marcador de mascota pendiente; no implementa herramientas reales.

## Uso de `using Godot` en modelos

`DefinicionMascota.cs` sí importa `Godot` por `ColorMarcador`, contradiciendo la regla de que `scripts/modelos/` no dependa de Godot. `RepositorioMemoria.cs` también importa Godot para construir colores de mascotas, aunque está en `scripts/servicios/`, no en modelos. Los otros modelos examinados no importan Godot.

## Diferencias frente a la especificación y propuestas

Cada fila indica ubicación y propuesta para abordar el desfase. Son propuestas para tareas posteriores; T00 no las implementa. Se debe conservar compatibilidad de forma aditiva cuando corresponda, como indica la sección 4.1.

| Archivo(s) | Diferencia observada | Propuesta |
|---|---|---|
| `project.godot`, `Cantask.csproj` | Ya coinciden con Godot 4.8 y `net10.0`. | Conservar versiones; no actualizarlas. |
| `escenas/Main.tscn`, `scripts/Main.cs`, `escenas/Login.tscn`, `scripts/Login.cs` | Flujo Login → Escritorio, sin Menú de proyectos; no hay acción para volver. | En T05 añadir menú intermedio y retorno, manteniendo login simulado. |
| `scripts/modelos/Proyecto.cs`, `CicloVital.cs` | Identidad string, faltan campos v1; archivado es una etapa y existe vitalidad/mascota. | En T03 añadir/ajustar el modelo según 4.1; trasladar archivado a `ArchivadoEnUtc`, y conservar de forma aditiva campos existentes hasta resolver compatibilidad. No transportar `Vitalidad` como regla nueva. |
| `scripts/modelos/Pensamiento.cs`, `TipoPensamiento.cs` | Tipos ingleses, jerarquía `PadreId`, faltan fechas, URL y estado de tarea. | En T03 adoptar campos y valores de 4.1; decidir compatibilidad serializada para nombres anteriores sin restaurar jerarquía fuera de alcance. |
| `scripts/modelos/DefinicionMascota.cs` | Usa `Godot.Color` en `modelos/`; es catálogo visual no incluido en datos persistentes. | En T03 desacoplar modelos de Godot sin perder el catálogo usado actualmente; integrar sprites/componente en T08. |
| `scripts/servicios/IRepositorio.cs`, `RepositorioMemoria.cs` | Solo lectura de datos de muestra; no cubre modelos v1 y depende del modelo de mascota/Godot. | En T04 adaptar el contrato y añadir repositorio JSON con las operaciones requeridas, conservando memoria para pruebas. |
| `scripts/servicios/Sesion.cs` | Mantiene usuario y proyecto actual junto a implementaciones; imprime datos falsos al arrancar. No existe `EstadoSesion`. | Mantener separada la sesión de usuario; persistir contexto de trabajo en `EstadoSesion` según 4.1 y conectar repositorio en T05. |
| `scripts/Nota.cs`, `ui/componentes/Nota.tscn` | Nota puramente visual y temporal, sin auto-guardado, proyecto, archivo o conversión. | En T09 conectar a `NotaDatos`/`ServicioNotas`, con guardado según los momentos de 4.7/plan. |
| `scripts/Escritorio.cs`, `escenas/Escritorio.tscn`, `scripts/VentanaFlotante.cs`, `scripts/NivelVentana.cs` | Ya hay capas, arrastre/redimensionado, pin, minimizado y cierre; no se persisten geometrías, no hay ventanas únicas por tipo ni límites de título según contrato. | En T07 adaptar el estado por proyecto y geometría de 4.7, preservando los controles existentes. |
| `scripts/PanelLateral.cs`, `ui/componentes/BarraSuperior.tscn`, `scripts/BarraSuperior.cs` | Contenido de relleno y acciones incompletas; no hay acceso a las cinco ventanas requeridas, avatar, menú ni cronómetro real. | Sustituir progresivamente por las funciones especificadas en T07–T14; evitar implementar herramientas fuera de alcance. |
| `scripts/RelojWidget.cs`, `ui/componentes/RelojWidget.tscn` | Widget/selector visual sin registro persistente de intervalos, máquina de estados o categorías conforme a 4.3. | En T12 conectarlo a `ServicioCronometro`; los cambios de ventana no deben controlar el cronómetro. |
| `temas/*.cs`, `recursos/fuentes/*` | Ya existen tokens visuales, dos temas y constructor de tema. | Reutilizarlos en componentes nuevos; mantener colores y fuentes fuera de escenas nuevas. Persistir modo en T07. |
| `recursos/sprites/avatar/`, `AvatarSprite` | No existen dentro del proyecto. | Copiar originales y crear componente solicitado solo en T08, tras verificar que los PNG sean sprites de un solo cuadro. |
| `scripts/dominio/`, `scripts/servicios/RepositorioJson.cs`, ventanas de notas/pensamientos/cronómetro/historial/gastos y `tests/` | No existen. | Añadir únicamente en sus tareas T02–T16 según el plan y los contratos de la especificación. |
| `scripts/Main.cs` | En Debug se fija pantalla de índice 1, lo que puede no existir en sistemas con un solo monitor. | En T01 observar el comportamiento al abrir; corregir solo si la línea base demuestra un error de ejecución/compilación, como permite T01. |

## Alcance de la revisión

Se revisaron los archivos fuente C#, escenas `.tscn`, `project.godot`, `.csproj`, `.editorconfig` y configuración del proyecto que forman parte del contenido de `cantask/`. No se editaron archivos de `cantask/`. El inventario no ejecuta ni afirma validaciones de compilación o de interfaz; esas corresponden a T01.

## Línea base T01

- Comando ejecutado: `dotnet build cantask/Cantask.csproj`.
- Resultado: compilación correcta, 0 errores y 2 advertencias `NU1900`. NuGet no pudo consultar el índice de vulnerabilidades de `https://api.nuget.org/v3/index.json` (no se pudo cargar el índice del origen). No se cambió código porque no hubo errores de compilación.
- Escena de ventana flotante: `res://escenas/VentanaFlotante.tscn`.
- Namespaces: los archivos C# bajo `cantask/` no declaran namespaces; los tipos están en el namespace global. Usan `using Godot` donde se necesita la API de Godot.
- Apertura/manual F5: pendiente. No se encontró Godot 4.8 instalado/disponible. El único acceso directo encontrado apunta a Godot 4.4.1 (`C:\Users\csf_l\Downloads\Godot_v4.4.1-stable_win64.exe\Godot_v4.4.1-stable_win64.exe`), versión distinta de la fijada en este proyecto; no se abrió con esa versión. Por tanto, no se verificó que Login llegue al Escritorio.
- Un solo monitor: no fue posible probar la aplicación. `scripts/Main.cs` llama a `DisplayServer.WindowSetCurrentScreen(1)` en toda ejecución Debug, sin comprobar primero `GetScreenCount() > 1`; el archivo registra el riesgo, pero no se afirma que la llamada haga fallar la app. La especificación reserva la corrección para T05.
- El T03 actualizado en la especificación define reemplazar los modelos indicados sin migración/capa de compatibilidad, lo que sustituye la propuesta de compatibilidad aditiva anotada en la sección de diferencias de T00.
