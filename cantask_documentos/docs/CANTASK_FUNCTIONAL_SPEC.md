# CANTASK — ESPECIFICACIÓN FUNCIONAL MAESTRA

**Versión:** 0.1  

**Estado:** Borrador de consolidación  

**Relación:** Complementa `CANTASK_VISION.md`. No sustituye ningún borrador histórico.


> **Revisión 2026-12-16.** Inventario completo de funciones. CanTime (Parte II) es un módulo de Cantask, no una aplicación aparte. Qué se implementa lo define `../CANTASK_SPEC_V1.md`; ante una contradicción, manda ese archivo.

## 1. Propósito

Este documento reúne las funciones conocidas de Cantask, incluidos los comportamientos de los primeros prototipos, las funciones incompletas, las funciones no implementadas y las ampliaciones posteriores.

Su objetivo es mantener una referencia funcional única antes de seleccionar una arquitectura o comenzar la implementación.

### Estados documentales

- **Visión confirmada:** forma parte de la dirección acordada del producto.
- **Prevista:** función que se contempla desarrollar, pero cuyo alcance puede requerir definición.
- **Histórica:** comportamiento descrito como implementado o probado en una versión anterior; no implica que exista en la nueva aplicación.
- **Incubadora:** posibilidad futura que todavía no constituye un compromiso.
- **Pendiente de decisión:** hay contradicciones o faltan decisiones del usuario.

Estos estados describen el conocimiento disponible, no el progreso de implementación actual.

## 2. Entorno principal y navegación

**Flujo v1:** `Login -> Menú de proyectos -> Escritorio` con ventanas flotantes. El avatar (sprites PNG) se muestra junto a cada proyecto en el menú y en la esquina inferior derecha del escritorio.

### 2.1. Pantalla inicial

Cantask tendrá una pantalla inicial concebida como un pequeño escritorio digital.

Debe incluir:

- Un minimenu con pequeños apartados que representen proyectos.
- Un avatar junto a cada proyecto (sprites PNG en la v1; 3D en el futuro).
- Acceso al espacio de trabajo de cada proyecto.
- Una interfaz minimalista, personalizable y visualmente cálida.
- Herramientas accesibles cuando se necesiten, sin saturar permanentemente la pantalla.

El minimenu amplía el concepto histórico del escritorio vacío y su barra superior. La distribución definitiva queda pendiente de diseño.

### 2.2. Espacio de trabajo

El usuario podrá acceder a las herramientas de Cantask desde un espacio de trabajo personal.

El diseño histórico contempla ventanas flotantes que pueden abrirse, cerrarse, moverse y superponerse.

Requisitos históricos de las ventanas:

- Abrirse centradas inicialmente o recuperar su posición anterior.
- Arrastrarse desde la cabecera.
- Llevarse al frente al recibir el foco.
- Cerrarse mediante un control visible.
- Recordar la posición de cada tipo de ventana.
- Permitir redimensionamiento, deseable pero no imprescindible en el borrador original.

Las ventanas originales presentaron problemas de arrastre, centrado, persistencia de posición y orden de superposición. Esos problemas deben considerarse antecedentes, no comportamientos aceptables de la nueva versión.

### 2.3. Barra superior

El diseño histórico contempla accesos a Proyectos, Búsqueda, Historial, Notas, Estadísticas y Ayuda, además de un reloj y un control para cambiar entre temas claro y oscuro.

La distribución final deberá integrarse con el minimenu sin duplicar innecesariamente la navegación.

### 2.4. Temas y personalización

El tema claro/oscuro debe afectar coherentemente a la interfaz y recordar la preferencia del usuario.

La personalización de temas por proyecto está contemplada como ampliación futura.

## 3. Proyectos

### 3.1. Gestión

El usuario podrá crear, consultar, editar, abrir, archivar y recuperar proyectos.

La acción normal es archivar, que conserva el proyecto y su contenido. La eliminación en cascada del borrador histórico no se implementa en la v1.

Cada proyecto deberá tener identidad propia y conservar su contexto a través del tiempo.

### 3.2. Contenido y contexto

Un proyecto puede reunir:

- Pensamientos y relaciones.
- Recursos y referencias.
- Historial de actividad.
- Contexto de trabajo.
- Fases o etapas, si están habilitadas.
- Estado de evolución.
- Preferencias visuales o de comportamiento, cuando se definan.

No necesita tareas, fechas límite ni un estado de finalización para seguir existiendo.

### 3.3. Ciclo vital

La visión contempla los estados simbólicos Germinando, Creciendo, Floreciendo e Hibernando. Archivado es una marca aparte, no una etapa.

No constituyen una secuencia obligatoria. El proyecto puede reactivarse después de un periodo de reposo y atravesar distintas etapas varias veces.

El borrador histórico contempla además los estados visuales Inerte, Normal, Activo y Trascendente, calculados a partir de vitalidad.

Debe decidirse si estos dos sistemas coexistirán, si serán configurables o si uno reemplazará al otro. No deben fusionarse automáticamente.

### 3.4. Vitalidad, actividad y crecimiento

**v1:** no hay vitalidad numérica. Solo un indicador informativo Activo/Aletargado, que no bloquea ni notifica.

El modelo histórico contempla tres indicadores:

- **Vitalidad:** suma de la relevancia calculada de los nodos del proyecto.
- **Actividad:** indicador basado en la frecuencia de uso de sus nodos.
- **Crecimiento:** número de nodos activos.

Estos indicadores son históricos y requieren revisión. No deben utilizarse para afirmar que un proyecto es valioso, productivo o exitoso.

### 3.5. Recordatorio suave

El borrador original contempla mostrar un símbolo de sueño y un mensaje opcional cuando un proyecto lleva más de tres días sin interacción.

No contempla notificaciones push ni alarmas.

Su inclusión definitiva queda pendiente de decisión debido a la filosofía posterior de evitar presión por inactividad.

## 4. Pensamientos y nodos

### 4.1. Reglas generales

El pensamiento es la unidad fundamental de contenido.

Debe poder crearse sin una clasificación exhaustiva ni relaciones obligatorias. Debe conservar identidad propia, permitir edición y mantener su existencia independientemente de la posición que ocupe en una vista.

El usuario debe poder crear, consultar, editar, relacionar, archivar y, cuando lo decida expresamente, eliminar pensamientos.

Las modificaciones de contenido no deben confundirse automáticamente con la creación de un pensamiento nuevo. El versionado completo pertenece a la memoria avanzada prevista.

### 4.2. Tipos históricos de nodo

**Task**

- Representa una tarea que puede marcarse como completada.
- El borrador contempla prioridad manual de 0 a 5.
- Históricamente, su relevancia decae rápidamente.

**Idea**

- Representa una idea que no se completa como una tarea.
- El borrador contempla prioridad manual.
- Históricamente, su relevancia decae más lentamente que la de una tarea.

**Question**

- Representa una pregunta abierta.
- Al activarla, puede sugerir un subnodo titulado «Respuesta tentativa».
- Contempla dos ramas de consecuencias: «Si hago esto…» y «Si no lo hago…».
- Históricamente, su relevancia decae rápidamente si no se responde.

**Resource**

- Representa un recurso o referencia.
- Puede incluir una URL.
- El diseño original contempla abrir el contenido web en un visor embebido o modal.
- Históricamente, admite prioridad manual y decaimiento normal de relevancia.

**Concept**

- Representa un concepto estructural.
- Históricamente, no admite prioridad manual ni decaimiento de relevancia.

Estos tipos proceden del borrador funcional original. Se conservarán en el inventario, pero su condición obligatoria, su relación con otros tipos de pensamiento y sus reglas definitivas deben revisarse.

### 4.3. Jerarquía

El sistema original contempla relaciones padre-hijo y subnodos.

La jerarquía debe ser flexible, no un árbol rígido que impida otras conexiones.

La nueva especificación conceptual también contempla relaciones semánticas entre pensamientos, como relacionar, contradecir, desarrollar, explicar, ejemplificar, inspirar o revisar.

Debe distinguirse entre:

- Jerarquía estructural.
- Relación semántica.
- Asociación contextual.

No deben tratarse como equivalentes.

### 4.4. Edición y orden

El borrador histórico contempla:

- Edición del título mediante doble clic directamente en la vista de árbol.
- Reordenamiento manual mediante controles arriba/abajo.
- Posible incorporación de arrastrar y soltar.
- Persistencia del orden.
- Plantillas automáticas al crear determinados nodos.

Las plantillas deben facilitar la captura, sin obligar a completar campos irrelevantes.

### 4.5. Estados

La visión posterior contempla estados como Activo, Aletargado y Archivado.

El estado debe distinguirse del tipo de pensamiento, de su importancia y de su antigüedad. La inactividad no debe provocar archivo ni eliminación automáticos.

Las reglas definitivas de transición entre estados quedan pendientes.

## 5. Relevancia y decaimiento

**v1:** no hay puntuación ni decaimiento. Todo lo que sigue es idea futura.

### 5.1. Modelo histórico

El borrador original define:

- Una prioridad manual de 0 a 5 para ciertos tipos.
- Un `RelevanceScore` inicial de 1.0.
- Decaimiento de relevancia según el tipo y el tiempo sin interacción.
- Actualización de relevancia al visitar o editar un nodo.
- Uso de la relevancia para vitalidad, foco actual y Serendipia.

Los valores concretos de decaimiento se describieron como ejemplos, no como una fórmula definitiva.

### 5.2. Decisión pendiente

Este modelo entra en tensión con la regla posterior de conservar pensamientos sin equiparar antigüedad con pérdida de valor.

Antes de implementarlo se deberá decidir:

- Si el decaimiento seguirá existiendo.
- Si la relevancia será una señal exploratoria y no una medida de valor.
- Si se separarán relevancia, actividad, prioridad manual y estado.
- Si el usuario podrá ajustar o desactivar el cálculo.
- Si el Jardín dependerá de esta métrica o empleará otro criterio.

No debe asumirse una fórmula definitiva mientras esta decisión permanezca abierta.

## 6. Relaciones y exploración

### 6.1. Relaciones explícitas

Los pensamientos podrán relacionarse sin exigir una jerarquía padre-hijo.

Las relaciones pueden representar asociaciones, contradicciones, desarrollos, explicaciones, ejemplos, inspiración, pertenencia o sustitución conceptual.

El sistema no debe asumir que una conexión implica verdad, aprobación o equivalencia.

### 6.2. Serendipia

Función histórica descrita como implementada.

Cuando el usuario consulta un nodo, el sistema busca otros pensamientos que compartan palabras clave significativas, excluyendo palabras comunes.

El alcance histórico permite buscar en el mismo proyecto o en todos los proyectos.

El resultado aparece en una tarjeta con acceso al nodo coincidente y una acción para navegar hasta él.

La implementación original describe coincidencias léxicas. No debe confundirse con el Eco del pensamiento, que busca similitud semántica.

### 6.3. Eco del pensamiento

Función prevista que sugiere pensamientos relacionados mientras el usuario escribe.

Su propósito es descubrir conexiones, evitar duplicaciones innecesarias y facilitar la continuidad intelectual.

La versión avanzada contempla similitud semántica, potencialmente mediante IA. El mecanismo exacto, los requisitos de privacidad y la necesidad de modelos locales están pendientes.

Las sugerencias no deben crear relaciones confirmadas sin consentimiento.

### 6.4. Canvas visual

La visión contempla un lienzo interactivo donde los pensamientos se representan como nodos y las relaciones como conexiones.

Debe permitir explorar el mapa, mover visualmente los nodos y reconocer relaciones.

La posición visual no debe definir la identidad del pensamiento ni alterar su contenido.

El Canvas fue identificado como función no implementada en el borrador histórico.

### 6.5. Vistas alternativas

Se contemplan vistas de lista, árbol, grafo y línea temporal.

Estas vistas deben ofrecer formas diferentes de explorar los mismos datos sin crear copias independientes que pierdan coherencia.

Las vistas adicionales y sus reglas de navegación quedan sujetas al roadmap.

## 7. Historial, memoria y recuperación

### 7.1. Registro fósil

Función histórica descrita como implementada.

- Conserva un historial de los últimos 50 nodos visitados.
- Presenta entradas navegables.
- Permite regresar directamente a un nodo.
- Permite limpiar el historial.

Debe distinguirse el historial de navegación del historial de cambios de contenido.

### 7.2. Historia viva

Sistema previsto para registrar acontecimientos relevantes del proyecto y ayudar a reconstruir su evolución.

Su alcance puede incluir creación, edición, archivo, cambios de estado y relaciones, según las reglas que se definan.

### 7.3. Memoria profunda y versionado

Ampliación prevista para conservar versiones de pensamientos y recuperar estados anteriores.

Debe permitir comprender la evolución de una idea sin confundir una versión anterior con el contenido actual.

Los mecanismos de comparación, restauración y conservación quedan pendientes de especificación.

### 7.4. Continuidad del espacio de trabajo

La visión contempla recuperar el contexto visual al regresar a un proyecto, incluida la disposición de ventanas, el zoom y la selección.

También se contempla recordar el contexto de trabajo para reducir el esfuerzo necesario para retomar un proceso.

Debe definirse qué información se conserva y cómo puede revisarla o restablecerla el usuario.

## 8. Búsqueda y recursos

### 8.1. Búsqueda global

Función histórica descrita como implementada.

Debe permitir filtrar pensamientos por contenido, descripción y URL, actualizando los resultados mientras el usuario escribe.

Al seleccionar un resultado, debe abrir el pensamiento correspondiente.

La búsqueda futura podrá ampliar sus criterios, pero no debe depender de IA para ofrecer su función básica.

### 8.2. Recursos y contenido enriquecido

El modelo general contempla texto, imágenes, enlaces y otros materiales asociados a pensamientos.

El borrador histórico incluye un visor web para recursos con URL.

Audio, modelos 3D y otros formatos aparecen como posibilidades de expansión, sin constituir todos ellos requisitos de la primera versión.

### 8.3. Biblioteca e Inspector

La Biblioteca permitirá localizar y explorar pensamientos y recursos, con filtros cuando estén definidos.

El Inspector permitirá consultar y editar los detalles del pensamiento seleccionado.

Su alcance inicial debe definirse junto con el MVP.

## 9. Herramientas auxiliares

### 9.1. Notas personales

Función histórica descrita como implementada.

Bloc de notas con persistencia local. Una nota puede no tener proyecto y puede convertirse en pensamiento.

No debe asumirse que sus contenidos están vinculados a pensamientos o a un proyecto específico.

### 9.2. Diario

Herramienta contemplada para registrar reflexiones libres dentro del entorno creativo.

Su relación con los pensamientos, el historial y la cronología del proyecto queda pendiente.

### 9.3. Estadísticas

Función histórica descrita como implementada.

El diseño original muestra:

- Total de proyectos.
- Total de nodos.
- Proyecto más activo según la actividad registrada.
- Vitalidad media de los proyectos.

La inclusión definitiva y la presentación de estos indicadores deben revisarse para evitar que se conviertan en métricas de productividad o valor personal.

### 9.4. Ayuda

Función histórica descrita como implementada.

Ventana explicativa que enseña a utilizar las funciones de Cantask.

### 9.5. Galería y entidades creativas

La Galería se contempla como espacio para explorar recursos y materiales.

Las entidades creativas pueden representar elementos de proyectos, como personajes, escenarios u objetos de un proceso artístico.

Ambas funciones son ampliaciones cuyo alcance debe concretarse.

## 10. Terminal integrada

Función contemplada en el borrador original, no implementada en aquella versión.

La terminal permitirá ejecutar comandos textuales dentro de Cantask.

Comandos propuestos:

- `/nodes`: listar nodos.
- `/projects`: listar proyectos.
- `/open [id]`: abrir un nodo o proyecto.
- `/create [tipo] [contenido]`: crear un nodo.
- `/delete [id]`: eliminar un elemento.
- `/search [texto]`: buscar contenido.

Se deberán definir la validación de argumentos, los mensajes de error, la confirmación de operaciones destructivas y las reglas de identificación.

La terminal interna no se considerará automáticamente una consola del sistema operativo. La ejecución de comandos externos constituye una decisión separada, con implicaciones de seguridad.

## 11. Seguimiento automático de aplicaciones

Función perteneciente a la visión ampliada.

El sistema detectará la aplicación enfocada y registrará el tiempo asociado a su uso.

Posibles capacidades:

- Registrar sesiones de uso por aplicación.
- Consultar registros por periodo.
- Asociar aplicaciones con proyectos o contextos.
- Corregir o excluir registros.
- Pausar o desactivar el seguimiento.
- Recuperar información contextual al regresar a un proyecto.
- Utilizar el contexto como señal opcional para el avatar.

Aplicación enfocada no equivale a atención, intención ni productividad.

El alcance exacto, el nivel de detalle registrado, los controles de privacidad y las asociaciones automáticas deben definirse antes de implementarlo.

## 12. Avatar 3D y comportamiento expresivo

Función perteneciente a la visión ampliada.

El avatar debe tener presencia visual, personalidad y comportamientos expresivos.

Se contemplan:

- Movimientos y animaciones.
- Expresiones o estados visuales.
- Adaptación al proyecto o contexto activo.
- Posible participación en actividades creativas.
- Comportamiento básico sin IA.
- Posible integración futura con asistencia inteligente.

Es un personaje único que se adapta al proyecto activo. En la v1 se usan sprites PNG creados por el responsable del proyecto.

La integración de un motor 3D, la tecnología elegida y los requisitos de rendimiento se decidirán durante el diseño técnico.

## 13. Funciones complementarias pendientes

### 13.1. Atajos de teclado

Propuestos en el borrador original:

- `Ctrl+N`: nuevo nodo.
- `Ctrl+E`: editar nodo actual.
- `Ctrl+F`: abrir búsqueda.
- `Ctrl+S`: guardar.
- `Esc`: cerrar ventana o modal.

Deben revisarse los conflictos con atajos del sistema y la aplicación elegida.

### 13.2. Importación y exportación

Importar y exportar proyectos y nodos mediante JSON.

Debe definirse la validación de datos, el tratamiento de identificadores, las versiones del formato y el comportamiento cuando existen conflictos o archivos inválidos.

El formato JSON es una propuesta histórica, no una decisión definitiva sobre el almacenamiento interno.

### 13.3. Mutación de tipos

Función pendiente en el borrador original.

El sistema puede sugerir un cambio de tipo cuando un pensamiento evoluciona; por ejemplo, una idea que se vuelve práctica o una pregunta con respuestas consolidadas.

La mutación debe ser una sugerencia revisable. No debe modificar silenciosamente el tipo ni destruir atributos incompatibles.

### 13.4. Jardín de nodos olvidados

Función pendiente en el borrador original.

La propuesta histórica identifica nodos con `RelevanceScore` inferior a 0.2.

El usuario podría:

- «Regarlos»: aumentar manualmente su relevancia.
- «Compostarlos»: archivarlos.

El umbral y la dependencia del sistema de decaimiento quedan pendientes. El Jardín no debe declarar que una idea carece de valor por llevar tiempo sin actividad.

### 13.5. Música ambiental

Función pendiente en el borrador original.

La música podría adaptarse al estado del proyecto o a preferencias asignadas por el usuario.

Se contempla poder personalizar sonidos por proyecto o tipo de nodo.

Deben definirse los controles de reproducción, silencio y comportamiento predeterminado.

### 13.6. Logros personales

Función pendiente en el borrador original.

La propuesta incluye celebraciones opcionales por hitos, como crear el primer nodo o recuperar un proyecto.

Su compatibilidad con la filosofía posterior queda pendiente. No deben introducir rachas, penalizaciones, presión ni obligación de mantener actividad.

## 14. Estados y archivo

El sistema debe distinguir el estado de un pensamiento de su tipo y de sus relaciones.

La visión contempla Activo, Aletargado y Archivado. El borrador original también utiliza `Archived` como resultado de compostar un nodo.

Reglas generales:

- La inactividad no debe eliminar pensamientos.
- Archivar no equivale a borrar.
- La recuperación debe conservar identidad y relaciones.
- La eliminación deliberada debe distinguirse de archivar.
- Los cambios automáticos de estado requieren reglas explícitas y control del usuario.

Los estados definitivos y sus transiciones quedan pendientes.

## 15. Funciones de expansión

Se conservan como posibilidades futuras:

- IA colaboradora y asistencia contextual.
- Modelos locales.
- Sincronización entre dispositivos.
- Colaboración en tiempo real.
- Plantillas y dominios inteligentes.
- Exportación a formatos adicionales como Markdown, HTML u OPML.
- Temas visuales por proyecto.
- Entidades creativas especializadas.
- Vistas cronológicas y alternativas.
- Integraciones y contextos de trabajo ampliados.

Estas funciones no deben convertirse automáticamente en requisitos de la primera versión.

## 16. Exclusiones y límites

Cantask no debe tener como estructura central:

- Fechas límite y urgencias obligatorias.
- Rachas, puntos y recompensas de productividad.
- Penalizaciones por inactividad.
- Kanban y dashboards de eficiencia como modelo dominante.
- Automatizaciones que alteren pensamientos sin consentimiento.
- IA obligatoria.
- Seguimiento invasivo o interpretación de actividad como medida de atención.

Las tareas opcionales, las estadísticas descriptivas y otras funciones históricas no quedan eliminadas por defecto: deberán revisarse explícitamente frente a estos límites.

## 17. Dependencias funcionales

Relaciones importantes entre funciones:

- Los proyectos agrupan pensamientos y proporcionan contexto.
- Los pensamientos pueden existir sin relaciones.
- Las relaciones deben conservarse independientemente de la vista.
- La Serendipia puede funcionar con coincidencias léxicas sin IA.
- El Eco del pensamiento requiere un mecanismo adicional de similitud semántica.
- El Jardín histórico depende del modelo de relevancia, cuya continuidad está por decidir.
- La vitalidad histórica depende de la relevancia de los nodos.
- El seguimiento de aplicaciones puede alimentar el contexto, pero no debe determinar por sí solo el estado del proyecto.
- El avatar puede expresar el contexto sin necesitar IA.
- La continuidad del espacio de trabajo depende de guardar y recuperar el estado visual.
- El versionado amplía la conservación, pero no sustituye el guardado normal.
- La terminal debe respetar las mismas reglas de validación y conservación que la interfaz gráfica.

## 18. Decisiones que deben resolverse antes de cerrar la especificación

**Revisión 2026-12-16:** varias ya tienen resolución para la v1; consulta `CANTASK_DECISIONS.md`.

1. ¿Se conserva el decaimiento de relevancia y con qué finalidad?

2. ¿Las tareas y prioridades manuales permanecen como tipos opcionales?

3. ¿Cómo coexistirán los indicadores históricos y el ciclo vital simbólico?

4. ¿Se mantienen estadísticas y recordatorios suaves?

5. ¿Se incorporan logros opcionales sin gamificación?

6. ¿Qué estados definitivos tendrán los pensamientos?

7. ¿Puede un pensamiento pertenecer a varios proyectos?

8. ¿Qué relaciones serán tipos explícitos y cuáles asociaciones libres?

9. ¿El avatar será único y adaptable o existirá una identidad por proyecto?

10. ¿Qué nivel de detalle tendrá el seguimiento de aplicaciones?
11. ¿Qué funciones son indispensables para el MVP?
12. ¿Qué alcance tendrá la terminal más allá de los comandos internos?
13. ¿Qué reglas de eliminación, restauración y exportación protegerán los datos?
14. ¿Qué herramientas deben estar disponibles desde la primera versión?

## 19. Criterio de integridad

Cada función histórica identificada debe permanecer en este documento o en una referencia explícita a otro documento del proyecto.

Ninguna función debe darse por eliminada únicamente porque no se haya implementado, porque aparezca en un borrador antiguo o porque contradiga una decisión posterior.

Los cambios deberán documentar qué se modifica, por qué y qué requisitos relacionados resultan afectados.



# PARTE II — CANTIME: TIEMPO, CATEGORÍAS Y GASTOS

**v1:** ventanas de cronómetro, historial y gastos dentro del escritorio. Sin modo compacto independiente, gráficos, Telegram ni detección de aplicaciones.

## 20. Integración funcional de CanTime

### 20.1. Propósito

CanTime nació dentro de Cantask y es un módulo de la misma aplicación. Reúne las capacidades de gestión del tiempo desarrolladas o contempladas.

La integración busca reunir en un mismo entorno la gestión de pensamientos y proyectos, el registro de actividades, la consulta de duraciones, el historial temporal, las estadísticas y el registro de gastos.

La incorporación de estas funciones no sustituye ni reduce las capacidades cognitivas, creativas y de continuidad descritas en el resto de la especificación de Cantask.

El subsistema temporal debe poder utilizarse sin obligar al usuario a gestionar pensamientos o proyectos. Del mismo modo, las funciones principales de Cantask deben continuar disponibles sin exigir el uso del cronómetro.

### 20.2. Principios de integración

- Conservar las funciones conocidas de CanTime.
- Integrar las funciones en Cantask sin duplicar innecesariamente la lógica de negocio.
- Permitir el registro manual de actividades y el control del tiempo.
- Mantener la continuidad del cronómetro al cambiar entre modos y secciones.
- Separar la actividad seleccionada, el tiempo transcurrido, el historial y las estadísticas.
- Permitir revisar y corregir los registros cuando sea necesario.
- Mantener los registros históricos sin alterarlos silenciosamente.
- Conservar las fechas y horas originales de los acontecimientos.
- Evitar que el seguimiento temporal se interprete automáticamente como una medida de productividad, atención o valor personal.
- Mantener la gestión de gastos como una función diferenciada del registro de tiempo.
- Permitir la interacción mediante la interfaz gráfica y, cuando corresponda, Telegram.
- Evitar que la incorporación de CanTime imponga un flujo obligatorio de trabajo.

La arquitectura técnica, el almacenamiento, la comunicación entre componentes y el alcance definitivo de la primera versión quedan pendientes de diseño.

## 21. Interfaz y modos de CanTime

### 21.1. Concepto general

CanTime contemplaba una interfaz con dos modos de visualización: uno compacto y otro ampliado.

Esta funcionalidad se conservará como parte del inventario de requisitos de Cantask.

Ambos modos deben representar el mismo estado temporal. Cambiar de modo no debe crear una sesión nueva, reiniciar el cronómetro, alterar los registros ni duplicar información.

### 21.2. Modo compacto

El modo compacto debe funcionar como una pequeña interfaz flotante, semejante a un mini reproductor.

Su objetivo es permitir consultar el tiempo y controlar la actividad actual sin ocupar demasiado espacio ni obligar al usuario a abrir toda la aplicación.

Debe contemplar:

- Mostrar la actividad seleccionada.
- Mostrar el tiempo transcurrido.
- Permitir cambiar de actividad.
- Permitir iniciar, pausar o finalizar el registro temporal según las reglas que se definan.
- Proporcionar acceso al modo ampliado.
- Mantener una presentación propia y adecuada al tamaño reducido.
- Evitar que la interfaz se convierta en una versión comprimida e ilegible del modo ampliado.

El diseño compacto debe desarrollarse como una experiencia específica, no como una simple reducción de tamaño de la interfaz grande.

### 21.3. Modo ampliado

El modo ampliado debe ofrecer el entorno principal de gestión temporal.

Se contemplan los siguientes apartados:

- Actividad.
- Historial.
- Gastos.
- Estadísticas.

La interfaz debe permitir acceder a estos apartados de forma independiente, sin mostrar necesariamente todas las herramientas al mismo tiempo.

El diseño original contempla una ventana o escritorio inicialmente vacío, con una barra para seleccionar el modo o actividad y consultar el tiempo.

Los apartados adicionales deben abrirse cuando el usuario los necesite, sin saturar permanentemente la pantalla.

### 21.4. Cambio entre modos

El cambio entre el modo compacto y el ampliado debe preservar:

- La actividad seleccionada.
- El estado del cronómetro.
- El tiempo transcurrido.
- La sesión temporal en curso.
- Los registros históricos existentes.
- Los datos introducidos en operaciones que ya se hayan confirmado.

La transición visual no debe equivaler a detener o reiniciar el registro.

La persistencia de la posición, el comportamiento de las ventanas y su integración con el escritorio principal de Cantask deberán coordinarse con los requisitos de las secciones 2.1 y 2.2.

### 21.5. Relación con el escritorio de Cantask

La interfaz temporal deberá integrarse con el minimenu, el avatar 3D y los espacios de trabajo de Cantask.

Queda pendiente determinar si el modo compacto será una ventana flotante independiente, un componente persistente del escritorio o ambas cosas.

Esta decisión no debe modificar el requisito funcional de conservar el estado temporal al cambiar de sección o modo.

## 22. Actividades y control del tiempo

### 22.1. Registro de actividades

CanTime contemplaba un sistema para seleccionar una actividad y registrar el tiempo asociado.

Se conservarán como categorías históricas conocidas:

- Trabajando.
- Transporte.
- Comiendo.
- Durmiendo.
- Descansando.
- Ocio.

Estas categorías forman parte del inventario funcional recuperado. Su condición de categorías obligatorias, su posibilidad de edición y la incorporación de categorías personalizadas quedan pendientes de decisión.

No deben confundirse con los tipos de pensamiento de Cantask ni con los estados del ciclo vital de un proyecto.

### 22.2. Selección de actividad

El usuario podrá seleccionar la actividad que desea registrar mediante la interfaz.

El sistema deberá identificar con claridad cuál es la actividad actual y qué tiempo está asociado a ella.

La selección de una actividad no debe modificar automáticamente los pensamientos, las relaciones ni el estado de un proyecto.

Las reglas exactas para cambiar de una actividad a otra, incluyendo si el cambio detiene el registro anterior o inicia automáticamente uno nuevo, deben definirse antes de la implementación.

### 22.3. Cronómetro

El subsistema debe disponer de un cronómetro que represente el tiempo transcurrido de la actividad actual.

Requisitos:

- Mostrar el tiempo transcurrido.
- Mantener su estado al cambiar de modo o apartado.
- Evitar reinicios accidentales al actualizar la interfaz.
- Conservar la sesión en curso ante el cierre o la reapertura de la interfaz, según las garantías de persistencia que se definan.
- Asociar el registro temporal a la actividad correspondiente.
- Permitir consultar posteriormente el intervalo registrado.
- Evitar registros duplicados causados por cambios de vista o reconexiones.

El tiempo debe calcularse a partir de las marcas temporales pertinentes, no depender exclusivamente de que la interfaz permanezca visible y actualice un contador.

El mecanismo técnico exacto de medición, recuperación y persistencia se decidirá durante el diseño de la arquitectura.

### 22.4. Inicio, pausa, reanudación y finalización

Las operaciones de control temporal deberán definirse de forma explícita.

Como mínimo, debe determinarse el comportamiento de:

- Iniciar una actividad.
- Cambiar a otra actividad.
- Pausar el registro.
- Reanudarlo.
- Finalizar una sesión.
- Recuperar una sesión que continúa abierta después de reiniciar la aplicación.

No se presupone que todos estos estados deban implementarse de una forma concreta sin resolver previamente las reglas de negocio.

Una pausa no debe confundirse con la finalización de una sesión. Una sesión finalizada no debe continuar acumulando tiempo.

### 22.5. Registro temporal y correcciones

Los registros deben permitir reconstruir el periodo al que corresponde una actividad.

Se contemplan como datos funcionales:

- Actividad registrada.
- Fecha y hora de inicio.
- Fecha y hora de finalización, cuando exista.
- Duración calculada.
- Estado del registro, cuando sea necesario para distinguir sesiones abiertas de finalizadas.

La posibilidad de editar, dividir, corregir o eliminar registros deberá definirse explícitamente.

Cuando se corrija un registro, el sistema debe evitar alterar otros intervalos de forma involuntaria. El historial y las estadísticas deberán reflejar los datos vigentes de forma coherente.

La política definitiva para conservar los cambios originales o un historial de correcciones queda pendiente.

## 23. Historial temporal

### 23.1. Propósito

El historial temporal permitirá consultar las actividades registradas durante distintos periodos.

Debe distinguirse del Registro fósil de Cantask, que conserva los últimos pensamientos visitados, y de la Historia viva, que registra acontecimientos relevantes de los proyectos.

Son historiales con propósitos diferentes y no deben fusionarse automáticamente.

### 23.2. Consultas por periodo

Se contempla consultar los registros por periodos como:

- Hoy.
- Ayer.
- Esta semana.
- Este mes.
- Otros intervalos que se definan.

La disponibilidad definitiva de filtros, agrupaciones y rangos personalizados queda pendiente de especificación.

### 23.3. Consulta de registros

El usuario debe poder revisar las actividades registradas y conocer sus duraciones.

El diseño deberá determinar cómo presentar los intervalos, las actividades y los totales, además de las operaciones disponibles para corregir registros.

La consulta histórica no debe modificar los registros originales por el mero hecho de abrirlos.

### 23.4. Continuidad histórica

Los registros temporales deben conservar sus fechas y horas originales.

Cuando se recuperen datos de una fuente externa, el momento en que se importan no debe sustituir automáticamente al momento al que realmente pertenecen.

Esta regla es especialmente importante para los registros recuperados desde Telegram y se desarrolla en la sección 25.

## 24. Gastos

### 24.1. Propósito

CanTime contemplaba un apartado independiente para registrar y consultar gastos.

Esta función se incorporará al inventario funcional de Cantask sin asumir que todo gasto debe vincularse obligatoriamente a una actividad, pensamiento o proyecto.

### 24.2. Registro de gastos

El registro histórico contemplaba los siguientes datos:

- Importe.
- Descripción.
- Fecha, incluyendo la posibilidad de indicar una fecha anterior.

La interfaz y el modelo de datos deberán conservar la posibilidad de registrar un gasto que ocurrió en el pasado, sin confundir la fecha del gasto con la fecha en que se introdujo en el sistema.

La moneda, las categorías, los métodos de pago, los adjuntos y otros campos adicionales quedan pendientes de definición.

### 24.3. Consulta y estadísticas de gastos

El apartado de gastos debe permitir consultar los registros introducidos.

El alcance de los filtros, los periodos, las agrupaciones y los totales deberá definirse durante la especificación detallada.

No se presupone que la función constituya un sistema contable completo ni un gestor financiero integral.

### 24.4. Relación con Cantask

Queda pendiente determinar si un gasto podrá asociarse a:

- Una actividad.
- Un proyecto.
- Un pensamiento.
- Ningún elemento adicional.

La relación con estos elementos deberá ser explícita y no debe imponerse como requisito para registrar un gasto.

La incorporación de gastos no sustituye las funciones de notas, recursos, pensamientos ni estadísticas ya descritas en el documento principal.

## 25. Integración con Telegram

### 25.1. Propósito

**Prioridad:** baja, posterior a la v1. Usará comandos de texto para registrar y consultar, con actualización periódica mientras esté activo.

CanTime contemplaba una interfaz de control mediante Telegram, con comandos y botones para consultar el estado, seleccionar actividades, revisar el historial y registrar gastos.

Esta capacidad se conserva como parte del inventario funcional que debe evaluarse para su integración en Cantask.

La integración con Telegram debe utilizar las mismas reglas de registro y consistencia que la interfaz gráfica, evitando mantener dos sistemas temporales independientes que produzcan resultados contradictorios.

### 25.2. Operaciones históricas

Se contemplaban las siguientes operaciones mediante comandos:

- `/estado`: consultar el estado actual.
- `/historial hoy`: consultar el historial del día.
- `/estadisticas hoy`: consultar las estadísticas del día.
- `/actividad`: consultar o seleccionar una actividad.
- `/gasto`: registrar un gasto.
- `/ayuda`: consultar las instrucciones de uso.

Estos comandos representan la interfaz histórica conocida. Su sintaxis definitiva, los argumentos aceptados y la estructura de las respuestas deberán confirmarse antes de implementarlos.

### 25.3. Botones y menús

La interfaz de Telegram también debe contemplar botones y menús para las operaciones principales.

El usuario no debe depender exclusivamente de recordar comandos textuales para consultar el estado o cambiar de actividad.

Los botones, los menús y los comandos deben ofrecer acceso coherente a las mismas operaciones, sin crear registros distintos según el método de interacción.

### 25.4. Relación con la aplicación principal

La lógica funcional de las operaciones de tiempo deberá ser compartida por la interfaz gráfica y Telegram, en la medida que permita la arquitectura elegida.

El objetivo es que ambas interfaces consulten y modifiquen un mismo estado coherente.

Históricamente, el bot se contemplaba funcionando mientras el proceso correspondiente de CanTime estaba activo. El comportamiento definitivo de la integración deberá aclarar cómo se gestiona la disponibilidad del proceso, la conexión con Telegram y la recuperación de operaciones pendientes.

No se debe asumir que Telegram continuará ejecutando la lógica de CanTime por sí solo cuando el proceso que la atiende esté apagado.

### 25.5. Recuperación de mensajes y marcas temporales

Se conserva como requisito a evaluar la recuperación de mensajes enviados mientras el bot o el proceso de CanTime no estaba disponible.

Cuando resulte técnicamente posible recuperar esos mensajes, el sistema deberá:

- Identificar los mensajes que no se procesaron.
- Recuperarlos sin tratarlos automáticamente como acontecimientos nuevos.
- Utilizar la marca temporal original del mensaje para reconstruir el momento pertinente.
- Evitar duplicar registros que ya se hayan procesado.
- Mantener la coherencia entre el historial, las estadísticas y el estado temporal.
- Distinguir la hora del acontecimiento de la hora de recuperación o procesamiento.

La recuperación no debe atribuir al momento de reactivación una actividad que, según la información original, ocurrió antes.

La reconstrucción de intervalos deberá respetar los datos disponibles. Si no existe información suficiente para conocer con precisión el inicio, el final o la duración de una actividad, el sistema no debe inventar esos valores.

El mecanismo concreto para recuperar mensajes, identificar operaciones ya procesadas y resolver posibles contradicciones queda pendiente de diseño técnico.

### 25.6. Consistencia y duplicados

Los comandos, botones, mensajes recuperados y operaciones de la interfaz gráfica deberán evitar producir varias veces el mismo efecto cuando una operación se reintente o se procese nuevamente.

El diseño deberá definir cómo identificar operaciones ya procesadas y cómo resolver mensajes repetidos o registros que se solapen.

Esta regla debe aplicarse tanto a los registros de tiempo como a los gastos.

## 26. Estadísticas temporales

### 26.1. Propósito

Además de las estadísticas generales de Cantask descritas en la sección 9.3, se conservará la función de consultar estadísticas derivadas de los registros de CanTime.

Las estadísticas temporales y las estadísticas cognitivas de Cantask tienen fuentes de datos diferentes. No deben combinarse en un único indicador sin una definición explícita.

### 26.2. Estadísticas por periodo

Se contempla consultar estadísticas de periodos como el día actual y otros intervalos que se definan.

Los resultados deberán derivarse de los registros temporales existentes, respetando sus fechas y duraciones.

La disponibilidad de totales por actividad, comparaciones entre periodos, gráficos y otros desgloses queda pendiente de especificación.

### 26.3. Criterios de interpretación

Las estadísticas deben describir los registros existentes, no inferir automáticamente productividad, atención, intención o éxito personal.

El tiempo registrado en una actividad no demuestra por sí solo que el usuario estuviera prestando atención ni que la actividad produjera un resultado determinado.

La ausencia de registros tampoco demuestra que una actividad no haya ocurrido.

Las estadísticas no deben introducir penalizaciones, rachas obligatorias ni juicios de valor sobre el usuario.

## 27. Relación entre tiempo, actividades, proyectos y pensamientos

### 27.1. Separación de conceptos

La integración de CanTime no debe confundir:

- Actividad temporal: aquello que el usuario selecciona para registrar.
- Intervalo temporal: periodo durante el cual se registra una actividad.
- Proyecto: contexto persistente que agrupa pensamientos y recursos.
- Pensamiento: unidad de contenido cognitivo.
- Aplicación enfocada: aplicación detectada como activa en el entorno informático.
- Gasto: registro de un importe asociado a una fecha y descripción.

Estos conceptos pueden relacionarse, pero no son equivalentes.

### 27.2. Asociaciones opcionales

Se deberá decidir si los intervalos temporales pueden asociarse a proyectos o pensamientos.

Si se incorpora esta capacidad, la asociación deberá ser explícita o seguir reglas configurables y transparentes.

El cambio de proyecto activo no debe modificar retroactivamente los registros temporales anteriores.

La asociación automática entre actividad, proyecto y pensamiento no debe darse por aprobada hasta que se definan sus reglas y los controles del usuario.

La detección de la aplicación activa llegará después de poder configurar una lista de aplicaciones permitidas; nunca detectará todo indiscriminadamente.

### 27.3. Relación con el seguimiento automático de aplicaciones

La sección 11 describe la detección de aplicaciones enfocadas y el registro del tiempo asociado a su uso.

Esta función es complementaria al cronómetro de CanTime, no un sustituto.

El registro manual de una actividad y el seguimiento automático de una aplicación pueden representar acontecimientos distintos. Por ejemplo, seleccionar «Trabajando» no identifica necesariamente qué aplicación está abierta; una aplicación enfocada tampoco demuestra que el usuario esté trabajando activamente.

Antes de integrar ambas fuentes se deberá definir:

- Si funcionan de manera independiente o pueden coexistir.
- Cómo se representan los intervalos que se solapan.
- Si un registro automático puede sugerir una actividad sin confirmarla.
- Cómo se corrigen o excluyen registros automáticos.
- Qué información se conserva y durante cuánto tiempo.
- Qué controles de privacidad están disponibles.

No deben sumarse automáticamente dos registros superpuestos como si representaran necesariamente periodos distintos.

### 27.4. Relación con el avatar y el contexto

El tiempo y las actividades pueden servir como señales contextuales opcionales para la interfaz o el avatar 3D.

Estas señales no deben determinar por sí solas el estado de un proyecto ni atribuir al usuario una emoción, intención o nivel de productividad.

La adaptación del avatar debe respetar las reglas descritas en la sección 12.

## 28. Persistencia e integridad del subsistema temporal

### 28.1. Continuidad del cronómetro

El estado temporal deberá mantenerse de forma coherente al cambiar entre modos, abrir o cerrar paneles y navegar por Cantask.

El cierre de una ventana o el cambio de sección no deben finalizar una sesión de manera accidental.

La continuidad después del cierre completo de la aplicación y la recuperación tras interrupciones deberán quedar especificadas en el diseño técnico.

### 28.2. Integridad de los registros

El sistema deberá evitar que una operación de interfaz, un reinicio o una recuperación de mensajes duplique o altere silenciosamente los registros existentes.

Los registros deben conservar información suficiente para reconstruir su duración y periodo.

Los datos incompletos, solapados o contradictorios deberán tratarse mediante reglas explícitas, no resolverse mediante suposiciones silenciosas.

### 28.3. Correcciones y trazabilidad

La posibilidad de corregir un registro no implica que el sistema deba borrar toda evidencia de su valor anterior.

La política de historial de correcciones, recuperación y eliminación deberá coordinarse con las reglas generales de conservación y privacidad de Cantask.

No se establece aquí un sistema obligatorio de versionado temporal; su necesidad y alcance quedan pendientes.

### 28.4. Exportación e interoperabilidad

Los registros de tiempo y gastos deberán tenerse en cuenta al definir las funciones de importación y exportación descritas en la sección 13.2.

No se presupone que deban utilizarse formatos distintos de los ya contemplados ni que el formato JSON histórico sea la solución definitiva.

La especificación de exportación deberá decidir qué campos temporales se conservan, cómo se representan las marcas de tiempo y cómo se evitan duplicados al importar datos.

## 29. Decisiones pendientes específicas de CanTime

**Revisión 2026-12-16:** varias ya tienen resolución para la v1; consulta `CANTASK_DECISIONS.md`.

La integración funcional no se considera cerrada hasta resolver, como mínimo, las siguientes cuestiones:

1. Qué categorías de actividad estarán disponibles inicialmente y cuáles podrán personalizarse.
2. Cómo funcionarán exactamente el inicio, la pausa, la reanudación, el cambio de actividad y la finalización.
3. Qué garantías de continuidad tendrá el cronómetro al cerrar y reabrir Cantask.
4. Cómo convivirán el modo compacto y el modo ampliado con el escritorio principal.
5. Qué apartados de Actividad, Historial, Gastos y Estadísticas estarán disponibles desde la primera versión.
6. Qué filtros y agrupaciones tendrá el historial temporal.
7. Qué campos adicionales podrán utilizarse en los gastos y qué moneda se manejará.
8. Cómo funcionarán los comandos, los botones y los menús de Telegram en la versión integrada.
9. Qué mecanismos de recuperación de mensajes estarán disponibles cuando el proceso haya estado apagado.
10. Cómo se identificarán las operaciones procesadas para evitar duplicados.
11. Cómo se resolverán los intervalos temporales solapados.
12. Si los registros temporales podrán vincularse con proyectos o pensamientos.
13. Cómo coexistirá el registro manual con el seguimiento automático de aplicaciones.
14. Qué datos se conservarán, cómo podrán corregirse y qué política se aplicará a su eliminación.
15. Cómo se incluirán los registros temporales y los gastos en la importación y exportación.
16. Qué funciones serán obligatorias en el MVP y cuáles quedarán para fases posteriores.

Estas preguntas amplían las decisiones pendientes de la sección 18 de la especificación maestra; no sustituyen ni invalidan ninguna de ellas.

## 30. Dependencias funcionales adicionales

La integración de CanTime añade las siguientes relaciones al inventario de dependencias de la sección 17:

- El cronómetro depende de un mecanismo consistente para calcular el tiempo transcurrido y conservar el estado de la sesión.
- Los modos compacto y ampliado deben utilizar el mismo estado temporal.
- El historial depende de los registros temporales conservados.
- Las estadísticas temporales dependen de la integridad de los registros y sus marcas temporales.
- Los gastos deben conservar su propia identidad y su fecha de ocurrencia.
- La interfaz gráfica y Telegram deben aplicar reglas de negocio coherentes.
- La recuperación de mensajes debe conservar las marcas temporales originales y evitar duplicados.
- El seguimiento automático de aplicaciones y el cronómetro manual deben poder distinguirse.
- Las asociaciones entre intervalos, proyectos y pensamientos deben respetar la independencia de estos elementos.
- La importación y exportación deben preservar la información temporal que se decida incluir.
- Las reglas temporales deben respetar los principios generales de conservación, privacidad y autonomía de Cantask.

Estas dependencias se añaden a las ya enumeradas en la sección 17.

## 31. Criterio de integridad del anexo

Este anexo incorpora las funciones de CanTime identificadas en el contexto disponible y establece dónde deben definirse sus relaciones con Cantask.

No sustituye las funciones existentes ni implica que todas deban implementarse en la primera versión.

Las categorías históricas, los comandos y los comportamientos descritos deben conservarse como requisitos conocidos, incluso cuando su alcance definitivo continúe pendiente.

Las decisiones técnicas deberán desarrollarse después de resolver las reglas funcionales necesarias.

**Estado final:** anexo funcional de CanTime incorporado al inventario de Cantask. Requiere revisión de cobertura frente a los materiales originales de CanTime y resolución gradual de las decisiones pendientes.

---

**Estado final:** inventario funcional consolidado en borrador. Requiere revisión de cobertura y resolución gradual de decisiones pendientes.
