# CANTASK v1: especificación para Codex

Fuente de verdad de la v1. Los documentos de `cantask_documentos/docs/CANTASK_*.md` dan contexto: consúltalos para entender una regla, pero no implementes nada de ellos que no esté aquí.
`[SUPUESTO]` = propuesta revisable por el propietario. Impleméntala tal como está salvo que él la cambie.

## 1. Contexto del proyecto

Cantask es una app de escritorio local y monousuario para Windows que conserva proyectos, notas y pensamientos conectados, y registra tiempo y gastos (módulo CanTime).
Flujo: `Login -> Menú de proyectos -> Escritorio` con ventanas flotantes.
El trabajo se reparte en dos ramas: lógica (modelos, dominio, persistencia, pruebas) y frontend (escenas y scripts de UI). Ver 3.1.
No es un gestor de productividad: sin plazos, rachas, puntuaciones ni penalizaciones.

**Fuera de alcance en v1 (no implementar ni dejar código a medias):**
- Telegram, IA, sincronización, colaboración, cualquier acceso a red.
- Detección de aplicaciones activas.
- Relevancia, decaimiento, prioridad, vitalidad numérica.
- Jerarquía padre-hijo, Canvas, grafo visual, terminal.
- Serendipia, Eco, Registro fósil, Historia viva, versionado.
- Diario, Biblioteca, Galería, logros, Jardín, mutación de tipos, música.
- Importación, borrado físico (salvo quitar relaciones, ver 4.2) y papelera. `[SUPUESTO]`
- Modo compacto independiente y gráficos estadísticos. `[SUPUESTO]`
- Autenticación real. El login existente es simulado y no protege datos.

## 2. Stack técnico y convenciones

**Stack**
- Godot con C# (.NET), Windows.
- Editor: Godot 4.8 .NET (la versión de `project.godot`). No abrir ni probar el proyecto con otra versión.
- Versión: la de `Godot.NET.Sdk` en `cantask/Cantask.csproj` y la de `project.godot`. Framework destino: el del `.csproj`. No actualizar ninguno.
- Persistencia: un archivo JSON con `System.Text.Json`. `[SUPUESTO]`
- Pruebas: xUnit, solo en `tests/`. `[SUPUESTO]`

**Librerías permitidas:** biblioteca estándar de .NET y API de Godot. En `tests/`: `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`. Cualquier otra requiere aprobación.

**Convenciones**
- Identificadores en español, sin tildes ni ñ. `PascalCase` para tipos y miembros públicos, `_camelCase` para campos privados.
- Un tipo público por archivo; nombre de archivo = nombre del tipo.
- Scripts de nodos: `public partial class`.
- Respeta el estilo de `.editorconfig`. El código existente no declara namespaces (namespace global): los archivos nuevos tampoco declaran `namespace`.
- `scripts/modelos/` y `scripts/dominio/` NO usan `using Godot`.
- La UI no modifica datos directamente: llama a un servicio de dominio.
- Colores y fuentes salen de `cantask/temas/` y `cantask/recursos/fuentes/` (ubicación real; no existe `scripts/temas/`). No los fijes en las escenas nuevas.

**Prohibiciones**
- No reescribir ni renombrar archivos existentes sin que la tarea lo pida.
- No borrar miembros existentes sin informar quién los usa.
- No editar `.godot/`, `.uid`, `.import` ni `Cantask.csproj.old`.
- En `.tscn`, no cambiar identificadores de recursos existentes.
- No poner `[Tool]` en scripts.
- No usar `DateTime.Now`: usa `IReloj`.
- No usar `float` ni `double` para dinero.
- No declarar verificada una comprobación que no ejecutaste.

## 3. Árbol de archivos objetivo

`(E)` existe, `(N)` nuevo. Los archivos existentes no listados se conservan.

```text
raíz/
├── AGENTS.md                         (N) reglas para Codex
├── cantask_documentos/
│   ├── CANTASK_SPEC_V1.md            (E) este documento
│   └── docs/
│       ├── CANTASK_*.md              (E) contexto: visión, núcleo, funciones, decisiones, glosario, roadmap
│       └── INVENTARIO.md             (E) estado real del código (T00, T01)
├── Sprites/                          (E) originales; Godot NO los ve
├── tests/Cantask.Tests/              (N) FUERA de cantask/
└── cantask/                          proyecto Godot (res://)
    ├── escenas/
    │   ├── Main.tscn                 (E) navegación entre pantallas
    │   ├── Login.tscn                (E)
    │   ├── MenuProyectos.tscn        (N) lista, crear, archivar, avatar
    │   ├── Escritorio.tscn           (E) contenedor de ventanas
    │   └── VentanaFlotante.tscn      (E) marco reutilizable
    ├── ui/
    │   ├── componentes/              (E) + AvatarSprite.tscn (N)
    │   └── ventanas/                 (N) contenido de cada ventana
    │       ├── VentanaNotas.tscn
    │       ├── VentanaPensamientos.tscn   buscar, crear, editar, relacionar
    │       ├── VentanaCronometro.tscn
    │       ├── VentanaHistorial.tscn      intervalos y totales
    │       └── VentanaGastos.tscn
    ├── recursos/sprites/avatar/      (N) copias de Sprites/
    └── scripts/
        ├── MenuProyectos.cs          (N)
        ├── AvatarSprite.cs           (N)
        ├── ventanas/                 (N) un .cs por ventana
        ├── modelos/                  (E) + nuevos de la sección 4.1
        ├── dominio/                  (N) interfaces `IServicio*.cs` y tipos auxiliares de 4.8, un tipo por archivo
        │   ├── ServicioProyectos.cs
        │   ├── ServicioNotas.cs
        │   ├── ServicioPensamientos.cs    incluye relaciones y búsqueda
        │   ├── ServicioCronometro.cs      máquina de estados
        │   ├── ServicioEstado.cs          ventanas, tema, último proyecto
        │   ├── ServicioHistorial.cs       cortes por día y totales
        │   ├── ServicioGastos.cs
        │   ├── IReloj.cs / RelojSistema.cs
        │   ├── ContenedorServicios.cs     agrupa las interfaces de servicio
        │   ├── FabricaServicios.cs        ensambla implementaciones (T15)
        │   └── Resultado.cs
        └── servicios/                (E)
            ├── IRepositorio.cs       (E) adaptar, no duplicar
            ├── RepositorioMemoria.cs (E) se usa en pruebas
            ├── RepositorioJson.cs    (N) lectura y escritura segura
            └── BloqueoInstancia.cs   (N) archivo de bloqueo de una sola instancia
```

### 3.1 Propiedad de archivos y ramas `[SUPUESTO]`

Dos personas trabajan en el mismo repositorio, en ramas distintas: `main` (lógica) y `frontend` (UI). Lee `main` como la rama de lógica vigente (hoy `BackIntegradOre`) y `frontend` como la rama de UI, sean cuales sean sus nombres reales; no cambies de rama por tu cuenta. Cada tarea del plan lleva la etiqueta `[LOGICA]` o `[UI]`.

| Propietario | Rutas |
|---|---|
| Lógica | `cantask/scripts/modelos/`, `cantask/scripts/dominio/`, `cantask/scripts/servicios/`, `tests/`, `cantask_documentos/`, `AGENTS.md`, `README.md`, `cantask/Cantask.csproj` |
| UI | `cantask/escenas/`, `cantask/ui/`, `cantask/scripts/ventanas/`, `cantask/temas/`, `cantask/recursos/`, `Sprites/`, `cantask/project.godot`, y los scripts de UI: `Main.cs`, `Login.cs`, `MenuProyectos.cs`, `Escritorio.cs`, `VentanaFlotante.cs`, `NivelVentana.cs`, `BarraSuperior.cs`, `PanelLateral.cs`, `RelojWidget.cs`, `Nota.cs`, `AvatarSprite.cs`, `GestorTema` |

Archivo compartido: `ModoVisual.cs` (ver 4.1). Cualquiera puede añadirle valores; nadie lo renombra ni le quita valores sin aprobación.

Reglas:
- Una tarea `[LOGICA]` no modifica `.tscn`, ni rutas de UI. Una tarea `[UI]` no modifica rutas de lógica, `tests/` ni `cantask_documentos/`. Si necesitas un cambio en la otra parte, detente y pídelo.
- La UI no usa `IRepositorio` ni muta modelos: solo llama a los servicios de 4.8 y refresca la vista tras cada escritura.
- Excepción de compilación: si un cambio de modelo (T03) rompe un archivo de UI, haz el mínimo para compilar, lista cada archivo tocado en el informe y avisa para que la rama `frontend` lo integre.
- Flujo de integración: la lógica se fusiona en `main`; el frontend fusiona `main` en su rama con frecuencia. Las interfaces de 4.8 son contrato: no cambies una firma sin avisar.
- Mientras una implementación no exista, la UI programa contra la interfaz con falsos propios; no los subas a `main`.

## 4. Especificaciones técnicas y contratos

### 4.1 Modelos

Reglas comunes:
- `Id`: `Guid`, inmutable.
- Instantes: `DateTimeOffset` en UTC, sufijo `Utc`.
- `ArchivadoEnUtc == null` significa no archivado.
- Texto: aplicar `Trim()`. Título/nombre: 1 a 200 caracteres. Contenido: máximo 20 000. `[SUPUESTO]`

| Modelo | Campos (además de `Id`) |
|---|---|
| `Proyecto` | Nombre, Descripcion, Etapa, CreadoEnUtc, UltimaInteraccionUtc, ArchivadoEnUtc |
| `NotaDatos` | ProyectoId?, Texto, CreadaEnUtc, ModificadaEnUtc, ConvertidaEnId?, ArchivadoEnUtc |
| `Pensamiento` | ProyectoId, Tipo, Titulo, Contenido, Url?, CompletadoEnUtc?, CreadoEnUtc, ModificadoEnUtc, ArchivadoEnUtc |
| `Relacion` | OrigenId, DestinoId, Tipo, CreadaEnUtc |
| `CategoriaTiempo` | Nombre, Orden, ArchivadoEnUtc |
| `IntervaloTiempo` | CategoriaId, InicioUtc, FinUtc?, AnuladoEnUtc |
| `Gasto` | ImporteCentavos (`long`), Descripcion, Fecha (`string` `yyyy-MM-dd`), CreadoEnUtc, AnuladoEnUtc |
| `EstadoSesion` | UltimoProyectoId?, CategoriaPausadaId?, UltimoLatidoUtc, ModoVisual, VentanasPorProyecto |
| `DatosCantask` | SchemaVersion = 1 y una lista por cada modelo, más `EstadoSesion` |

Definiciones:
- `Etapa`: `Germinando | Creciendo | Floreciendo | Hibernando`. La elige el usuario. Archivado NO es una etapa.
- `Tipo` de pensamiento: `Tarea | Idea | Pregunta | Recurso | Concepto`. `CompletadoEnUtc` solo aplica a `Tarea`; `Url` solo a `Recurso`. Al cambiar de tipo, conserva ambos valores y ocúltalos.
- `Tipo` de relación: tipo `TipoRelacion` = `Vinculo` (por defecto) | `Precede` (origen va antes que destino). `[SUPUESTO]` el nombre del tipo.
- `EstadoSesion` es el contexto de trabajo. `Sesion.cs` (existente) es la sesión del usuario: no los fusiones.
- `VentanasPorProyecto`: tipo de ventana, x, y, ancho, alto, abierta.

**Contrato de serialización y tipos auxiliares** `[SUPUESTO]`
- `DatosCantask`: `int SchemaVersion` (constante 1), `List<Proyecto> Proyectos`, `List<NotaDatos> Notas`, `List<Pensamiento> Pensamientos`, `List<Relacion> Relaciones`, `List<CategoriaTiempo> Categorias`, `List<IntervaloTiempo> Intervalos`, `List<Gasto> Gastos`, `EstadoSesion Estado`.
- `EstadoSesion.VentanasPorProyecto`: `Dictionary<Guid, List<EstadoVentana>>`. `EstadoVentana`: `TipoVentana Tipo`, `double X`, `double Y`, `double Ancho`, `double Alto`, `bool Abierta`.
- `TipoVentana`: `Notas | Pensamientos | Cronometro | Historial | Gastos`. `ModoVisual`: `NeoCyberRetro | WebCore`. El enum ya existía en el proyecto (archivo `ModoVisual.cs`) y se reutiliza tal cual: es un archivo COMPARTIDO entre UI y persistencia (lo usa `EstadoSesion`). Debe seguir sin `using Godot`. La UI solo puede AÑADIR valores; renombrar o quitar uno requiere aprobación, porque los valores se guardan como texto en el JSON.
- Los modelos son clases con propiedades públicas (`Id` con `init`) aptas para `System.Text.Json`. `[SUPUESTO]` Mutabilidad: salvo `Id` (`init`), todas las propiedades de los modelos son `get; set;`, incluidas `DatosCantask.Estado` y todas las de `EstadoSesion`, porque `IRepositorio.Aplicar` solo permite mutar la copia recibida. `Estado` nunca es `null` (se inicializa con `new()`). Enums como texto (`JsonStringEnumConverter`), nombres de propiedad sin transformar.

**Adaptación del código existente (T03)** `[SUPUESTO]`
No hay datos persistidos: los modelos actuales se REEMPLAZAN, sin capa de compatibilidad ni migración. Cambios obligatorios:
- `Proyecto`: `Id` pasa a `Guid`; añade los campos de la tabla; el campo de etapa se llama `Etapa` y su tipo conserva el nombre `CicloVital`; elimina `MascotaId` y `Vitalidad`.
- `CicloVital`: elimina el valor `Archivado`.
- `TipoPensamiento`: valores `Tarea | Idea | Pregunta | Recurso | Concepto`.
- `Pensamiento`: `Id` y `ProyectoId` pasan a `Guid`; añade los campos de la tabla; elimina `PadreId`.
- `DefinicionMascota`: cambia `Godot.Color ColorMarcador` por `string ColorHex` (`#RRGGBB`) para quitar `using Godot` de `modelos/`. Su futuro se decide en T08U.
- `Usuario`: sin cambios.
- Para que T03 compile, adapta lo mínimo en `RepositorioMemoria.cs`, `IRepositorio.cs` (solo tipos de parámetros y retorno), `Sesion.cs` y cualquier consumidor. Lista cada miembro eliminado y quién lo usaba.
- Cualquier otro conflicto que cambie una regla de esta sección: detente y pregunta.

### 4.2 Reglas de negocio

**Proyectos**
- Archivar oculta el proyecto y su contenido sin modificar los elementos hijos. Restaurar lo devuelve igual.
- Indicador informativo (calculado, no guardado): `Activo` si `UltimaInteraccionUtc` tiene 14 días o menos; `Aletargado` si tiene más. `[SUPUESTO]` No bloquea, no notifica y no cambia `Etapa`. Sustituye a la vitalidad.
- Actualizan `UltimaInteraccionUtc`: abrir el proyecto y crear o editar su contenido.

**Notas y pensamientos**
- Una nota puede no tener proyecto.
- Convertir nota: exige proyecto y tipo. Crea un `Pensamiento` (título = primera línea no vacía, máx. 200; contenido = texto completo), guarda `ConvertidaEnId` y archiva la nota. Es una sola escritura.
- Una nota ya convertida no se convierte otra vez ni se restaura (`ValidacionFallida`). `[SUPUESTO]`
- Una nota nueva toma el proyecto actual como `ProyectoId`; el usuario puede cambiarlo a otro proyecto o a "Sin proyecto". Al convertir, el proyecto de la nota es el valor por defecto. `[SUPUESTO]`
- Cada pensamiento pertenece a un único proyecto. `[SUPUESTO]`

**Relaciones**
- Solo entre pensamientos del mismo proyecto. `[SUPUESTO]`
- Prohibido: origen = destino; duplicar (origen, destino, tipo). En `Vinculo`, A-B y B-A son duplicados.
- Los ciclos están permitidos.
- Quitar una relación pide confirmación, no toca los pensamientos y la elimina de la lista (única eliminación física de v1). `[SUPUESTO]`
- Si un extremo está archivado, la relación se conserva y se muestra como "archivado".

**Búsqueda**
- Sobre título, contenido y URL; sin distinguir mayúsculas ni tildes.
- Alcance: proyecto actual o todos. Archivados solo si se marca la casilla. Los pensamientos de un proyecto archivado cuentan como archivados.

**Recursos**
- Abrir `Url` con `OS.ShellOpen` solo si es absoluta y usa `http` o `https`.

### 4.3 Cronómetro

Categorías iniciales: Trabajando, Transporte, Comiendo, Durmiendo, Descansando, Ocio. Editables, ampliables y archivables. Nombre único entre las no archivadas.

Estados derivados:
- `Corriendo`: existe un intervalo con `FinUtc == null` no anulado.
- `Pausado`: no existe y `CategoriaPausadaId != null`.
- `Detenido`: ninguno de los anteriores.

| Operación | Desde | Efecto |
|---|---|---|
| Iniciar(cat) | Detenido | Abre intervalo |
| CambiarA(cat) | Corriendo | Cierra y abre con el mismo instante. Misma categoría: sin efecto |
| CambiarA(cat) | Pausado | Abre intervalo y limpia la pausa |
| Pausar | Corriendo | Cierra y guarda `CategoriaPausadaId` |
| Reanudar | Pausado | Abre intervalo de esa categoría y limpia la pausa |
| Finalizar | Corriendo o Pausado | Cierra si hay intervalo y limpia la pausa |

Cualquier otra combinación devuelve `TransicionInvalida`. Cada operación es una sola escritura. Máximo un intervalo abierto. No se archiva la categoría en curso o pausada. No se inicia ni se cambia a una categoría archivada (`ValidacionFallida`). `[SUPUESTO]`

**Tiempo**
- Duración = fin (o ahora) menos `InicioUtc`. Nunca un contador incremental.
- `IReloj`: `DateTimeOffset AhoraUtc { get; }` y `TimeZoneInfo ZonaLocal { get; }`. "Hoy" y los periodos se calculan con `ZonaLocal`. `[SUPUESTO]`
- Cerrar la app o suspender el equipo no detiene el intervalo.
- Guardar `UltimoLatidoUtc` cada 60 s y al cerrar.
- Al arrancar, si el intervalo abierto lleva más de 12 h `[SUPUESTO]`, ofrecer: seguir, cerrar en el último latido (leído antes de actualizarlo) o cerrar a una hora elegida. Sin respuesta, sigue abierto.
- Si ahora < `InicioUtc` (cambio de reloj): mostrar 0 y un aviso; rechazar el cierre y el cambio con `FechaInvalida` hasta que el usuario corrija el inicio.

**Correcciones**
- Editar inicio, fin y categoría. Anular en lugar de borrar.
- Rechazar `FinUtc <= InicioUtc`, fechas futuras y solapamientos. Intervalos contiguos son válidos.
- No se guarda el valor anterior. `[SUPUESTO]`

**Historial y totales**
- Periodos: hoy, ayer, semana (inicia lunes `[SUPUESTO]`), mes. Hora local del sistema.
- Un intervalo que cruza un límite se reparte solo en el cálculo, sin partir el registro.
- Totales por categoría; excluyen anulados; el abierto cuenta hasta ahora. Los huecos no se rellenan.

### 4.4 Gastos

- Entrada: importe, descripción, fecha (por defecto hoy; admite pasadas, no futuras `[SUPUESTO]`).
- Importe: texto como `123`, `123.45` o `123,45`; sin separador de miles; mayor que 0; máx. 2 decimales. Parsear con `decimal` y guardar centavos. Moneda MXN.
- Editar y anular con confirmación. Totales por los mismos periodos, sin anulados.
- No se vinculan a proyectos ni a intervalos.

### 4.5 Persistencia

- Archivo: `user://cantask_datos.json`. UTF-8, enums como texto.
- Escritura: serializar a `.tmp`, volcar a disco, `File.Replace` dejando `.bak`; primera vez, `File.Move`.
- Cada cambio se aplica sobre una copia de los datos; la memoria se actualiza solo si la escritura tuvo éxito.
- La ruta se pasa al repositorio como cadena (`ProjectSettings.GlobalizePath` en la capa Godot).
- Una sola instancia: archivo de bloqueo abierto con `FileShare.None`.
- Exportar: copia del JSON a una ruta elegida. Restaurar es manual: cerrar la app y reemplazar el archivo.
- Bloqueo: `user://cantask.lock`, abierto con `FileMode.OpenOrCreate`, `FileAccess.ReadWrite`, `FileShare.None`, y retenido hasta cerrar la app. `[SUPUESTO]`
- Un `.tmp` huérfano se ignora al cargar y se sobrescribe en la siguiente escritura. `[SUPUESTO]`
- Copia de datos para aplicar cambios: copia profunda por serialización JSON. `[SUPUESTO]`

**Contrato `IRepositorio`** (reemplaza los cuatro métodos de lectura actuales; adapta los consumidores) `[SUPUESTO]`
```csharp
public enum EstadoCarga { Nuevo, Normal, RecuperadoDeBak, Bloqueado, VersionFutura }
public sealed record ResultadoCarga(EstadoCarga Estado, string Mensaje, string Ruta);

public interface IRepositorio
{
    ResultadoCarga Cargar();                      // una vez al arrancar
    DatosCantask Datos { get; }                   // solo lectura; no mutar
    Resultado Aplicar(Action<DatosCantask> cambio); // copia -> cambia -> escribe -> sustituye memoria solo si hubo éxito
    Resultado Exportar(string rutaDestino);
}
```
- `Aplicar` en `Bloqueado` o `VersionFutura` devuelve `FalloEscritura` sin escribir.
- `RepositorioMemoria` implementa el mismo contrato sin E/S (`Exportar` devuelve `FalloEscritura`).
- Elimina `ObtenerMascotas` y `ObtenerMascota`: el avatar es único (4.7).

### 4.6 Errores

Los servicios devuelven `Resultado` (éxito o código y mensaje). No lanzan excepciones por errores del usuario.

| Caso | Respuesta |
|---|---|
| `ValidacionFallida` | Mensaje junto al campo; no guardar; conservar lo escrito |
| `NoEncontrado` | Avisar y refrescar la vista |
| `Duplicado`, `Solapamiento`, `FechaInvalida`, `TransicionInvalida` | Explicar la causa; datos intactos |
| `FalloEscritura` | Avisar que no se guardó; mantener estado anterior; permitir reintentar |
| Archivo principal dañado | Copiarlo como `.danado-<fecha>`, cargar `.bak` y avisar |
| Principal y `.bak` dañados | Modo bloqueado: no escribir nada; mostrar la ruta; cerrar la app tras el aviso `[SUPUESTO]` |
| Falta el principal y existe `.bak` | Cargar `.bak` y avisar |
| `SchemaVersion` mayor que la soportada | No escribir; pedir actualizar la app; cerrar la app tras el aviso `[SUPUESTO]` |
| Segunda instancia | Avisar y cerrar |
| Falta un sprite | Mostrar marcador de posición; no fallar |

**Tipos** `[SUPUESTO]`: `Resultado` (`bool Exito`, `CodigoError Codigo`, `string Mensaje`) y `Resultado<T>` (añade `T Valor`). `CodigoError`: `Ninguno | ValidacionFallida | NoEncontrado | Duplicado | Solapamiento | FechaInvalida | TransicionInvalida | FalloEscritura`. El mensaje va en español, para mostrarse al usuario.

No registrar en logs textos de notas ni descripciones de gastos.

### 4.7 Interfaz y avatar

- Menú de proyectos: avatar junto a cada proyecto; crear, abrir, archivar, restaurar; cambiar etapa.
- Escritorio: avatar en la esquina inferior derecha; barra superior con acceso a las cinco ventanas, volver al menú y cronómetro actual.
- Ventanas: abrir, cerrar, arrastrar desde el título, traer al frente; siempre con el título dentro del área visible; guardar geometría al soltar y al cerrar; una por tipo.
- Cerrar una ventana nunca detiene el cronómetro.
- `AvatarSprite`: `TextureRect` que conserva proporción, filtro nearest, sin bloquear clics fuera de su área. `SpriteProyecto.png` = reposo; `SpriteClick.png` = al hacer clic, 0,3 s. `[SUPUESTO]` Si algún PNG es una hoja de varios cuadros, detente y pregunta.
- Atajos: `Esc` cierra la ventana activa; `Ctrl+F` abre `VentanaPensamientos` con el foco en el campo de búsqueda. `[SUPUESTO]`
- Avatar único para toda la app (el mismo en cada fila del menú y en el escritorio); no hay avatar por proyecto. `[SUPUESTO]`
- `VentanaNotas`: una sola ventana con lista (notas del proyecto actual y sin proyecto; casilla para ver archivadas) y editor. Una nota se muestra por su primera línea no vacía; no hay campo título. `Nota.cs` y `Nota.tscn` existentes quedan sin conectar a la UI; no los borres. `[SUPUESTO]`
- Barra superior: los botones de ventanas aún no implementadas quedan deshabilitados. `PanelLateral` (pestañas de relleno y "Mascota (pendiente)") y la acción "nodo (pendiente)" se desconectan de la UI; no borres sus archivos y anótalo en `cantask_documentos/docs/INVENTARIO.md`. `[SUPUESTO]`

### 4.8 Contrato de servicios `[SUPUESTO]`

Fuente de verdad para lógica y UI. Los tipos viven en `scripts/dominio/` (sin `using Godot`), sin `namespace` (global), como el resto del proyecto. Todo método que escribe devuelve `Resultado` o `Resultado<T>`; no lanza excepciones por errores del usuario. Las lecturas devuelven copias de solo lectura. `Guid?` = opcional. Los textos se normalizan con `Trim()` dentro del servicio.

```csharp
public enum IndicadorActividad { Activo, Aletargado }
public enum PeriodoTiempo { Hoy, Ayer, Semana, Mes }
public enum FaseCronometro { Detenido, Corriendo, Pausado }
public enum DireccionRelacion { Saliente, Entrante }
public enum OpcionRecuperacion { Seguir, CerrarEnUltimoLatido, CerrarEnHoraElegida }

public sealed record SituacionCronometro(FaseCronometro Fase, Guid? CategoriaId,
    DateTimeOffset? InicioUtc, TimeSpan Duracion, bool RelojAtrasado);
public sealed record VistaRelacion(Relacion Relacion, DireccionRelacion Direccion,
    Guid OtroId, string OtroTitulo, bool OtroArchivado);
public sealed record TotalCategoria(Guid CategoriaId, TimeSpan Duracion);
public sealed record IntervaloLargo(Guid IntervaloId, DateTimeOffset InicioUtc, DateTimeOffset UltimoLatidoUtc);

public interface IServicioProyectos
{
    IReadOnlyList<Proyecto> Listar(bool incluirArchivados);
    Resultado<Proyecto> Crear(string nombre, string descripcion);
    Resultado Editar(Guid id, string nombre, string descripcion);
    Resultado CambiarEtapa(Guid id, CicloVital etapa);
    Resultado Archivar(Guid id);
    Resultado Restaurar(Guid id);
    Resultado Abrir(Guid id);                       // actualiza UltimaInteraccionUtc y el último proyecto
    IndicadorActividad ObtenerIndicador(Guid id);
}

public interface IServicioNotas
{
    IReadOnlyList<NotaDatos> Listar(Guid? proyectoActualId, bool incluirArchivadas); // las del proyecto y las sin proyecto
    Resultado<NotaDatos> Crear(Guid? proyectoId, string texto);
    Resultado Editar(Guid id, string texto, Guid? proyectoId);
    Resultado Archivar(Guid id);
    Resultado Restaurar(Guid id);
}

public interface IServicioPensamientos
{
    IReadOnlyList<Pensamiento> Listar(Guid proyectoId, bool incluirArchivados);
    IReadOnlyList<Pensamiento> Buscar(string texto, Guid? proyectoId, bool incluirArchivados); // proyectoId null = todos
    Resultado<Pensamiento> Crear(Guid proyectoId, TipoPensamiento tipo, string titulo, string contenido, string? url);
    Resultado Editar(Guid id, TipoPensamiento tipo, string titulo, string contenido, string? url);
    Resultado MarcarCompletado(Guid id, bool completado);   // solo Tarea
    Resultado Archivar(Guid id);
    Resultado Restaurar(Guid id);
    Resultado<Pensamiento> ConvertirNota(Guid notaId, Guid proyectoId, TipoPensamiento tipo);
    bool EsUrlAbrible(string? url);                          // absoluta, http o https
    IReadOnlyList<VistaRelacion> ListarRelaciones(Guid pensamientoId);
    Resultado<Relacion> AgregarRelacion(Guid origenId, Guid destinoId, TipoRelacion tipo);
    Resultado QuitarRelacion(Guid relacionId);               // la UI pide confirmación antes
}

public interface IServicioCronometro
{
    SituacionCronometro ObtenerSituacion();                  // la UI lo consulta cada segundo; no escribe
    IReadOnlyList<CategoriaTiempo> ListarCategorias(bool incluirArchivadas);
    Resultado<CategoriaTiempo> CrearCategoria(string nombre);
    Resultado RenombrarCategoria(Guid id, string nombre);
    Resultado ArchivarCategoria(Guid id);
    Resultado Iniciar(Guid categoriaId);
    Resultado CambiarA(Guid categoriaId);
    Resultado Pausar();
    Resultado Reanudar();
    Resultado Finalizar();
    Resultado RegistrarLatido();                             // la UI lo llama cada 60 s y al cerrar
    IntervaloLargo? DetectarIntervaloLargo();                // intervalo abierto de más de 12 h; el último latido se captura al crear el servicio, antes del primer latido
    Resultado ResolverIntervaloLargo(OpcionRecuperacion opcion, DateTimeOffset? finElegidoUtc);
}

public interface IServicioHistorial
{
    IReadOnlyList<IntervaloTiempo> Listar(PeriodoTiempo periodo, bool incluirAnulados);
    Resultado EditarIntervalo(Guid id, Guid categoriaId, DateTimeOffset inicioUtc, DateTimeOffset? finUtc);
    Resultado AnularIntervalo(Guid id);
    IReadOnlyList<TotalCategoria> Totales(PeriodoTiempo periodo);
}

public interface IServicioGastos
{
    IReadOnlyList<Gasto> Listar(PeriodoTiempo periodo, bool incluirAnulados);
    Resultado<Gasto> Crear(string importeTexto, string descripcion, string? fecha);   // fecha null = hoy
    Resultado Editar(Guid id, string importeTexto, string descripcion, string fecha);
    Resultado Anular(Guid id);                               // la UI pide confirmación antes
    long TotalCentavos(PeriodoTiempo periodo);
}
// FormatoDinero.Formatear(long centavos) -> "$1,234.50" (MXN). Clase estática en dominio.

public interface IServicioEstado
{
    ModoVisual ObtenerModo();
    Resultado GuardarModo(ModoVisual modo);
    Guid? ObtenerUltimoProyecto();
    IReadOnlyList<EstadoVentana> ObtenerVentanas(Guid proyectoId);
    Resultado GuardarVentana(Guid proyectoId, EstadoVentana ventana);
}

public sealed class ContenedorServicios   // propiedades de solo lectura, una por interfaz, asignadas por constructor
{ /* Proyectos, Notas, Pensamientos, Cronometro, Historial, Gastos, Estado */ }
```
`FabricaServicios.Crear(IRepositorio repo, IReloj reloj)` devuelve un `ContenedorServicios` con las implementaciones reales (T15).

## 5. Plan de implementación

Una tarea por turno; detente al terminar. Cada tarea lleva `[LOGICA]` o `[UI]` (ver 3.1): modifica solo las rutas de su propietario. Al terminar, informa: archivos cambiados, comandos ejecutados, resultado y comprobaciones manuales pendientes.

Orden: las tareas `[LOGICA]` van en el orden indicado. Las `[UI]` de una función empiezan cuando existe la interfaz de 4.8 (tras T03B) y se prueban con la implementación real cuando su tarea `[LOGICA]` esté fusionada en `main`.

Comandos base:
```text
dotnet build cantask/Cantask.csproj
dotnet test tests/Cantask.Tests      (desde T02)
```
"Manual" significa probar en Godot con F5. Si no puedes ejecutarlo, entrega los pasos y márcalo como pendiente.

### Bloque lógica

**T00. Inventario (sin cambiar código)** — COMPLETADA; no repetir

**T01. Línea base `[LOGICA]`** — COMPLETADA (build correcto; prueba manual F5 pendiente de hacer con Godot 4.8); no repetir
- Archivos: ninguno salvo corrección de errores de compilación y un anexo "Línea base T01" en `cantask_documentos/docs/INVENTARIO.md`.
- Acción: compilar y abrir el proyecto si puedes. Anota: advertencias, ruta real de `VentanaFlotante.tscn`, namespaces usados y si `Main.cs` falla con un solo monitor (se resuelve en T05U).
- Aceptación: `build` sin errores; advertencias y observaciones anotadas. Manual: login llega al escritorio como hasta ahora.

**T02. Proyecto de pruebas `[LOGICA]`**
- Archivos: `tests/Cantask.Tests/`.
- Acción: crear el proyecto xUnit con el mismo framework destino y una prueba trivial. NO añadas aún `<Compile Include>`: hoy `modelos/` y `RepositorioMemoria.cs` usan `using Godot`. T03 enlazará `modelos/` y `dominio/`; T04, los repositorios. No referenciar el proyecto Godot ni añadirlo a `Cantask.sln`.
- Aceptación: `dotnet test tests/Cantask.Tests` pasa y `build` de la app sigue bien.

**T03. Modelos `[LOGICA]`** — COMPLETADA; no repetir
- Archivos: `scripts/modelos/`, `scripts/dominio/IReloj.cs`, `RelojSistema.cs`, `Resultado.cs` (con `Resultado<T>` y `CodigoError`), `tests/Cantask.Tests/Cantask.Tests.csproj`, y lo mínimo en consumidores (ver 4.1 y la excepción de 3.1).
- Acción: implementar 4.1 y los tipos de 4.6; enlazar `modelos/` y `dominio/` en el proyecto de pruebas, sin archivo alguno que use `using Godot`.
- Aceptación: `build` y `dotnet test` pasan; prueba de ida y vuelta JSON de `DatosCantask` con todos los tipos; ningún archivo de `modelos/` ni `dominio/` contiene `using Godot`.

**T03B. Interfaces de servicios `[LOGICA]`** — COMPLETADA; no repetir

**T04. Contrato del repositorio y repositorio en memoria `[LOGICA]`**
- Archivos: `IRepositorio.cs`, `RepositorioMemoria.cs`, `tests/Cantask.Tests/Cantask.Tests.csproj` y pruebas nuevas.
- Acción: implementar el contrato `IRepositorio` de 4.5 (`Cargar`, `Datos`, `Aplicar`, `Exportar`) y `ResultadoCarga`/`EstadoCarga`; eliminar `ObtenerMascotas`/`ObtenerMascota` y los cuatro métodos de lectura actuales (informa sus usuarios); quitar `using Godot` de `RepositorioMemoria.cs`; sembrar categorías (4.3) solo en datos nuevos; `RepositorioMemoria` sin E/S y sin datos de muestra; enlazar ambos en el proyecto de pruebas.
- Aceptación: pruebas de `Aplicar` (copia profunda: si el cambio lanza o falla, `Datos` queda intacto; si tiene éxito, `Datos` refleja el cambio), categorías sembradas una sola vez y `Exportar` en memoria (`FalloEscritura`). `build` y `dotnet test` pasan.

**T04B. Repositorio JSON y bloqueo de instancia `[LOGICA]`**
- Archivos: `RepositorioJson.cs`, `BloqueoInstancia.cs`, `tests/Cantask.Tests/Cantask.Tests.csproj` y pruebas nuevas.
- Acción: implementar 4.5 (escritura segura con `.tmp` y `.bak`, bloqueo) y los casos de archivo de 4.6. `BloqueoInstancia`: `static Resultado<BloqueoInstancia> Adquirir(string ruta)`, `IDisposable`.
- Aceptación: pruebas en carpeta temporal para primera carga, reinicio, `.tmp` huérfano, principal dañado, ambos dañados, falta el principal con `.bak`, versión futura, fallo de escritura, `Exportar` a una ruta y segundo bloqueo.

**T06. Servicio de proyectos `[LOGICA]`**
- Archivos: `scripts/dominio/ServicioProyectos.cs`, `tests/Cantask.Tests/ServicioProyectosTests.cs`. Además, corrección de T03: `scripts/modelos/DatosCantask.cs` y `scripts/modelos/EstadoSesion.cs` (o el archivo donde estén esos tipos), solo cambiando `init` por `set` en `Estado` y en las propiedades de `EstadoSesion`; ningún otro cambio de modelo. `[SUPUESTO]` Si el proyecto de pruebas no enlaza ya `dominio/`, el ajuste mínimo del `.csproj` se justifica en el informe. `[SUPUESTO]`
- Acción: `public sealed class ServicioProyectos : IServicioProyectos`, sin namespace, con constructor `ServicioProyectos(IRepositorio repositorio, IReloj reloj)` (patrón de todos los servicios). Implementa 4.2 y 4.8 sin cambiar ninguna firma; sin `DateTime.Now` ni `using Godot`. `[SUPUESTO]` Reglas de esta tarea:
  1. Validar y comprobar existencia ANTES de llamar a `Aplicar`; `ValidacionFallida` y `NoEncontrado` se devuelven sin llamar a `Aplicar`. Dentro del cambio solo se muta la copia que recibe `Aplicar` (buscar por `Id` en esa copia, nunca en `Datos`). Si `Aplicar` falla, se devuelve su `Resultado`.
  2. Nombre: `Trim()`, 1 a 200 caracteres tras el `Trim`; `null` o solo espacios = `ValidacionFallida`. Descripción: `null` se trata como vacía; puede ser vacía; máximo 20 000 tras `Trim`. Los nombres repetidos están permitidos (no hay `Duplicado`).
  3. `Crear`: `Id` nuevo, `Etapa = Germinando`, `CreadoEnUtc = UltimaInteraccionUtc = reloj.AhoraUtc`, `ArchivadoEnUtc = null`. `Valor` devuelto es una copia.
  4. `Listar`: devuelve copias (mutar lo devuelto no altera `Datos`); excluye archivados salvo `incluirArchivados`; orden por `UltimaInteraccionUtc` descendente y, en empate, por `CreadoEnUtc` descendente.
  5. Solo `Crear` y `Abrir` fijan `UltimaInteraccionUtc`. `Editar`, `CambiarEtapa`, `Archivar` y `Restaurar` no la modifican.
  6. `Archivar` solo fija `ArchivadoEnUtc = AhoraUtc` y `Restaurar` solo lo pone en `null`; ninguno toca notas, pensamientos, relaciones, intervalos ni gastos. `Archivar` de un proyecto ya archivado y `Restaurar` de uno no archivado devuelven `TransicionInvalida`. `Editar`, `CambiarEtapa` y `Abrir` sobre un proyecto archivado devuelven `TransicionInvalida`.
  7. `Abrir`: en UNA sola llamada a `Aplicar` fija `UltimaInteraccionUtc = AhoraUtc` y `Estado.UltimoProyectoId = id`.
  8. `CambiarEtapa`: un valor fuera de `CicloVital` es `ValidacionFallida`; la misma etapa es éxito sin cambios.
  9. `ObtenerIndicador`: `Activo` si `AhoraUtc - UltimaInteraccionUtc <= 14 días` exactos; `Aletargado` si es mayor o si el `Id` no existe.
- Aceptación: pruebas con reloj falso y `IRepositorio` falso que falla en `Aplicar`. Cubren: límite de 14 días (13 d, 14 d exactos = `Activo`, 14 d + 1 tick = `Aletargado`, id inexistente); archivar/restaurar sin tocar hijos (comparar la serialización JSON de notas, pensamientos, relaciones e intervalos antes y después) y sin alterar `UltimaInteraccionUtc`; `Abrir` actualiza `UltimaInteraccionUtc` y `UltimoProyectoId` en una sola llamada a `Aplicar`; nombre vacío, solo espacios, `null`, 200 y 201 caracteres devuelven el código correcto sin lanzar excepción; descripción de 20 001; `NoEncontrado` en cada operación con id inexistente; `FalloEscritura` deja `Datos` intactos; `Listar` y `Crear` devuelven copias. La prueba de ida y vuelta JSON de T03 sigue pasando. `build` y `dotnet test` pasan.

**T07. Servicio de estado `[LOGICA]`**
- Archivos: `scripts/dominio/ServicioEstado.cs`, `tests/Cantask.Tests/ServicioEstadoTests.cs`. `[SUPUESTO]`
- Acción: `public sealed class ServicioEstado : IServicioEstado`, sin namespace, con constructor `ServicioEstado(IRepositorio repositorio)` (no necesita `IReloj`). Mismas pautas que `ServicioProyectos`: sin `DateTime.Now`, sin `using Godot`, sin cambiar firmas de 4.8. `[SUPUESTO]` Reglas de esta tarea:
  1. Validar y comprobar existencia ANTES de llamar a `Aplicar`; los errores se devuelven sin llamar a `Aplicar`. Dentro del cambio solo se muta la copia recibida. Una sola llamada a `Aplicar` por escritura.
  2. `ObtenerModo` devuelve `Estado.ModoVisual`. `GuardarModo` con un valor fuera de `ModoVisual` devuelve `ValidacionFallida`.
  3. `ObtenerUltimoProyecto` devuelve `null` si no hay valor, si el proyecto ya no existe o si está archivado.
  4. `ObtenerVentanas` devuelve copias; lista vacía si el proyecto no tiene ventanas guardadas o no existe.
  5. `GuardarVentana`: `Tipo` fuera de `TipoVentana`, o `X`, `Y`, `Ancho`, `Alto` no finitos (`NaN`/infinito), o `Ancho <= 0` o `Alto <= 0` devuelven `ValidacionFallida`; proyecto inexistente devuelve `NoEncontrado`. Si ya hay una ventana del mismo `Tipo` para ese proyecto, la sustituye en su misma posición de la lista; si no, la añade al final. Guarda una copia, no la instancia recibida. Permite guardar ventanas de un proyecto archivado.
  6. Ninguna operación de este servicio modifica `UltimaInteraccionUtc` ni `UltimoProyectoId` (eso solo lo hace `IServicioProyectos.Abrir`).
- Aceptación: pruebas con `IRepositorio` falso que falla en `Aplicar`. Cubren: ida y vuelta por proyecto con dos proyectos independientes; sobrescribir una ventana del mismo tipo sin duplicarla ni cambiar su posición; modo visual ida y vuelta y valor inválido; `ObtenerUltimoProyecto` en `null`, existente, archivado e inexistente; validaciones de `GuardarVentana` (tipo inválido, `NaN`, ancho o alto 0) sin llamar a `Aplicar`; `NoEncontrado`; `FalloEscritura` deja `Datos` intactos; `ObtenerVentanas` y `GuardarVentana` usan copias; las operaciones no cambian `UltimaInteraccionUtc` ni `UltimoProyectoId`. `build` y `dotnet test` pasan.

**T09. Servicio de notas `[LOGICA]`**
- Archivos: `scripts/dominio/ServicioNotas.cs`, `tests/Cantask.Tests/ServicioNotasTests.cs`. `[SUPUESTO]`
- Acción: `public sealed class ServicioNotas : IServicioNotas`, sin namespace, con constructor `ServicioNotas(IRepositorio repositorio, IReloj reloj)`. Implementa 4.2 y 4.8 (incluida la regla de nota convertida) sin cambiar firmas; sin `DateTime.Now` ni `using Godot`. `[SUPUESTO]` Reglas de esta tarea:
  1. Mismas pautas que `ServicioProyectos`: validar y comprobar existencia ANTES de `Aplicar`; los errores se devuelven sin llamar a `Aplicar`; solo se muta la copia recibida; una sola `Aplicar` por escritura; las lecturas y los `Valor` devueltos son copias.
  2. Texto: `null` se trata como vacío; `Trim()`; puede quedar vacío (el editor guarda automáticamente); máximo 20 000 caracteres tras `Trim`, si no `ValidacionFallida`.
  3. `ProyectoId`, si no es `null`, debe existir (`NoEncontrado`).
  4. `Crear`: `Id` nuevo, `CreadaEnUtc = ModificadaEnUtc = AhoraUtc`, sin `ConvertidaEnId` ni `ArchivadoEnUtc`.
  5. `Editar`: actualiza `Texto`, `ProyectoId` y `ModificadaEnUtc = AhoraUtc`. Sobre una nota archivada (incluida la convertida) devuelve `TransicionInvalida`.
  6. Por 4.2 ("crear o editar su contenido"), `Crear` y `Editar` de una nota con proyecto fijan `UltimaInteraccionUtc = AhoraUtc` de ESE proyecto (el nuevo, si se cambió de proyecto) en la misma llamada a `Aplicar`. `Archivar` y `Restaurar` no la modifican. Una nota sin proyecto no toca ningún proyecto.
  7. `Listar(proyectoActualId, incluirArchivadas)`: devuelve las notas del proyecto indicado y las sin proyecto; con `proyectoActualId == null`, solo las sin proyecto. Las archivadas solo si `incluirArchivadas`. Orden por `ModificadaEnUtc` descendente.
  8. `Archivar`: `ArchivadoEnUtc = AhoraUtc`; si ya está archivada, `TransicionInvalida`. `Restaurar`: pone `ArchivadoEnUtc = null`; si la nota está convertida (`ConvertidaEnId != null`), `ValidacionFallida` (se comprueba antes que cualquier otra condición); si no está archivada, `TransicionInvalida`. Ninguna de las dos cambia `ModificadaEnUtc`.
- Aceptación: pruebas con reloj falso e `IRepositorio` falso que falla en `Aplicar`. Cubren: texto `null`, vacío, con espacios (se recorta), 20 000 y 20 001; proyecto inexistente en `Crear` y `Editar`; `NoEncontrado` en `Editar`, `Archivar` y `Restaurar`; listado con proyecto, sin proyecto (`null`), con y sin archivadas, orden y copias; `Crear`/`Editar` fijan `UltimaInteraccionUtc` del proyecto correcto (y no la de otro); `Archivar`/`Restaurar` no la tocan; archivar y restaurar; restaurar una nota convertida (`ValidacionFallida`) sin modificarla; `Editar` de nota archivada (`TransicionInvalida`); `FalloEscritura` deja `Datos` intactos. `build` y `dotnet test` pasan.

**T10. Servicio de pensamientos y búsqueda `[LOGICA]`**
- Archivos: `scripts/dominio/ServicioPensamientos.cs`, `tests/Cantask.Tests/ServicioPensamientosTests.cs`. `[SUPUESTO]`
- Acción: `public sealed class ServicioPensamientos : IServicioPensamientos`, sin namespace, con constructor `ServicioPensamientos(IRepositorio repositorio, IReloj reloj)`. Implementa 4.2 y 4.8 sin cambiar firmas; sin `DateTime.Now` ni `using Godot`. `[SUPUESTO]` Reglas de esta tarea:
  1. Mismas pautas que `ServicioProyectos` y `ServicioNotas`: validar y comprobar existencia ANTES de `Aplicar`; los errores se devuelven sin llamar a `Aplicar`; solo se muta la copia recibida; una sola `Aplicar` por escritura; lecturas y `Valor` devueltos son copias.
  2. Relaciones: la interfaz exige los tres métodos de relaciones, que T11 implementa. En T10 quedan como marcadores que compilan y no lanzan excepciones: `ListarRelaciones` devuelve lista vacía; `AgregarRelacion` y `QuitarRelacion` devuelven `ValidacionFallida` con mensaje "Relaciones pendientes de T11". T11 los sustituye. No se prueban en T10.
  3. Título: `Trim()`, 1 a 200 caracteres. Contenido: `null` se trata como vacío; máximo 20 000 tras `Trim`. `Url`: `null` o vacía = sin URL; máximo 2 000 caracteres tras `Trim`. Fallos = `ValidacionFallida`. `Tipo` fuera de `TipoPensamiento` = `ValidacionFallida`.
  4. `Url` solo se escribe cuando `Tipo == Recurso`; con cualquier otro tipo el parámetro se ignora y el valor guardado se conserva (4.1: "conserva ambos valores y ocúltalos"). `CompletadoEnUtc` solo cambia con `MarcarCompletado`; cambiar el tipo lo conserva.
  5. `Crear`: el proyecto debe existir (`NoEncontrado`) y no estar archivado (`TransicionInvalida`). `Id` nuevo, `CreadoEnUtc = ModificadoEnUtc = AhoraUtc`, sin `CompletadoEnUtc` ni `ArchivadoEnUtc`.
  6. `Editar`: actualiza tipo, título, contenido, `Url` (regla 4) y `ModificadoEnUtc`. Sobre un pensamiento archivado, `TransicionInvalida`.
  7. `MarcarCompletado`: solo `Tarea` (otro tipo = `ValidacionFallida`); archivado = `TransicionInvalida`. `completado = true` fija `CompletadoEnUtc = AhoraUtc` solo si estaba en `null` (si ya estaba completada, éxito sin cambios); `false` lo pone en `null`. Actualiza `ModificadoEnUtc`.
  8. Por 4.2 ("crear o editar su contenido"), `Crear`, `Editar`, `MarcarCompletado` (si cambia algo) y `ConvertirNota` fijan `UltimaInteraccionUtc = AhoraUtc` del proyecto del pensamiento, en la misma `Aplicar`. `Archivar` y `Restaurar` no la modifican ni cambian `ModificadoEnUtc`.
  9. `Archivar` de uno ya archivado y `Restaurar` de uno no archivado devuelven `TransicionInvalida`. No tocan relaciones.
  10. `Listar(proyectoId, incluirArchivados)`: proyecto inexistente = lista vacía. Sin `incluirArchivados`, excluye los pensamientos archivados y todos los de un proyecto archivado. Orden por `ModificadoEnUtc` descendente y, en empate, `CreadoEnUtc` descendente.
  11. `Buscar(texto, proyectoId, incluirArchivados)`: busca el texto recortado como subcadena en título, contenido y `Url`, sin distinguir mayúsculas ni tildes (descomponer en `FormD`, quitar marcas no espaciadas y comparar con `ToLowerInvariant`; se acepta que `ñ` equivale a `n`). Texto vacío o solo espacios = lista vacía. `proyectoId == null` = todos los proyectos. Los pensamientos de un proyecto archivado cuentan como archivados. Mismo orden que `Listar`.
  12. `ConvertirNota(notaId, proyectoId, tipo)`: `NoEncontrado` si no existe la nota o el proyecto; nota ya convertida = `ValidacionFallida`; nota archivada no convertida = `TransicionInvalida`; proyecto archivado = `TransicionInvalida`; nota sin texto (no hay primera línea no vacía) = `ValidacionFallida`; `Tipo` inválido = `ValidacionFallida`. Título = primera línea no vacía recortada y truncada a 200 caracteres; contenido = texto completo de la nota; `Url` sin valor. En UNA sola `Aplicar`: crea el pensamiento, fija `ConvertidaEnId` de la nota con el `Id` nuevo y le pone `ArchivadoEnUtc = AhoraUtc` (no cambia su `ModificadaEnUtc`).
  13. `EsUrlAbrible`: `true` solo si, tras `Trim`, es una URI absoluta con esquema `http` o `https` (sin distinguir mayúsculas); `null`, vacío, relativas y otros esquemas (`file`, `javascript`, `ftp`, etc.) = `false`.
- Aceptación: pruebas con reloj falso e `IRepositorio` falso que falla en `Aplicar`. Cubren: validación de título (vacío, 200, 201), contenido y `Url` (límites) y tipo inválido; `Url` ignorada y conservada al cambiar de tipo; `MarcarCompletado` (solo `Tarea`, fecha fija al primer marcado, `false` la borra); `UltimaInteraccionUtc` del proyecto correcto en `Crear`, `Editar`, `MarcarCompletado` y `ConvertirNota`, y sin cambio en `Archivar`/`Restaurar`; `Listar` y `Buscar` con y sin archivados, incluido un proyecto archivado; búsqueda sin tildes ni mayúsculas, en título, contenido y `Url`, `proyectoId` concreto y `null`, y texto vacío; conversión feliz (título de la primera línea no vacía, truncado a 200, una sola `Aplicar`, nota archivada con `ConvertidaEnId`), doble conversión (`ValidacionFallida`), nota archivada, nota vacía y proyecto archivado o inexistente; `EsUrlAbrible` con casos válidos e inválidos; `NoEncontrado` y `TransicionInvalida` sin llamar a `Aplicar`; `FalloEscritura` deja `Datos` intactos; copias. `build` y `dotnet test` pasan.

**T11. Relaciones `[LOGICA]`**
- Archivos: `scripts/dominio/ServicioPensamientos.cs` (solo sustituir los tres marcadores de T10; no cambiar el resto del archivo), `tests/Cantask.Tests/ServicioRelacionesTests.cs` (archivo nuevo, con su propio repositorio falso). `[SUPUESTO]`
- Acción: implementar `AgregarRelacion`, `ListarRelaciones` y `QuitarRelacion` según 4.2 y 4.8, sin cambiar firmas ni otros métodos. `[SUPUESTO]` Reglas de esta tarea:
  1. Mismas pautas que el resto de servicios: validar ANTES de `Aplicar`; errores sin llamar a `Aplicar`; solo se muta la copia recibida; una sola `Aplicar` por escritura; lecturas y `Valor` devueltos son copias.
  2. `AgregarRelacion` valida en este orden: `tipo` fuera de `TipoRelacion` = `ValidacionFallida`; origen o destino inexistente = `NoEncontrado`; origen igual a destino = `ValidacionFallida`; proyectos distintos = `ValidacionFallida`; origen o destino archivado (propio, o por estar su proyecto archivado) = `TransicionInvalida`; relación duplicada = `Duplicado`.
  3. Duplicado: misma terna (origen, destino, tipo). En `Vinculo`, (A, B) y (B, A) son duplicados. En `Precede`, (A, B) y (B, A) NO son duplicados (los ciclos están permitidos). Tipos distintos entre los mismos extremos no son duplicados.
  4. Éxito: `Id` nuevo, `CreadaEnUtc = AhoraUtc`; `Valor` es una copia. En la misma `Aplicar` fija `UltimaInteraccionUtc = AhoraUtc` del proyecto de ambos pensamientos. No cambia `ModificadoEnUtc` de los pensamientos.
  5. `ListarRelaciones(pensamientoId)`: devuelve una `VistaRelacion` por cada relación donde el pensamiento es origen (`Saliente`) o destino (`Entrante`); `OtroId` y `OtroTitulo` son los del otro extremo; `OtroArchivado` es `true` si el otro pensamiento está archivado o su proyecto lo está. Pensamiento inexistente = lista vacía. Se muestran aunque el propio pensamiento esté archivado. Una relación cuyo otro extremo no exista se omite. Orden por `CreadaEnUtc` ascendente. `Relacion` es una copia.
  6. `QuitarRelacion(relacionId)`: `NoEncontrado` si no existe; si existe, la elimina físicamente (única eliminación física de la v1) en una sola `Aplicar`, también cuando un extremo esté archivado. No modifica pensamientos ni `UltimaInteraccionUtc`.
  7. Archivar o restaurar pensamientos no toca relaciones (ya cubierto en T10; no repetir).
- Aceptación: pruebas con reloj falso e `IRepositorio` falso que falla en `Aplicar`. Cubren: autorrelación; duplicado exacto; duplicado inverso en `Vinculo`; `Precede` inverso permitido; mismos extremos con tipos distintos permitidos; proyectos distintos; origen o destino inexistente; extremo archivado (propio y por proyecto archivado) en `AgregarRelacion`; `UltimaInteraccionUtc` del proyecto fijada en `AgregarRelacion` y sin cambio en `QuitarRelacion`; `ListarRelaciones` con salientes, entrantes, `OtroTitulo`, `OtroArchivado` (pensamiento y proyecto archivados), pensamiento inexistente y pensamiento propio archivado; `QuitarRelacion` feliz (solo desaparece esa relación, pensamientos intactos), inexistente y con extremo archivado; `FalloEscritura` deja `Datos` intactos (comparar serialización JSON) en `AgregarRelacion` y `QuitarRelacion`; errores sin llamar a `Aplicar`; copias. `build` y `dotnet test` pasan.

**T12. Servicio de cronómetro `[LOGICA]`**
- Archivos: `ServicioCronometro.cs`.
- Acción: 4.3 completo (categorías, estados, latido, recuperación).
- Aceptación: pruebas de cada fila de la tabla, transiciones inválidas, intervalo largo con cada opción de recuperación y reloj atrasado con `IReloj` falso.

**T13. Servicio de historial `[LOGICA]`**
- Archivos: `ServicioHistorial.cs`.
- Acción: listar, corregir, anular y totalizar (4.3).
- Aceptación: pruebas de cruce de medianoche, semana, mes, solapamiento e intervalos contiguos.

**T14. Servicio de gastos `[LOGICA]`**
- Archivos: `ServicioGastos.cs`.
- Acción: 4.4.
- Aceptación: pruebas con `123,45`, `0`, `-1`, `1.234`, fecha pasada, futura y anulación.

**T15. Ensamblado `[LOGICA]`**
- Archivos: `FabricaServicios.cs`.
- Acción: `Crear(IRepositorio, IReloj)` con todas las implementaciones.
- Aceptación: prueba de integración con `RepositorioMemoria`: crear proyecto, nota, convertirla, relacionar, cronometrar y registrar un gasto.

**T16. Verificación final `[LOGICA]`**
- Archivos: `README.md`.
- Acción: documentar ejecución, pruebas, ubicación de datos y restauración.
- Aceptación: pruebas en verde. Manual (con la UI integrada): crear proyecto, nota, convertirla, relacionar, cronometrar, registrar gasto, reiniciar y confirmar que todo persiste.

### Bloque frontend

Cada tarea `[UI]` consume solo las interfaces de 4.8 (sin `IRepositorio`). La UI valida lo mínimo y muestra el `Mensaje` de cada `Resultado` fallido según 4.6.

**T05U. Arranque y navegación `[UI]`**
- Archivos: `Main.cs/.tscn`, `Login.cs`, `MenuProyectos.cs/.tscn`, `project.godot` si hace falta.
- Acción: `Main` adquiere `BloqueoInstancia`, crea `RepositorioJson` (ruta con `ProjectSettings.GlobalizePath`), llama `Cargar()` y trata `ResultadoCarga` según 4.6, crea el `ContenedorServicios` con `FabricaServicios` y lo entrega a cada pantalla con `Inicializar(...)`. Flujo Login, Menú, Escritorio y regreso. Protege el movimiento al monitor 1 (solo Debug) con `DisplayServer.GetScreenCount() > 1`. Elimina la salida de datos falsos al arrancar (`Sesion.cs` es de lógica: pídelo).
- Aceptación: manual: recorrer el flujo; la segunda instancia avisa y se cierra.

**T06U. Menú de proyectos `[UI]`**
- Archivos: `MenuProyectos.cs/.tscn`.
- Acción: listar, crear, abrir, archivar, restaurar, cambiar etapa e indicador (`Activo`/`Aletargado`) con `IServicioProyectos`.
- Aceptación: manual: un proyecto creado sigue tras reiniciar.

**T07U. Escritorio y ventanas `[UI]`**
- Archivos: `Escritorio.cs/.tscn`, `VentanaFlotante.cs`, `NivelVentana.cs`, `BarraSuperior.cs/.tscn`, `PanelLateral.cs`.
- Acción: reglas de ventanas de 4.7 (una por tipo, botones deshabilitados si la ventana no existe), tema y geometría con `IServicioEstado`; desconectar `PanelLateral` y "nodo" de la UI.
- Aceptación: manual: mover, reiniciar y recuperar posición; reducir la app sin perder ninguna barra de título.

**T08U. Avatar `[UI]`**
- Archivos: `recursos/sprites/avatar/`, `AvatarSprite.cs/.tscn`, `DefinicionMascota.cs`.
- Acción: verificar que `Sprites/SpriteProyecto.png` y `Sprites/SpriteClick.png` existen y son de un solo cuadro (si no, detente); copiarlos e integrarlos en menú y escritorio. `DefinicionMascota.cs` vive en `modelos/` (lógica): pide a lógica eliminarla cuando nadie la use. Abrir el editor de Godot una vez para importar los PNG.
- Aceptación: manual: ambos lugares, clic cambia el sprite; renombrar un PNG no rompe la app.

**T09U. Ventana de notas `[UI]`**
- Archivos: `scripts/ventanas/`, `ui/ventanas/VentanaNotas.tscn`. No modifiques `Nota.cs` ni `Nota.tscn`.
- Acción: lista y editor con `IServicioNotas`; guardar al perder foco, tras 1 s sin teclear y al cerrar.
- Aceptación: manual: escribir, cerrar la app y recuperar el texto.

**T10U. Ventana de pensamientos y búsqueda `[UI]`**
- Archivos: `VentanaPensamientos`, `Escritorio.cs`, `BarraSuperior.cs`.
- Acción: crear, editar, archivar, convertir nota, buscar; conectar el botón de búsqueda y `Ctrl+F`; abrir `Url` con `OS.ShellOpen` solo si `EsUrlAbrible`.
- Aceptación: manual: convertir una nota y encontrarla.

**T11U. Relaciones en la UI `[UI]`**
- Archivos: `VentanaPensamientos`.
- Acción: agregar, listar (entrantes y salientes, antes/después) y quitar con confirmación.
- Aceptación: manual: relacionar dos pensamientos y ver el extremo archivado marcado.

**T12U. Cronómetro en la UI `[UI]`**
- Archivos: `VentanaCronometro`, `BarraSuperior.cs`, `RelojWidget.cs/.tscn`, `Escritorio.cs`.
- Acción: `Timer` de 1 s para `ObtenerSituacion()`, `Timer` de 60 s y cierre para `RegistrarLatido()`; diálogo de intervalo largo con `DetectarIntervaloLargo`; aviso de reloj atrasado.
- Aceptación: manual: cerrar 2 min y comprobar que se cuentan; cerrar una ventana no detiene el cronómetro.

**T13U. Historial en la UI `[UI]`**
- Archivos: `VentanaHistorial`.
- Acción: listar por periodo, corregir, anular y mostrar totales.
- Aceptación: manual: editar un intervalo y ver el total actualizado.

**T14U. Gastos en la UI `[UI]`**
- Archivos: `VentanaGastos`.
- Acción: alta, edición, anulación con confirmación y totales por periodo; importe con `FormatoDinero`.
- Aceptación: manual: registrar `123,45` y ver `$123.45`.

**T15U. Respaldo y errores visibles `[UI]`**
- Archivos: `MenuProyectos`, `Main.cs`.
- Acción: botón Exportar (`IRepositorio.Exportar` desde `Main`, única excepción a la regla de no usar el repositorio) y mensajes de 4.6.
- Aceptación: manual: el archivo exportado, puesto como archivo principal, recupera los datos.
