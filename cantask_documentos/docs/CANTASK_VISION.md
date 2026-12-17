# CANTASK — VISIÓN DEL PROYECTO

**Versión:** 0.1 — Documento inicial de síntesis  

**Estado:** Borrador de trabajo  

**Propósito:** Definir qué es Cantask, qué experiencia busca ofrecer y qué principios deben orientar su desarrollo.

---


> **Revisión 2026-12-16.** La visión se mantiene; se ajustaron el flujo de pantallas, el avatar y el archivado. Qué se implementa lo define `../CANTASK_SPEC_V1.md`; ante una contradicción, manda ese archivo.

## 1. ¿Qué es Cantask?

Cantask es un sistema cognitivo externo para personas creativas que necesitan capturar pensamientos, explorar conexiones, conservar sus procesos intelectuales y retomar proyectos después de periodos de interrupción.

No es un gestor de tareas tradicional, una aplicación de notas convencional ni un simple mapa mental. Es un entorno de trabajo personal en el que los proyectos pueden evolucionar, permanecer inactivos, cambiar de dirección y recuperarse sin perder su historia.

Cantask busca externalizar parte del proceso de pensar: conservar no solo los contenidos, sino también sus relaciones, sus antecedentes y el contexto que permite recuperar su significado.

Su propósito central es ayudar a que las ideas no se pierdan y que los proyectos no tengan que reconstruirse desde cero cada vez que el usuario regresa a ellos.

**Idea central: preservar, conectar y continuar.**

## 2. La promesa de Cantask

> Si hoy dejas un proyecto, mañana seguirá esperándote.

Cantask debe permitir que una persona se aleje de un proyecto sin que su ausencia se interprete como fracaso, abandono definitivo o pérdida de valor.

Al regresar, debería poder recuperar lo que estaba explorando, cómo se relacionaban sus pensamientos, qué recursos utilizaba y cuál era el estado de su espacio de trabajo.

El sistema debe ayudar a continuar un proceso, no imponer que se termine.

## 3. Principios fundamentales

### 3.1. Continuidad

Los proyectos deben poder sobrevivir a interrupciones prolongadas. El usuario debe recuperar el contexto necesario para continuar sin depender exclusivamente de su memoria.

### 3.2. Conservación del pensamiento

Las ideas no deben desaparecer automáticamente por antigüedad, inactividad, pérdida de relevancia calculada o cambio de opinión.

El sistema debe distinguir entre editar, revisar, sustituir, archivar y eliminar deliberadamente. La conservación no impide que el usuario elimine algo cuando así lo decida.

### 3.3. Relaciones antes que jerarquías rígidas

Los pensamientos pueden conectarse, contradecirse, desarrollarse o compartir contexto sin que uno tenga que ser necesariamente hijo de otro.

Las jerarquías y estructuras son herramientas disponibles, no la única manera de organizar el conocimiento.

### 3.4. Captura sin clasificación obligatoria

Crear un pensamiento debe ser sencillo. El usuario no debería tener que elegir todos sus atributos, categorías o relaciones antes de poder guardarlo.

La estructura puede construirse gradualmente.

### 3.5. Autonomía del usuario

El usuario conserva el control de sus pensamientos, sus relaciones, sus estados y sus datos.

Las sugerencias automáticas no deben modificar el contenido ni reorganizar el espacio de forma inesperada. Las conexiones propuestas por una IA deben distinguirse de las relaciones confirmadas por el usuario.

### 3.6. Calma funcional

Cantask debe ofrecer un entorno personal, expresivo y tranquilo, sin competir constantemente por la atención.

No debe utilizar rachas, penalizaciones, recompensas de productividad o indicadores que hagan sentir culpable al usuario por no trabajar.

### 3.7. Independencia de la productividad

El tiempo de uso de una aplicación, la cantidad de pensamientos o la frecuencia de interacción no equivalen necesariamente a progreso, calidad o importancia.

Las métricas que existan deben tener una finalidad clara y no convertirse automáticamente en juicios sobre el usuario.

### 3.8. IA opcional

Cantask debe conservar su utilidad fundamental sin inteligencia artificial.

La IA puede ayudar a descubrir relaciones, explorar ideas o recuperar contexto, pero sus sugerencias no deben confundirse con hechos ni sustituir las decisiones del usuario.

### 3.9. Control y portabilidad

La información debe poder conservarse y recuperarse de forma fiable. Se priorizará estudiar un funcionamiento local y un control claro sobre los datos, sin asumir todavía un formato de almacenamiento o una arquitectura técnica específicos.

### 3.10. Evolución gradual

La visión puede ser amplia aunque la primera versión sea pequeña.

Las funciones futuras deben conservarse en la documentación sin obligar a implementarlas todas desde el principio.

## 4. El modelo conceptual

Cantask gira alrededor de tres elementos fundamentales.

**Proyecto:** un contexto persistente que reúne una exploración, una creación, una investigación u otro proceso personal. No equivale a una tarea ni necesita una fecha límite.

**Pensamiento:** una unidad de contenido con identidad propia. Puede representar una idea, pregunta, tarea opcional, concepto, recurso, observación, hipótesis, objeción o conclusión provisional.

**Relación:** un vínculo entre pensamientos que permite expresar conexiones semánticas, estructurales o contextuales. Una relación no modifica por sí misma el contenido de los pensamientos vinculados.

Estos elementos deben conservar su identidad independientemente de la vista, la disposición visual o la herramienta desde la que se consulten.

## 5. La experiencia inicial: un pequeño escritorio digital

La pantalla inicial de Cantask debe sentirse como un pequeño entorno informático personal, no como un panel corporativo.

La idea contempla un escritorio minimalista, con espacio visual, ventanas que aparecen cuando se necesitan y un minimenu desde el cual acceder a los proyectos.

El concepto incluye:

- Un minimenu de proyectos con pequeños apartados que permitan reconocer y seleccionar cada proyecto.
- Un avatar 3D integrado visualmente junto al menú.
- Una identidad visual personalizable.
- Acceso a herramientas mediante ventanas o espacios de trabajo.
- Recuperación del contexto al volver a un proyecto.
- Un diseño que permita explorar sin mostrar todas las funciones simultáneamente.

El escritorio vacío y las ventanas flotantes proceden de los borradores funcionales originales. El minimenu y el avatar 3D amplían esa visión y deben integrarse sin descartar lo anterior.

En la v1 el flujo es `Login -> Menú de proyectos -> Escritorio`. El avatar aparece como sprite PNG junto a cada proyecto en el menú y en la esquina inferior derecha del escritorio.

## 6. Los proyectos como entidades vivas

Un proyecto no es un contenedor estático. Puede atravesar periodos de exploración, desarrollo, expresión, reposo y recuperación.

La visión contempla estados simbólicos como:

- **Germinando:** comienzan a aparecer ideas y posibilidades.
- **Creciendo:** se desarrollan pensamientos y conexiones.
- **Floreciendo:** el proyecto atraviesa una etapa de expresión o desarrollo.
- **Hibernando:** permanece en reposo, conservando su historia.

Aparte de la etapa, un proyecto puede **archivarse**: se aparta del espacio habitual sin borrarlo.

Estos nombres representan una propuesta de ciclo vital, no una secuencia obligatoria ni un sistema de evaluación.

Los borradores históricos también incluyen estados calculados como «Inerte», «Normal», «Activo» y «Trascendente», basados en métricas de vitalidad. Su coexistencia con el ciclo simbólico queda pendiente de definición.

La actividad reciente puede contribuir a contextualizar el proyecto, pero no debe interpretarse automáticamente como calidad o progreso.

## 7. El avatar 3D y la identidad creativa

Cantask contempla un pequeño personaje tridimensional que acompaña la experiencia del usuario.

Su función principal es representar visualmente la identidad y el estado contextual del proyecto, con personalidad, movimientos, expresiones y comportamientos creativos.

La idea recuperada contempla que el personaje se adapte al proyecto activo. La cantidad definitiva de avatares y el grado de personalización siguen pendientes de aclaración.

El avatar puede actuar como una presencia simbólica y, en el futuro, como un pequeño asistente. No debe convertirse en una mascota que exija cuidados, penalice las ausencias o introduzca obligaciones artificiales.

Su comportamiento visual básico debe poder existir sin IA. La asistencia inteligente constituye una ampliación independiente.

## 8. Contexto de trabajo y seguimiento de aplicaciones

La visión incluye un mecanismo capaz de detectar qué aplicación está enfocada y registrar el tiempo asociado a su uso.

Su finalidad es conservar rastros del contexto de trabajo y ayudar al usuario a comprender qué herramientas utiliza durante sus procesos creativos.

Este registro debe tratarse como información contextual, no como una medida infalible de atención o productividad.

La función deberá contemplar controles de privacidad, pausas, revisión de registros y decisiones sobre cómo asociar aplicaciones con proyectos. El alcance exacto de la detección y de las asociaciones automáticas queda pendiente de especificación.

## 9. Continuidad, historia y memoria

Cantask debe conservar información suficiente para reconstruir el recorrido de un proyecto.

La visión contempla:

- Historial de pensamientos visitados y acontecimientos relevantes.
- Recuperación del contexto de trabajo.
- Conservación de relaciones y antecedentes.
- Posibilidad de consultar versiones anteriores.
- Recuperación de estados previos cuando la función de versionado esté disponible.
- Conservación de la disposición visual del espacio de trabajo.
- Ayudas para descubrir pensamientos olvidados o conexiones que podrían haber pasado inadvertidas.

El Registro fósil es una función histórica concreta: conserva un historial navegable de los últimos nodos visitados. La memoria profunda y el versionado amplían esta capacidad, pero son conceptos distintos.

## 10. Un sistema de exploración, no solamente de almacenamiento

Cantask debe ayudar a encontrar relaciones y posibilidades que no siempre resultan evidentes.

Entre las ideas funcionales originales se encuentran la Serendipia, que identifica coincidencias mediante palabras clave, y el Eco del pensamiento, concebido para sugerir relaciones semánticas mientras el usuario escribe.

También se contempla un Canvas visual para explorar nodos y conexiones, junto con vistas alternativas y herramientas para buscar, inspeccionar, archivar y recuperar información.

Estas funciones deben complementar la exploración del usuario, no reemplazarla ni imponer una interpretación automática de sus pensamientos.

## 11. Terminal y herramientas de trabajo

La terminal forma parte del diseño funcional histórico de Cantask. Se concibe como una interfaz de comandos para consultar y operar sobre proyectos y pensamientos.

También se contemplan herramientas como la Biblioteca, el Inspector, el Diario, la Galería, las notas personales, la búsqueda global y la línea temporal.

No todas tienen que estar visibles permanentemente. El entorno debe permitir acceder a ellas cuando sean útiles sin perder la simplicidad de la experiencia principal.

La terminal se considera una interfaz de Cantask; su relación con procesos externos, automatizaciones y herramientas del sistema operativo deberá especificarse posteriormente.

## 12. Principios de privacidad y automatización

Las funciones automáticas deben respetar el control del usuario.

Esto resulta especialmente importante para el seguimiento de aplicaciones, las sugerencias de conexiones, la asistencia mediante IA y cualquier automatización que pueda modificar el espacio de trabajo.

Como principios generales:

- Registrar únicamente la información necesaria para la función habilitada.
- Permitir revisar y corregir información contextual cuando corresponda.
- Separar las sugerencias automáticas de las decisiones confirmadas.
- No realizar reorganizaciones destructivas sin consentimiento.
- Evitar que los datos de actividad se conviertan en vigilancia o evaluación personal.
- Mantener la autonomía del usuario como criterio de diseño.

Los mecanismos técnicos concretos se definirán en la especificación y en las decisiones de arquitectura.

## 13. Qué no debe convertirse en Cantask

Cantask no debe transformarse en un gestor convencional de productividad con una capa visual creativa.

La visión rechaza como elementos centrales:

- La presión por completar tareas.
- Los plazos y las urgencias como estructura dominante.
- Las rachas y los sistemas de recompensas por actividad.
- Los dashboards orientados a medir eficiencia personal.
- La reorganización automática sin consentimiento.
- La dependencia obligatoria de IA.
- Las penalizaciones por inactividad.
- Las interfaces que saturan al usuario con indicadores y notificaciones.

Los borradores originales sí incluyen algunas funciones que deben evaluarse a la luz de estos principios, como prioridades manuales, decaimiento de relevancia, recordatorios suaves, estadísticas y logros. No se eliminan del inventario por esta razón; sus condiciones de uso se registrarán en la especificación funcional y en el documento de decisiones pendientes.

## 14. Criterios para evaluar nuevas funciones

Toda nueva función debe analizarse mediante estas preguntas:

1. ¿Respeta la filosofía de Cantask?

2. ¿Ayuda a preservar pensamientos, relaciones o contexto?

3. ¿Facilita retomar un proceso interrumpido?

4. ¿Mantiene el control del usuario?

5. ¿Puede funcionar sin IA cuando corresponda?

6. ¿Contribuye a una experiencia tranquila y personal?

7. ¿Introduce presión, vigilancia o complejidad innecesaria?

8. ¿Puede integrarse sin comprometer la continuidad de los datos existentes?

Una función técnicamente interesante no debe incorporarse solo porque sea posible implementarla.

## 15. Alcance de este documento

Este documento establece la visión general, los principios y la experiencia deseada de Cantask. No constituye todavía una especificación exhaustiva de cada función ni una decisión sobre tecnologías.

La especificación funcional maestra documentará los comportamientos concretos, las funciones históricas, las ampliaciones posteriores, sus dependencias y sus estados de definición.

El modelo conceptual desarrollará las entidades y sus reglas. El documento de decisiones registrará las contradicciones y las cuestiones abiertas. El roadmap ordenará el desarrollo sin convertir las propuestas históricas en compromisos irrevocables.

**Regla de conservación documental:** ninguna función histórica debe considerarse descartada simplemente porque no aparezca en esta visión. Cualquier exclusión, modificación o sustitución deberá quedar explícita y justificada.

---

**Estado final:** visión consolidada en borrador; pendiente de revisión y aprobación del usuario.
