# CANTASK_DECISIONS.md

**Proyecto:** Cantask  

**Versión:** 0.1  

**Estado:** Borrador de trabajo  

**Tipo de documento:** Registro de decisiones pendientes y criterios de resolución  

**Dependencias documentales:** `CANTASK_VISION.md`, `CANTASK_FUNCTIONAL_SPEC.md`, `CANTASK_CORE.md`

---


> **Revisión 2026-12-16.** "Confirmado" significa que el responsable lo dijo expresamente; "Propuesto" es una elección de la v1 pendiente de su visto bueno; "Aplazado" queda fuera de la v1. Qué se implementa lo define `../CANTASK_SPEC_V1.md`; ante una contradicción, manda ese archivo.

## 1. Propósito

Este documento registra las decisiones que deben resolverse para definir Cantask sin perder funciones, contradecir principios fundamentales ni elegir prematuramente una implementación.

Su propósito es:

- Identificar contradicciones entre la visión, las funciones históricas y el modelo conceptual.
- Separar decisiones confirmadas de propuestas y preguntas abiertas.
- Registrar alternativas, ventajas, desventajas y consecuencias.
- Determinar qué decisiones son necesarias antes de diseñar la arquitectura.
- Conservar la procedencia de las ideas, incluso cuando una función se posponga o descarte.
- Evitar que una IA, desarrollador o colaborador interprete una propuesta como una instrucción definitiva.

La tecnología está definida en DEC-050 y el almacenamiento en DEC-051.

## 2. Reglas de interpretación

### 2.1. Estados de decisión

Cada elemento debe tener uno de los siguientes estados:

- **Confirmado:** decisión aprobada explícitamente.
- **Propuesto:** alternativa recomendada que todavía necesita aprobación.
- **Pendiente:** falta información o elección del responsable del proyecto.
- **En evaluación:** se necesita comparar opciones, investigar o experimentar.
- **Aplazado:** se conserva, pero no es necesario resolverlo en la etapa actual.
- **Descartado:** se ha decidido no incorporarlo al alcance vigente.
- **Reemplazado:** una decisión posterior lo sustituye y documenta el motivo.

Una función mencionada en documentos anteriores no se considera automáticamente confirmada en todos sus detalles.

### 2.2. Protección de la información histórica

Ninguna función se eliminará del inventario documental simplemente porque:

- No aparezca en la visión más reciente.
- No forme parte de la primera versión.
- Parezca incompatible con una propuesta nueva.
- No haya sido implementada en un prototipo anterior.
- Una IA o un desarrollador considere que es innecesaria.

Si una función contradice un principio vigente, debe registrarse el conflicto y resolverse expresamente.

### 2.3. Reglas para aceptar una decisión

Antes de cerrar una decisión importante, se debe documentar:

1. El problema que se pretende resolver.

2. Las alternativas reales consideradas.

3. Las ventajas y desventajas de cada alternativa.

4. La opción elegida y su justificación.

5. Las consecuencias funcionales y conceptuales.

6. Las dependencias con otras decisiones.

7. Las condiciones que justificarían revisarla.

Las decisiones aceptadas no deben reescribirse silenciosamente. Si cambian, se registra una nueva decisión vinculada con la anterior.

---

## 3. Principios que limitan las decisiones

Las decisiones futuras deben respetar los siguientes principios de Cantask, salvo que el propio responsable del proyecto modifique expresamente la visión.

1. **Continuidad:** un proyecto debe poder retomarse después de una interrupción.

2. **Preservación:** los pensamientos no deben desaparecer automáticamente por antigüedad, inactividad o pérdida de relevancia.

3. **Autonomía:** las recomendaciones de la IA no equivalen a decisiones del usuario.

4. **Captura sencilla:** registrar un pensamiento no debe exigir una clasificación exhaustiva.

5. **Relaciones flexibles:** la organización no debe limitarse a una jerarquía rígida.

6. **Ausencia de presión:** Cantask no debe convertir la actividad en una obligación ni castigar la inactividad.

7. **Separación conceptual:** contenido, relaciones, relevancia, actividad, prioridad, historial y presentación son conceptos diferentes.

8. **Privacidad:** la captura de contexto debe ser transparente y controlable.

9. **Evolución gradual:** no es necesario implementar todas las posibilidades desde la primera versión.

10. **Independencia de la IA:** el núcleo de Cantask debe conservar su utilidad sin servicios de inteligencia artificial.

Estos principios constituyen restricciones para evaluar propuestas, no una excusa para eliminar funciones históricas sin analizarlas.

---

## 4. Índice de decisiones

Las prioridades indican el orden recomendado para resolver las cuestiones, no su importancia permanente.

| ID | Decisión | Prioridad | Estado |
|---|---|---|---|
| DEC-001 | Alcance de la primera versión | Crítica | Confirmado |
| DEC-002 | Identidad y comportamiento de los tipos de pensamiento | Alta | Propuesto |
| DEC-003 | Prioridad manual y sistema de relevancia | Crítica | Aplazado |
| DEC-004 | Estados y vitalidad de los proyectos | Alta | Propuesto |
| DEC-005 | Recordatorios suaves | Media | Aplazado |
| DEC-006 | Pertenencia de pensamientos a proyectos | Crítica | Propuesto |
| DEC-007 | Jerarquía y relaciones semánticas | Crítica | Confirmado |
| DEC-008 | Archivo, eliminación y conservación | Crítica | Confirmado |
| DEC-009 | Historial, versiones y Registro fósil | Alta | Aplazado |
| DEC-010 | Continuidad del espacio de trabajo | Alta | Propuesto |
| DEC-011 | Avatar y adaptación a proyectos | Media | Confirmado |
| DEC-012 | Seguimiento automático de aplicaciones | Media | Aplazado |
| DEC-013 | Notas personales, Diario y memoria | Media | Propuesto |
| DEC-014 | Serendipia y Eco del pensamiento | Media | Aplazado |
| DEC-015 | Terminal interna y comandos | Media | Aplazado |
| DEC-016 | Canvas y visualizaciones alternativas | Media | Aplazado |
| DEC-017 | Métricas, estadísticas y logros | Media | Aplazado |
| DEC-018 | Jardín de nodos olvidados y mutación | Baja | Aplazado |
| DEC-019 | Recursos, adjuntos y visor integrado | Alta | Propuesto |
| DEC-020 | Importación, exportación y portabilidad | Alta | Propuesto |
| DEC-021 | Privacidad, almacenamiento y funcionamiento local | Crítica | Confirmado |
| DEC-022 | IA, modelos locales y automatización | Media | Aplazado |
| DEC-023 | Sincronización y colaboración | Baja | Aplazado |
| DEC-024 | Música ambiental y personalización | Baja | Aplazado |
| DEC-025 | Atajos de teclado y accesibilidad | Media | Propuesto |
| DEC-026 | Escritorio, ventanas y navegación | Alta | Confirmado |
| DEC-027 | Notificaciones, actividad y productividad | Alta | Propuesto |
| DEC-028 | Compatibilidad entre documentos y terminología | Alta | Propuesto |
| DEC-029 | Alcance e identidad funcional de CanTime | Crítica | Confirmado |
| DEC-030 | Modos de interfaz y continuidad visual | Alta | Aplazado |
| DEC-031 | Modelo de actividades y categorías | Alta | Propuesto |
| DEC-032 | Ciclo de vida del cronómetro | Crítica | Propuesto |
| DEC-033 | Reconstrucción de intervalos y recuperación temporal | Crítica | Propuesto |
| DEC-034 | Historial, correcciones y solapamientos | Alta | Propuesto |
| DEC-035 | Registro y clasificación de gastos | Alta | Propuesto |
| DEC-036 | Integración con Telegram y comandos | Baja | Aplazado |
| DEC-037 | Privacidad, permisos y operación de Telegram | Baja | Aplazado |
| DEC-038 | Estadísticas temporales y criterios de cálculo | Alta | Propuesto |
| DEC-039 | Relación entre tiempo, proyectos y pensamientos | Media | Aplazado |
| DEC-040 | Persistencia e integridad del registro temporal | Crítica | Propuesto |
| DEC-041 | Fechas, zonas horarias y períodos de consulta | Alta | Propuesto |
| DEC-042 | Alcance de la primera versión de CanTime | Crítica | Confirmado |
| DEC-043 | Correcciones, auditoría y procedencia de registros | Alta | Propuesto |
| DEC-044 | Integración documental y terminológica entre Cantask y CanTime | Alta | Propuesto |
| DEC-045 | Límites de recuperación de mensajes de Telegram | Crítica | Aplazado |
| DEC-046 | Conflictos entre registros y fuentes de información | Alta | Aplazado |
| DEC-047 | Criterios de aceptación y validación funcional | Alta | Propuesto |
| DEC-048 | Dependencias externas y funcionamiento degradado | Alta | Aplazado |
| DEC-049 | Cierre, revisión y trazabilidad de decisiones | Alta | Pendiente |
| DEC-050 | Stack: Godot + C# (.NET) en Windows | Crítica | Confirmado |
| DEC-051 | Almacenamiento: archivo JSON local | Alta | Propuesto |

**Importante:** que una decisión tenga prioridad baja no implica que su función esté descartada. La prioridad indica cuándo conviene resolverla.

---

# 5. Registro detallado de decisiones

## DEC-001. Alcance de la primera versión

**Estado:** Confirmado  
**Resolución v1 (2026-12-16):** Una sola v1: núcleo de Cantask y base de CanTime.  

**Prioridad:** Crítica

### Problema

Cantask contempla una cantidad considerable de funciones: proyectos, pensamientos, relaciones semánticas, continuidad visual, avatar, seguimiento de aplicaciones, exploración, terminal, Canvas, IA y herramientas de memoria.

Implementarlas simultáneamente podría aumentar la complejidad y dificultar identificar qué partes son esenciales.

### Alternativas

**A. Implementar una versión mínima centrada en el núcleo.**

Incluir proyectos, pensamientos, relaciones, persistencia, navegación, búsqueda y recuperación del contexto.

- Ventajas: permite validar los fundamentos antes de añadir complejidad.
- Desventajas: algunas funciones distintivas de Cantask tendrían que esperar.

**B. Implementar desde el principio la experiencia visual característica.**

Añadir al núcleo el escritorio, las ventanas flotantes, el minimenu y el avatar.

- Ventajas: permite evaluar Cantask como experiencia completa, no solo como sistema de datos.
- Desventajas: aumenta el trabajo inicial de interfaz e integración.

**C. Intentar construir la visión completa desde el inicio.**

- Ventajas: permite trabajar con una visión integral.
- Desventajas: incrementa el riesgo de retrasos, sobreingeniería y dificultades para detectar errores conceptuales.

### Propuesta de evaluación

Considerar un desarrollo por capas:

1. Núcleo conceptual y persistencia fiable.

2. Experiencia básica de proyectos y pensamientos.

3. Continuidad del espacio de trabajo y navegación.

4. Funciones de exploración y memoria.

5. Avatar, seguimiento de aplicaciones y automatización.

6. Herramientas avanzadas e IA.

Esto es una propuesta de organización, no una decisión aprobada sobre el contenido definitivo del MVP.

### Criterio de cierre

Definir qué debe poder hacer un usuario con Cantask para considerar útil la primera versión, incluso si las funciones avanzadas todavía no existen.

---

## DEC-002. Identidad y comportamiento de los tipos de pensamiento

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Cinco tipos: Tarea, Idea, Pregunta, Recurso, Concepto. Cambiar de tipo conserva la identidad.  

**Prioridad:** Alta

### Antecedentes

El inventario histórico contempla cinco tipos:

- **Task:** elemento completable.
- **Idea:** pensamiento creativo no necesariamente completable.
- **Question:** pregunta que puede generar respuestas tentativas y ramas de consecuencias.
- **Resource:** referencia o recurso externo.
- **Concept:** elemento estructural que organiza conocimientos.

### Problema

Es necesario determinar si estos tipos representan categorías permanentes de contenido, comportamientos diferentes del sistema o una combinación de ambos.

### Alternativas

**A. Tipos rígidos con comportamientos específicos.**

Cada tipo tiene reglas propias de prioridad, relevancia, interacción y visualización.

**B. Tipos principalmente descriptivos.**

Los tipos ayudan a clasificar, pero las funciones dependen de atributos independientes.

**C. Tipos configurables o extensibles.**

El sistema permite añadir tipos y comportamientos sin modificar el modelo conceptual completo.

### Aspectos que deben resolverse

- Si todos los tipos pueden tener prioridad.
- Si todos pueden cambiar de relevancia con el tiempo.
- Si una Task puede completarse y conservarse en el historial.
- Si una Question puede tener varias respuestas, hipótesis y consecuencias.
- Si un Resource puede contener URL, archivo, descripción y notas.
- Si un Concept puede organizar otros pensamientos sin comportarse como una carpeta convencional.
- Si un pensamiento puede cambiar de tipo sin perder su identidad ni su historial.
- Si los tipos pueden compartir comportamientos.

### Criterio de cierre

Definir el significado de cada tipo y distinguirlo de los atributos que cualquier pensamiento puede poseer.

---

## DEC-003. Prioridad manual y sistema de relevancia

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Sin prioridad, puntuación ni decaimiento en la v1. Idea futura.  

**Prioridad:** Crítica

### Antecedentes históricos

El prototipo utilizaba:

- `RelevanceScore`, inicialmente igual a `1.0`.
- Prioridad manual de `0` a `5`.
- Decaimiento de relevancia según el tipo y el tiempo sin interacción.
- Actualización de relevancia al visitar o editar un pensamiento.
- Uso de la relevancia para calcular vitalidad, foco y Serendipia.

Los valores concretos de decaimiento eran ejemplos históricos y no deben interpretarse como parámetros aprobados.

### Problema

La relevancia temporal puede ayudar a recuperar pensamientos olvidados, pero también puede confundir la falta de interacción con la falta de importancia.

Una idea valiosa podría permanecer meses sin ser abierta y seguir siendo esencial.

### Alternativas

**A. Decaimiento automático según el tipo.**

- Ventaja: permite estimar qué pensamientos están activos.
- Riesgo: puede penalizar ideas valiosas que no se consultan frecuentemente.

**B. Relevancia calculada a partir del contexto.**

Considerar relaciones, proyectos activos, búsquedas, referencias y otras señales.

- Ventaja: refleja más factores que la antigüedad.
- Riesgo: aumenta la complejidad y puede dificultar explicar el resultado.

**C. Relevancia sin decaimiento automático.**

La relevancia cambia mediante interacciones explícitas o señales limitadas.

- Ventaja: reduce cambios inesperados.
- Riesgo: puede dificultar la exploración de material olvidado.

**D. Separar relevancia conceptual y actividad temporal.**

La relevancia expresa la importancia contextual estimada; la actividad indica cuánto se utiliza o consulta un pensamiento.

- Ventaja: evita confundir antigüedad con valor.
- Riesgo: requiere definir dos conceptos y sus usos.

### Propuesta de evaluación

Examinar primero la alternativa D y decidir por separado si la actividad debe influir en una estimación secundaria de relevancia.

En cualquier alternativa, la relevancia automática no debe borrar pensamientos ni modificar silenciosamente la prioridad manual.

### Preguntas pendientes

1. ¿Debe la relevancia ser visible o permanecer principalmente interna?

2. ¿El usuario debe poder modificarla manualmente?

3. ¿La IA puede sugerir cambios sin aplicarlos?

4. ¿Qué significa exactamente que un pensamiento esté olvidado?

5. ¿Se necesitan valores numéricos o bastan categorías comprensibles?

6. ¿Cómo se evita que una métrica termine convirtiéndose en una medida de productividad?

---

## DEC-004. Estados y vitalidad de los proyectos

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** El responsable delegó la elección: indicador informativo Activo/Aletargado (umbral propuesto: 14 días), sin sumar relevancias ni bloquear. La etapa la elige el usuario.  

**Prioridad:** Alta

### Antecedentes

La visión contempla el ciclo vital simbólico:

- Germinando.
- Creciendo.
- Floreciendo.
- Hibernando.
- Archivado.

El inventario histórico también contempla los estados Inerte, Normal, Activo y Trascendente, además de una vitalidad calculada a partir de la relevancia de los nodos.

### Problema

Hay dos sistemas de estados que podrían representar cosas distintas.

El ciclo vital describe la etapa en la que se encuentra un proyecto. Los estados históricos podrían representar actividad o vitalidad estimada.

### Alternativas

**A. Sustituir los estados históricos por el ciclo vital.**

**B. Mantener ambos sistemas con significados independientes.**

**C. Mantener el ciclo vital como estado principal y utilizar métricas descriptivas auxiliares.**

### Propuesta de evaluación

Considerar C para evitar que un proyecto pase automáticamente a una etapa simbólica solo porque su actividad disminuya.

### Preguntas pendientes

- ¿Los estados del ciclo vital son manuales, automáticos o híbridos?
- ¿Hibernando es una decisión del usuario o una inferencia del sistema?
- ¿Archivado debe impedir la edición? La visión actual no obliga a ello.
- ¿La vitalidad debe ser una métrica visible, una señal interna o ambas?
- ¿Qué diferencia exactamente a Creciendo de Floreciendo?
- ¿Debe un proyecto poder regresar a cualquier etapa?

---

## DEC-005. Recordatorios suaves

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** La v1 no emite recordatorios ni notificaciones.  

**Prioridad:** Media

### Antecedentes

El prototipo contemplaba un aviso discreto después de más de tres días de inactividad, acompañado por un emoji de sueño y un mensaje opcional. No se contemplaban alarmas ni notificaciones push.

### Conflicto

La continuidad puede beneficiarse de recordar un proyecto, pero Cantask no debe convertir la ausencia en una obligación ni hacer sentir culpable al usuario.

### Alternativas

- No mostrar recordatorios automáticos.
- Mostrar señales discretas únicamente dentro de Cantask.
- Permitir que el usuario configure recordatorios.
- Ofrecer recordatorios contextuales cuando el usuario regrese.
- Utilizar la hibernación como estado simbólico sin generar avisos.

### Preguntas pendientes

- ¿La regla de tres días sigue teniendo sentido?
- ¿Se debe considerar el estado elegido por el usuario?
- ¿Puede el usuario desactivar todos los recordatorios?
- ¿Un proyecto archivado o en hibernación debe generar avisos?
- ¿Debe existir una diferencia entre sugerir una reanudación y emitir una notificación?

**Criterio de cierre:** ningún recordatorio debe implicar que el usuario ha incumplido una obligación.

---

## DEC-006. Pertenencia de pensamientos a proyectos

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Un pensamiento pertenece a un solo proyecto.  

**Prioridad:** Crítica

### Problema

Un pensamiento puede surgir en un proyecto y resultar relevante para otros. Obligar a duplicarlo puede fragmentar su historial; permitir pertenencia múltiple añade complejidad.

### Alternativas

**A. Un pensamiento pertenece a un único proyecto.**

Las conexiones con otros proyectos se realizan mediante relaciones.

**B. Un pensamiento puede pertenecer a varios proyectos.**

La identidad del pensamiento es única, aunque tenga varios contextos de pertenencia.

**C. Un pensamiento tiene un proyecto principal y referencias en otros proyectos.**

### Propuesta de evaluación

Comparar B y C con casos reales de uso antes de fijar el modelo.

La decisión debe considerar:

- Cómo se muestra el pensamiento dentro de cada proyecto.
- Qué ocurre al archivar un proyecto.
- Cómo se calcula la vitalidad.
- Cómo se resuelven permisos, exportaciones y eliminación.
- Si una edición debe reflejarse en todas sus apariciones.
- Cómo se evita contabilizar dos veces un mismo pensamiento.

No debe elegirse una estructura de datos definitiva hasta resolver esta cuestión conceptual.

---

## DEC-007. Jerarquía y relaciones semánticas

**Estado:** Confirmado  
**Resolución v1 (2026-12-16):** Relaciones dirigidas origen -> destino con tipo opcional, incluido antes/después; sin jerarquía estricta. Nombres propuestos: Vinculo y Precede.  

**Prioridad:** Crítica

### Antecedentes

Cantask contempla una jerarquía flexible padre-hijo y relaciones semánticas entre pensamientos. También contempla un Canvas para explorar conexiones visualmente.

### Problema

Una jerarquía representa organización; una relación semántica representa un vínculo de significado. Si ambas se mezclan, el sistema puede terminar comportándose como un árbol rígido.

### Alternativas

- Mantener exclusivamente relaciones padre-hijo.
- Mantener jerarquía y relaciones semánticas independientes.
- Permitir relaciones tipadas, como «contradice», «amplía», «depende de», «responde a» o «se relaciona con».
- Introducir relaciones personalizadas en una fase posterior.

### Propuesta de evaluación

Preservar la distinción entre jerarquía y relaciones semánticas. Evaluar las relaciones tipadas sin exigir que todas las conexiones tengan una categoría.

### Preguntas pendientes

- ¿Un pensamiento puede tener varios padres?
- ¿Las relaciones tienen dirección?
- ¿Puede una relación contener una explicación?
- ¿Las conexiones manuales y las sugeridas por IA se distinguen visualmente?
- ¿Qué ocurre si se archiva uno de los extremos de una relación?
- ¿Cómo se evita que el grafo visual se vuelva ilegible?

---

## DEC-008. Archivo, eliminación y conservación

**Estado:** Confirmado  
**Resolución v1 (2026-12-16):** Archivar es la acción normal; evitar el borrado destructivo. Propuesto: la v1 no tiene borrado físico. El archivado es una marca separada de la etapa.  

**Prioridad:** Crítica

### Conflicto histórico

Una especificación anterior proponía que eliminar un proyecto eliminara también sus nodos, con confirmación. La visión posterior establece que los pensamientos no deben desaparecer por inactividad, antigüedad o pérdida de relevancia.

Estas reglas no son equivalentes y deben reconciliarse expresamente.

### Conceptos que deben distinguirse

- **Activo:** el elemento participa en el uso cotidiano.
- **Archivado:** deja de formar parte de la actividad principal, pero permanece disponible.
- **Eliminado:** el usuario solicita retirar el elemento.
- **Recuperable:** el elemento eliminado puede restaurarse durante un período definido o desde una papelera.
- **Borrado definitivo:** desaparece de los almacenes controlados por la aplicación, sujeto a las limitaciones documentadas de copias, sincronización y exportaciones.

### Alternativas para eliminar proyectos

**A. Eliminar también todos sus pensamientos.**

- Ventaja: comportamiento sencillo.
- Riesgo: pérdida de información compartida o valiosa.

**B. Archivar el proyecto y conservar los pensamientos.**

- Ventaja: prioriza la continuidad.
- Riesgo: exige resolver qué ocurre con elementos que no pertenecen a otros proyectos.

**C. Ofrecer una operación de archivo y otra de eliminación con consecuencias explícitas.**

- Ventaja: distingue conservación y destrucción deliberada.
- Riesgo: requiere diseñar con cuidado las confirmaciones y la recuperación.

### Propuesta de evaluación

Considerar C y definir las reglas de pertenencia a proyectos antes de decidir qué ocurre con los pensamientos huérfanos.

### Preguntas pendientes

- ¿La eliminación debe pasar por una papelera?
- ¿Qué elementos se eliminan en cascada?
- ¿Se conservan las referencias a elementos eliminados?
- ¿Qué ocurre con el historial y las versiones?
- ¿Cómo se propaga una eliminación entre dispositivos?
- ¿Qué opciones existen para exportar y borrar los datos personales?

La conservación no debe confundirse con la obligación de guardar para siempre cualquier dato que el usuario haya solicitado eliminar.

---

## DEC-009. Historial, versiones y Registro fósil

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Sin versionado ni Registro fósil en la v1.  

**Prioridad:** Alta

### Antecedentes

Se han contemplado tres funciones relacionadas:

- **Registro fósil:** últimos 50 pensamientos visitados.
- **Historia viva:** acontecimientos y evolución de proyectos.
- **Versionado:** versiones anteriores de pensamientos y registro de procedencia.

### Problema

Estas funciones pueden compartir información, pero no tienen el mismo propósito.

El Registro fósil sirve para recuperar navegación reciente; el historial de acontecimientos permite comprender lo sucedido; el versionado permite recuperar contenido anterior.

### Alternativas

- Mantener únicamente el Registro fósil.
- Añadir un historial de acontecimientos.
- Añadir versiones completas de los pensamientos.
- Combinar las tres funciones con diferentes niveles de detalle.

### Preguntas pendientes

- ¿Los últimos 50 elementos son un límite fijo o configurable?
- ¿Se registran visitas, ediciones, relaciones, cambios de estado y archivados?
- ¿Se conservan todas las versiones o solo puntos de recuperación?
- ¿Cómo se representa una restauración?
- ¿Cómo se diferencia una acción automática de una acción del usuario?
- ¿El usuario puede desactivar determinados registros?
- ¿Cuánto almacenamiento requiere conservar versiones?

### Propuesta de evaluación

Definir primero qué necesita el usuario para recuperar contexto y deshacer cambios. Evitar un historial exhaustivo de toda interacción hasta que exista una necesidad demostrada.

---

## DEC-010. Continuidad del espacio de trabajo

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Se guardan ventanas por proyecto y el último proyecto.  

**Prioridad:** Alta

### Antecedentes

Cantask pretende recuperar el contexto de una sesión anterior, incluyendo ventanas, posiciones, zoom y selección.

### Alternativas

- Restaurar solamente el último proyecto abierto.
- Restaurar proyecto, ventana activa y navegación.
- Restaurar todo el escritorio, incluyendo posiciones, tamaños, paneles, zoom y selecciones.
- Permitir que el usuario elija qué aspectos se recuerdan.

### Preguntas pendientes

- ¿Se restaura automáticamente la sesión anterior?
- ¿Cómo se comporta el sistema si cambia el tamaño de pantalla?
- ¿Qué sucede con ventanas cuyo contenido ya no existe?
- ¿Debe existir una opción para comenzar una sesión limpia?
- ¿La continuidad se guarda por proyecto o de forma global?
- ¿Qué estado visual es necesario conservar y cuál resulta innecesario?

**Criterio de cierre:** restaurar el contexto debe facilitar la reanudación, no obligar a reproducir una sesión anterior que ya no resulte útil.

---

## DEC-011. Avatar y adaptación a proyectos

**Estado:** Confirmado  
**Resolución v1 (2026-12-16):** Un solo avatar; sprites PNG hechos por el responsable, junto al proyecto en el menú y abajo a la derecha en el escritorio.  

**Prioridad:** Media

### Antecedentes

La visión contempla un avatar 3D con personalidad, movimientos y estados adaptativos. El usuario ha expresado que habrá un solo avatar que se adapte al proyecto en el que se encuentre, en lugar de tener uno independiente por proyecto.

### Dirección conceptual disponible

La interpretación de trabajo es un único avatar que puede adaptar su apariencia, animación, expresión o comportamiento al contexto del proyecto, sin convertirse en una mascota que exige cuidados.

Esto no define todavía qué aspectos cambiarán ni cómo se implementarán.

### Preguntas pendientes

- ¿Qué propiedades se adaptan al proyecto?
- ¿La adaptación es visual, conductual o ambas?
- ¿El usuario puede personalizar su personalidad?
- ¿Cómo representa la hibernación o el archivo?
- ¿Qué ocurre cuando no hay ningún proyecto activo?
- ¿Qué funciones debe mantener sin IA?
- ¿Qué papel tiene el avatar si el usuario prefiere ocultarlo?

### Alternativas

- Un avatar con variaciones visuales.
- Un avatar con comportamientos y animaciones contextuales.
- Un avatar con personalización manual adicional.
- Una combinación gradual de las anteriores.

### Propuesta de evaluación

Mantener como dirección de diseño un solo avatar adaptable y posponer el conjunto exacto de estados hasta diseñar la experiencia visual.

---

## DEC-012. Seguimiento automático de aplicaciones

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Detección posterior a la v1, limitada a aplicaciones permitidas y configuradas.  

**Prioridad:** Media

### Antecedentes

Se ha contemplado detectar la aplicación enfocada y registrar cuánto tiempo permanece activa para recuperar contexto sobre el trabajo realizado.

### Problema

La aplicación enfocada no demuestra por sí sola que el usuario esté prestando atención, pensando o siendo productivo.

Además, registrar actividad puede revelar información privada.

### Alternativas

- No realizar seguimiento automático.
- Registrar solamente nombres de aplicaciones.
- Registrar aplicaciones y duración, con exclusiones configurables.
- Permitir que el usuario asocie manualmente períodos de actividad con proyectos.
- Combinar captura automática y corrección manual.

### Preguntas pendientes

- ¿Qué datos exactos se registran?
- ¿Se almacenan títulos de ventanas o solo aplicaciones?
- ¿Se excluyen navegadores, aplicaciones privadas o ventanas concretas?
- ¿Cómo se representa la incertidumbre del contexto?
- ¿Se registra la actividad cuando Cantask está cerrado?
- ¿Puede el usuario pausar o borrar el registro?
- ¿Qué sistemas operativos deben admitir esta función?

### Propuesta de evaluación

Definir primero la utilidad mínima y los límites de privacidad. No equiparar tiempo registrado con tiempo productivo ni permitir que el seguimiento automático se convierta en vigilancia opaca.

---

## DEC-013. Notas personales, Diario y memoria

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Las notas pueden no tener proyecto y convertirse en pensamientos (conversión confirmada). Diario aplazado.  

**Prioridad:** Media

### Antecedentes

Se han contemplado notas personales independientes, un Diario, memoria profunda e historial de proyectos.

### Problema

Estas funciones pueden parecer similares, pero responden a necesidades diferentes.

- Las notas pueden contener información libre.
- El Diario puede organizar acontecimientos o reflexiones.
- La memoria de proyectos puede conservar decisiones y contexto.
- El historial puede registrar cambios del sistema.

### Preguntas pendientes

- ¿Las notas personales son globales o pueden vincularse con proyectos?
- ¿El Diario es cronológico o puede contener conexiones semánticas?
- ¿Una entrada del Diario es un pensamiento?
- ¿La memoria profunda se compone de resúmenes, acontecimientos, versiones o una combinación?
- ¿Cómo se distingue una nota privada de un pensamiento compartido con un proyecto?
- ¿Se necesita cifrado o bloqueo adicional para ciertos contenidos?

### Propuesta de evaluación

Definir primero el propósito de cada herramienta y evitar crear entidades independientes cuando una misma entidad conceptual pueda cubrir la necesidad sin perder claridad.

---

## DEC-014. Serendipia y Eco del pensamiento

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Fuera de la v1.  

**Prioridad:** Media

### Antecedentes

- **Serendipia:** descubrir pensamientos relacionados mediante palabras clave significativas.
- **Eco del pensamiento:** descubrir conexiones mediante similitud semántica.

### Problema

Ambas funciones ayudan a descubrir relaciones, pero no deben presentar una coincidencia como una conexión demostrada.

### Alternativas

- Serendipia basada únicamente en palabras clave.
- Eco mediante similitud semántica.
- Sistema híbrido que combine coincidencias léxicas, relaciones existentes y similitud semántica.
- Incorporación posterior de recomendaciones basadas en el contexto del proyecto.

### Preguntas pendientes

- ¿Las sugerencias aparecen automáticamente o bajo demanda?
- ¿Se muestra por qué se propone una conexión?
- ¿Se distinguen relaciones confirmadas de sugerencias?
- ¿Puede el usuario descartar una sugerencia?
- ¿Qué datos se procesan localmente y cuáles, si los hubiera, se envían a servicios externos?
- ¿Cómo se evita que la similitud produzca conexiones superficiales?

### Propuesta de evaluación

Mantener una separación visible entre conexión confirmada y conexión sugerida. La IA no debe crear relaciones definitivas sin autorización.

---

## DEC-015. Terminal interna y comandos

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Fuera de la v1.  

**Prioridad:** Media

### Antecedentes

Se propuso una terminal interna con comandos como:

- `/nodes`
- `/projects`
- `/open [id]`
- `/create [tipo] [contenido]`
- `/delete [id]`
- `/search [texto]`

### Problema

Una terminal puede agilizar operaciones, pero también puede aumentar la dificultad de aprendizaje y crear riesgos si ejecuta comandos destructivos o interactúa con el sistema operativo.

### Alternativas

- No incluir terminal.
- Incluir una paleta de comandos visual.
- Crear una terminal interna limitada a las operaciones de Cantask.
- Incorporar comandos avanzados en una fase posterior.

### Preguntas pendientes

- ¿La terminal es una herramienta principal o secundaria?
- ¿Debe admitir únicamente comandos internos?
- ¿Qué operaciones requieren confirmación?
- ¿Puede ejecutar automatizaciones?
- ¿Debe permitir scripts o extensiones?
- ¿Cómo se evitan comandos ambiguos o destructivos?

### Propuesta de evaluación

Si se implementa, comenzar con comandos internos explícitos y acotados. No equiparar una terminal de Cantask con una shell del sistema operativo.

---

## DEC-016. Canvas y visualizaciones alternativas

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Fuera de la v1.  

**Prioridad:** Media

### Antecedentes

Cantask contempla un Canvas visual, un grafo interactivo y otras vistas de pensamientos y relaciones.

### Problema

No todos los usuarios ni todos los proyectos se benefician de una visualización de grafo. Un grafo demasiado denso puede dificultar la exploración.

### Alternativas

- Vista jerárquica como principal.
- Canvas como vista principal.
- Varias vistas sobre el mismo contenido.
- Vistas específicas según el propósito: jerarquía, relaciones, cronología o exploración.

### Preguntas pendientes

- ¿Las vistas modifican únicamente la presentación o también la estructura?
- ¿Qué elementos se pueden crear y editar directamente desde el Canvas?
- ¿Cómo se visualizan proyectos grandes?
- ¿Se guardan posiciones y distribuciones?
- ¿Cómo se navega entre vistas sin perder contexto?
- ¿Qué vista debe mostrarse al reabrir un proyecto?

### Propuesta de evaluación

Considerar las vistas como distintas formas de acceder al mismo contenido, no como copias independientes de los pensamientos.

---

## DEC-017. Métricas, estadísticas y logros

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Fuera de la v1.  

**Prioridad:** Media

### Antecedentes

El prototipo contemplaba:

- Total de proyectos.
- Total de pensamientos.
- Proyecto más activo.
- Vitalidad media.
- Logros automáticos por hitos.

### Conflicto

La visión rechaza los sistemas de productividad que inducen presión, competencia o culpa. Sin embargo, las estadísticas históricas pueden servir para comprender la evolución del propio sistema.

### Alternativas

- Eliminar estadísticas y logros.
- Conservar estadísticas descriptivas sin puntuaciones de productividad.
- Permitir estadísticas configurables.
- Mantener logros personales opcionales y sin castigos.
- Separar estadísticas de actividad y métricas de productividad.

### Preguntas pendientes

- ¿Qué información ayuda realmente al usuario?
- ¿Los logros reconocen hitos creativos o incentivan una frecuencia de uso?
- ¿Se pueden ocultar completamente?
- ¿Las métricas comparan al usuario consigo mismo o generan clasificaciones?
- ¿Qué significa «proyecto más activo»?
- ¿Cómo se evita convertir la vitalidad en una puntuación de éxito?

### Propuesta de evaluación

Evaluar cada métrica por su capacidad de aportar comprensión, no por su capacidad de aumentar el uso de Cantask.

Los logros no deben penalizar pausas, interrupciones ni períodos de inactividad.

---

## DEC-018. Jardín de nodos olvidados y mutación de tipos

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Fuera de la v1.  

**Prioridad:** Baja

### Antecedentes

Se han propuesto dos funciones experimentales:

- **Jardín de nodos olvidados:** reúne pensamientos poco relevantes para revisarlos, regarlos o archivarlos.
- **Mutación de tipos:** sugiere que un pensamiento podría encajar mejor en otro tipo.

El Jardín utilizaba históricamente `RelevanceScore < 0.2` como umbral inicial. Este valor no está aprobado.

### Preguntas pendientes

- ¿El Jardín se basa en antigüedad, relevancia, ausencia de relaciones o una combinación?
- ¿Regar significa aumentar relevancia manualmente?
- ¿Compostar significa archivar o iniciar una eliminación?
- ¿Puede un pensamiento aparecer en el Jardín sin perder su estado?
- ¿Cómo se explica una propuesta de cambio de tipo?
- ¿Qué sucede con los atributos incompatibles al cambiar de tipo?

### Propuesta de evaluación

Tratar ambas funciones como herramientas de exploración y mantenimiento voluntario. Ninguna debe cambiar automáticamente el contenido, tipo o estado de un pensamiento.

---

## DEC-019. Recursos, adjuntos y visor integrado

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Los recursos guardan una URL que se abre en el navegador externo.  

**Prioridad:** Alta

### Antecedentes

El tipo Resource contemplaba abrir URLs mediante un visor embebido o modal. La visión incluye una Biblioteca y herramientas de inspección.

### Problema

No todos los sitios permiten mostrarse dentro de una aplicación. Los archivos locales, enlaces externos, documentos y recursos multimedia también tienen requisitos diferentes.

### Alternativas

- Abrir todos los enlaces en el navegador externo.
- Intentar un visor integrado y recurrir al navegador externo cuando no sea viable.
- Utilizar visores específicos para tipos de archivo compatibles.
- Mantener un sistema de referencias con metadatos, sin copiar necesariamente el contenido externo.

### Preguntas pendientes

- ¿Qué formatos de archivo se admitirán?
- ¿Los archivos se copiarán al almacenamiento de Cantask o se referenciarán?
- ¿Cómo se gestionan enlaces rotos?
- ¿Se guardan títulos, descripciones y capturas?
- ¿Cómo se protege la aplicación frente a contenido externo no confiable?
- ¿Cómo se distingue un recurso externo de una copia local?

### Propuesta de evaluación

Definir una estrategia de recursos que no dependa de que todos los sitios web permitan incrustación.

---

## DEC-020. Importación, exportación y portabilidad

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Exportación JSON; sin importación en la v1.  

**Prioridad:** Alta

### Antecedentes

Se propuso importar y exportar datos en JSON, con posibilidades futuras de exportación a Markdown, HTML y OPML.

### Problema

La portabilidad afecta a la confianza del usuario y condiciona cómo se representan las relaciones, los adjuntos y el historial.

### Preguntas pendientes

- ¿JSON será el formato de intercambio inicial?
- ¿Se exportan proyectos archivados?
- ¿Se incluyen relaciones, versiones, adjuntos y estados visuales?
- ¿Cómo se manejan identificadores duplicados?
- ¿Cómo se valida una importación antes de aplicarla?
- ¿La importación combina datos o reemplaza los existentes?
- ¿Se necesitan exportaciones parciales?
- ¿Qué formatos facilitan la lectura sin Cantask?

### Propuesta de evaluación

Definir un formato de intercambio documentado y estable antes de depender de él para la persistencia interna. Importar no debe provocar pérdidas silenciosas.

---

## DEC-021. Privacidad, almacenamiento y funcionamiento local

**Estado:** Confirmado  
**Resolución v1 (2026-12-16):** La v1 es local y monousuario.  

**Prioridad:** Crítica

### Antecedentes

La visión favorece el control del usuario, la portabilidad y la posibilidad de funcionamiento local u offline. No se ha elegido todavía una arquitectura técnica.

### Preguntas pendientes

- ¿Cantask debe funcionar completamente sin conexión?
- ¿Qué funciones requieren Internet?
- ¿Dónde se guardan los datos principales?
- ¿Cómo se protegen los archivos y copias de seguridad?
- ¿Qué información puede enviarse a servicios externos?
- ¿Qué opciones de telemetría, si existen, se ofrecerán?
- ¿Cómo se exportan y eliminan los datos?
- ¿Qué comportamiento se espera ante un cierre inesperado o una corrupción de datos?

### Alternativas

- Aplicación local sin servicios remotos obligatorios.
- Aplicación local con integraciones remotas opcionales.
- Arquitectura híbrida con sincronización opcional.
- Servicio centrado en la nube.

### Criterio de evaluación

Comparar las alternativas por privacidad, autonomía, coste, recuperación de datos, facilidad de mantenimiento y compatibilidad con las funciones deseadas.

La elección debe preceder a la selección de tecnologías que puedan limitar la portabilidad o imponer dependencias difíciles de revertir.

---

## DEC-022. IA, modelos locales y automatización

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Sin IA en la v1.  

**Prioridad:** Media

### Antecedentes

La IA se contempla como una capacidad opcional para sugerir conexiones, resumir contexto, explorar pensamientos y asistir en determinadas tareas.

### Problema

Los modelos remotos, los modelos locales y los sistemas sin IA ofrecen distintos compromisos de calidad, coste, privacidad y consumo de recursos.

### Alternativas

- Núcleo sin IA y extensiones opcionales.
- Servicios de IA remotos configurables.
- Modelos locales cuando el equipo lo permita.
- Arquitectura que admita varios proveedores y modos de operación.

### Preguntas pendientes

- ¿Qué funciones justifican realmente utilizar IA?
- ¿Cuáles pueden funcionar con reglas convencionales?
- ¿Qué información se envía a un proveedor externo?
- ¿Cómo se controlan los costes?
- ¿Qué sucede cuando no hay conexión?
- ¿Cómo se distingue una inferencia de un dato confirmado?
- ¿Qué acciones requieren aprobación explícita?
- ¿Cómo se cambia de proveedor sin reconstruir el núcleo?

### Propuesta de evaluación

Mantener la IA separada del núcleo conceptual y evaluar cada uso por su beneficio concreto. Las operaciones esenciales de creación, edición, conservación y navegación no deben depender de ella.

---

## DEC-023. Sincronización y colaboración

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Sin sincronización ni colaboración.  

**Prioridad:** Baja

### Problema

La sincronización entre dispositivos y la colaboración entre usuarios pueden ampliar las posibilidades de Cantask, pero introducen conflictos de edición, privacidad y complejidad operativa.

### Preguntas pendientes

- ¿Cantask será inicialmente de uso individual?
- ¿La sincronización será opcional?
- ¿Cómo se resolverán modificaciones simultáneas?
- ¿Se compartirán proyectos completos o elementos seleccionados?
- ¿Qué permisos existirán?
- ¿Cómo se conservará la procedencia de cambios compartidos?

### Propuesta de evaluación

No diseñar la colaboración como requisito inicial sin identificar primero una necesidad real. Sin embargo, conviene evitar decisiones conceptuales que la hagan innecesariamente imposible.

---

## DEC-024. Música ambiental y personalización

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Fuera de la v1.  

**Prioridad:** Baja

### Antecedentes

Se propuso música ambiental adaptable al proyecto, su estado o el tipo de pensamiento.

### Preguntas pendientes

- ¿La música se considera parte esencial de la experiencia o una opción estética?
- ¿Se usarán archivos locales, recursos externos o integración con reproductores?
- ¿Qué permisos requiere?
- ¿Puede desactivarse por completo?
- ¿Debe reaccionar automáticamente al contexto?
- ¿Se podrán configurar ambientes por proyecto?

### Propuesta de evaluación

Mantener la idea en el inventario y posponer la implementación hasta que la experiencia central esté definida.

---

## DEC-025. Atajos de teclado y accesibilidad

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Esc cierra la ventana activa; Ctrl+F abre la búsqueda.  

**Prioridad:** Media

### Antecedentes

Se propusieron atajos como:

- `Ctrl+N`: crear.
- `Ctrl+E`: editar.
- `Ctrl+F`: buscar.
- `Ctrl+S`: guardar.
- `Esc`: cerrar o cancelar.

Estos atajos son ejemplos históricos; no se consideran aprobados en su asignación actual.

### Preguntas pendientes

- ¿Qué acciones necesitan atajos?
- ¿Cómo se evitan conflictos con el sistema operativo?
- ¿Cómo se adaptan los atajos a distintos sistemas y distribuciones de teclado?
- ¿Qué acciones requieren una selección previa?
- ¿Se pueden personalizar?
- ¿Cómo se mantiene la accesibilidad mediante teclado sin depender de gestos visuales?

### Propuesta de evaluación

Definir primero las acciones más frecuentes y sus contextos. Un atajo no debe ejecutar una acción destructiva sin una confirmación apropiada.

---

## DEC-026. Escritorio, ventanas y navegación

**Estado:** Confirmado  
**Resolución v1 (2026-12-16):** Flujo Login -> Menú de proyectos -> Escritorio con ventanas flotantes.  

**Prioridad:** Alta

### Antecedentes

La experiencia contempla un minimenu inicial, un avatar, ventanas flotantes, una barra superior, reloj, temas y persistencia del estado visual.

El prototipo anterior tuvo problemas con el arrastre, el centrado, la persistencia de posiciones y el orden de superposición.

### Problema

La metáfora de escritorio puede diferenciar a Cantask, pero también complicar la navegación, la adaptación a pantallas y la accesibilidad.

### Alternativas

- Interfaz convencional con paneles.
- Escritorio con ventanas flotantes.
- Interfaz híbrida que combina navegación estructurada y ventanas.
- Experiencia visual por capas, con una versión simplificada para pantallas pequeñas.

### Preguntas pendientes

- ¿Qué elementos son ventanas y cuáles son paneles permanentes?
- ¿Qué acciones deben estar disponibles siempre?
- ¿Qué estado se guarda al cerrar una ventana?
- ¿Cómo se maneja el foco de teclado?
- ¿Qué comportamiento existe al abrir varios proyectos?
- ¿Cómo se adapta la experiencia a distintas resoluciones?
- ¿La metáfora del escritorio mejora realmente la continuidad?

### Propuesta de evaluación

Evaluar la navegación por tareas reales antes de fijar la interfaz definitiva. La persistencia visual es importante, pero no debe impedir una navegación sencilla ni una recuperación fiable.

---

## DEC-027. Notificaciones, actividad y productividad

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Sin notificaciones en la v1.  

**Prioridad:** Alta

### Problema

Cantask necesita comunicar información útil sin convertirse en un sistema de vigilancia, obligaciones o productividad convencional.

### Aspectos que deben distinguirse

- Recordatorios de proyectos.
- Cambios de estado.
- Actividad reciente.
- Sugerencias de exploración.
- Métricas descriptivas.
- Alertas técnicas relacionadas con errores o recuperación de datos.

### Preguntas pendientes

- ¿Qué información necesita interrumpir al usuario?
- ¿Qué información puede esperar hasta que abra Cantask?
- ¿Cómo se configuran la frecuencia y la intensidad?
- ¿Cómo se silencian funciones concretas?
- ¿Qué datos se registran para mostrar actividad reciente?
- ¿Cómo se diferencia una alerta técnica importante de una sugerencia opcional?

### Propuesta de evaluación

Favorecer comunicaciones no intrusivas y bajo demanda. Las alertas críticas relacionadas con la integridad de los datos deben tratarse de manera distinta a los recordatorios creativos.

---

## DEC-028. Compatibilidad entre documentos y terminología

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Glosario como referencia de términos; la especificación v1 manda sobre los demás documentos.  

**Prioridad:** Alta

### Problema

Los documentos se han construido en etapas distintas y contienen términos históricos, propuestas nuevas y conceptos que todavía no tienen una definición única.

Ejemplos:

- Nodo frente a pensamiento.
- Vitalidad frente a actividad.
- Relevancia frente a prioridad.
- Registro fósil frente a historial.
- Estado del proyecto frente a ciclo vital.
- Archivo frente a eliminación.
- Relación frente a jerarquía.
- Proyecto activo frente a proyecto en crecimiento.

### Decisiones necesarias

1. Elegir un término canónico para cada concepto.

2. Conservar los términos históricos como alias documentales cuando ayuden a recuperar antecedentes.

3. Identificar las contradicciones entre documentos.

4. Registrar qué documento tiene autoridad sobre cada clase de información.

5. Actualizar documentos dependientes después de aceptar una decisión.

### Propuesta de jerarquía documental

- `CANTASK_VISION.md`: propósito, principios y límites de la experiencia.
- `CANTASK_FUNCTIONAL_SPEC.md`: inventario y comportamiento esperado de las funciones.
- `CANTASK_CORE.md`: modelo conceptual y reglas estructurales.
- `CANTASK_DECISIONS.md`: decisiones abiertas, alternativas, justificaciones y cambios.
- `CANTASK_ROADMAP.md`: secuencia de trabajo y etapas de desarrollo.

Ningún documento debe utilizarse para modificar silenciosamente una decisión registrada en otro.

---

## DEC-050. Stack

**Estado:** Confirmado  
Godot + C# (.NET) en Windows, sobre el código ya existente en el repositorio.

## DEC-051. Almacenamiento

**Estado:** Propuesto  
Archivo JSON local con escritura segura, detrás de `IRepositorio`. Revisar si el volumen de datos lo vuelve lento.

---

# 6. Decisiones transversales que deben resolverse primero

Algunas cuestiones dependen de otras y no conviene resolverlas de forma aislada.

## 6.1. Relevancia, actividad y vitalidad

La decisión sobre `RelevanceScore` afecta a:

- La vitalidad de los proyectos.
- El foco actual.
- La Serendipia.
- El Jardín de nodos olvidados.
- Los recordatorios.
- Las estadísticas.
- Las sugerencias de IA.

Por tanto, no conviene aprobar umbrales o fórmulas definitivas antes de aclarar qué representa cada métrica.

## 6.2. Pertenencia, relaciones y eliminación

La pertenencia de pensamientos a proyectos condiciona:

- La eliminación de proyectos.
- La conservación de pensamientos compartidos.
- La exportación.
- Las relaciones entre proyectos.
- El archivado.
- La representación visual.

Estas decisiones deben tratarse como un conjunto.

## 6.3. Historial y privacidad

La memoria histórica, el seguimiento de aplicaciones y la IA pueden necesitar datos diferentes.

Antes de registrar automáticamente cualquier actividad, hay que definir:

- Qué se registra.
- Con qué finalidad.
- Durante cuánto tiempo.
- Quién puede acceder.
- Cómo se puede desactivar, exportar o eliminar.

## 6.4. Escritorio y continuidad

La interfaz y la persistencia visual deben diseñarse en conjunto. Guardar ventanas, posiciones y selecciones solo tiene valor si esa información ayuda realmente a recuperar el contexto.

## 6.5. Núcleo e IA

La IA debe operar sobre conceptos definidos y datos controlados. No debe convertirse en la fuente de verdad de los pensamientos, las relaciones o los estados del proyecto.

---

# 7. Orden recomendado para resolver las decisiones

Este orden es una propuesta de trabajo, no un compromiso definitivo de implementación.

### Etapa A. Fundamentos

1. DEC-001: alcance de la primera versión.

2. DEC-002: tipos de pensamiento.

3. DEC-006: pertenencia a proyectos.

4. DEC-007: jerarquía y relaciones.

5. DEC-008: archivo y eliminación.

6. DEC-021: privacidad y almacenamiento.

**Resultado esperado:** un núcleo conceptual suficientemente estable para orientar el diseño lógico.

### Etapa B. Comportamiento del sistema

7. DEC-003: prioridad y relevancia.

8. DEC-004: estados y vitalidad.

9. DEC-005: recordatorios.

10. DEC-009: historial y versiones.
11. DEC-010: continuidad del espacio de trabajo.
12. DEC-020: importación y exportación.

**Resultado esperado:** reglas coherentes sobre cómo evoluciona, se recupera y conserva la información.

### Etapa C. Experiencia de usuario

13. DEC-026: escritorio y navegación.
14. DEC-011: avatar.
15. DEC-025: atajos y accesibilidad.
16. DEC-013: notas, Diario y memoria.
17. DEC-019: recursos y Biblioteca.

**Resultado esperado:** una experiencia básica definida sin depender de las funciones experimentales.

### Etapa D. Exploración y expansión

18. DEC-014: Serendipia y Eco.
19. DEC-015: terminal.

20. DEC-016: Canvas.
21. DEC-017: estadísticas y logros.
22. DEC-018: Jardín y mutación.
23. DEC-012: seguimiento de aplicaciones.
24. DEC-022: IA y automatización.
25. DEC-023: sincronización.
26. DEC-024: música ambiental.
27. DEC-027: notificaciones y productividad.
28. DEC-028: reconciliación terminológica final.

El orden podrá modificarse según las necesidades que aparezcan al resolver las primeras decisiones.

---

# 8. Plantilla para registrar una decisión

Utilizar esta plantilla para cada decisión importante nueva.

## DEC-XXX. [Título de la decisión]

**Estado:** Pendiente / Propuesto / Confirmado / En evaluación / Aplazado / Descartado / Reemplazado  

**Fecha:** AAAA-MM-DD  

**Prioridad:** Crítica / Alta / Media / Baja  

**Documentos relacionados:**  

**Decisiones relacionadas:**  

### Contexto

¿Qué problema, contradicción o necesidad exige decidir?

### Opciones consideradas

**Opción A**

- Ventajas:
- Desventajas:
- Consecuencias:

**Opción B**

- Ventajas:
- Desventajas:
- Consecuencias:

**Otras opciones**, cuando sean relevantes.

### Decisión adoptada

¿Qué se ha decidido exactamente?

Si sigue pendiente, dejar esta sección sin una decisión definitiva.

### Justificación

¿Por qué se elige esta opción y qué alternativas se descartan?

### Consecuencias

- Efectos sobre el modelo conceptual.
- Efectos sobre las funciones.
- Efectos sobre la experiencia.
- Dependencias y riesgos.
- Trabajo que se vuelve necesario.

### Confianza

Alta / Media / Baja, acompañada de una breve justificación.

### Condiciones de revisión

¿Qué nueva información justificaría reconsiderar esta decisión?

### Historial

- Fecha y cambio.
- Motivo.
- Decisión anterior, si corresponde.

---

# 9. Registro de cambios de este documento

| Versión | Cambio |
|---|---|
| 0.1 | Creación del registro de decisiones, identificación de 28 áreas pendientes y propuesta de orden de resolución. |

Los cambios futuros deberán actualizar este registro sin borrar los antecedentes relevantes.

---

# 10. Criterios para considerar completo este documento

Este documento no necesita tener todas sus decisiones resueltas para considerarse útil.

Su primera etapa se considerará cumplida cuando:

- Las principales contradicciones históricas estén identificadas.
- Las decisiones críticas tengan alternativas comprensibles.
- Se distingan las propuestas de las decisiones aceptadas.
- Las dependencias entre decisiones estén documentadas.
- Exista un procedimiento para registrar cambios.
- Ninguna función histórica importante se haya perdido por omisión.

El documento evolucionará a medida que se aprueben decisiones. Cuando una decisión quede confirmada, deberá reflejarse también en el documento funcional o conceptual correspondiente.



---

# PARTE II — DECISIONES DE CANTIME

## A.1. Propósito del anexo

Este anexo incorpora al registro de decisiones las cuestiones que surgen de la integración funcional de CanTime con Cantask.

Su incorporación no modifica, reemplaza ni resuelve ninguna de las decisiones DEC-001 a DEC-028. Los identificadores de este anexo continúan a partir de DEC-029 para evitar colisiones con el registro original.

CanTime contempla la gestión de actividades, el registro del tiempo, la consulta del historial temporal, el control de gastos, las estadísticas y una posible integración con Telegram. También se ha planteado la recuperación de información recibida por Telegram durante períodos en los que el proceso correspondiente no estaba funcionando.

Estas funciones deben definirse sin asumir una arquitectura técnica concreta y sin confundir el registro de actividad con productividad, cumplimiento u obligación.

**Regla de interpretación:** vale el estado indicado en cada decisión. La descripción de una función histórica no implica que todos sus detalles estén confirmados.

## A.2. Índice de decisiones añadidas

Las filas están en el índice único de la sección 4.

La prioridad indica el orden recomendado para resolver las cuestiones, no la importancia permanente de cada función. Una prioridad baja o una decisión aplazada no implica que la función se haya descartado.

---

## A.3. Registro detallado de decisiones

## DEC-029. Alcance e identidad funcional de CanTime

**Estado:** Confirmado  
**Resolución v1 (2026-12-16):** CanTime es un módulo de la aplicación Cantask (un solo producto).  
**Prioridad:** Crítica  
**Documentos relacionados:** Especificación funcional, visión, núcleo conceptual y roadmap.

### Contexto

CanTime se contempla como un subsistema dedicado a registrar y consultar información temporal y económica. Sus funciones históricas incluyen un cronómetro, categorías de actividad, historial, gastos, estadísticas e integración con Telegram.

Debe determinarse cómo se relaciona con Cantask sin convertirlo automáticamente en un sistema convencional de productividad ni obligar a que todos los registros estén vinculados a proyectos.

### Alternativas consideradas

**Opción A. CanTime como módulo interno de Cantask.**

- Ventajas: experiencia unificada y posibilidad de relacionar información.
- Desventajas: mayor acoplamiento entre las funciones temporales y el núcleo de pensamientos.

**Opción B. CanTime como subsistema separado dentro de la misma aplicación.**

- Ventajas: permite mantener responsabilidades y modelos conceptuales diferenciados.
- Desventajas: exige definir las interfaces entre ambos subsistemas.

**Opción C. CanTime como componente independiente con integración opcional.**

- Ventajas: mayor independencia funcional y posibilidad de evolucionar por separado.
- Desventajas: puede requerir mecanismos adicionales de comunicación y sincronización.

### Preguntas pendientes

- ¿CanTime será siempre parte de Cantask o podrá funcionar de manera independiente?
- ¿El registro de actividades será una función central o un módulo opcional?
- ¿Qué información puede utilizarse sin abrir Cantask?
- ¿Qué funciones deben estar disponibles sin conexión?
- ¿Qué datos serán compartidos entre ambos subsistemas?
- ¿Cómo se conserva la identidad de los registros si la arquitectura cambia?
- ¿Qué ocurre si CanTime no está disponible, pero Cantask sí?

### Criterio de cierre

Definir la responsabilidad funcional de CanTime, su relación con el núcleo de Cantask y los límites de dependencia entre ambos, sin elegir prematuramente una tecnología.

---

## DEC-030. Modos de interfaz y continuidad visual

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Sin modo compacto independiente en la v1.  
**Prioridad:** Alta

### Antecedentes

Se han contemplado dos modos de interfaz:

- **Modo compacto:** una interfaz reducida, similar a un minirreproductor o elemento flotante, para consultar el estado y controlar el cronómetro.
- **Modo ampliado:** una interfaz con apartados específicos para Actividad, Historial, Gastos y Estadísticas.

### Problema

La interfaz compacta debe permitir un acceso rápido, mientras que la ampliada debe ofrecer suficiente espacio para revisar y corregir información. La transición entre ambas no debería interrumpir el registro temporal ni perder el contexto visual innecesariamente.

### Alternativas consideradas

- Mantener ambos modos con funciones diferenciadas.
- Utilizar una única interfaz adaptable al espacio disponible.
- Mantener el modo compacto como acceso rápido y el ampliado como espacio principal de gestión.
- Permitir personalizar qué información aparece en el modo compacto.

### Preguntas pendientes

- ¿Qué información debe aparecer siempre en el modo compacto?
- ¿Qué controles de actividad están disponibles sin abrir el modo ampliado?
- ¿El cambio de modo conserva la actividad seleccionada y el estado del cronómetro?
- ¿Se recuerda el último modo utilizado?
- ¿El elemento compacto puede permanecer visible mientras se utilizan otras aplicaciones?
- ¿Cómo se comporta en distintas resoluciones y escalas de pantalla?
- ¿Cómo se evita que el modo compacto oculte información importante?
- ¿Qué funciones deben seguir disponibles mediante teclado?

### Criterio de cierre

Definir las responsabilidades de ambos modos y las reglas de continuidad entre ellos antes de fijar la distribución visual definitiva.

---

## DEC-031. Modelo de actividades y categorías

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Seis categorías históricas, editables, ampliables y archivables.  
**Prioridad:** Alta

### Antecedentes

El inventario histórico de CanTime contempla las siguientes actividades:

- Trabajando.
- Transporte.
- Comiendo.
- Durmiendo.
- Descansando.
- Ocio.

Estas categorías representan ejemplos de actividades registrables. Su presencia en el inventario no determina por sí sola si serán categorías fijas, editables o ampliables.

### Problema

Las actividades necesitan una identidad estable para poder relacionarse con intervalos de tiempo, consultas históricas y estadísticas. Al mismo tiempo, el sistema puede necesitar categorías personalizadas.

### Alternativas consideradas

**Opción A. Categorías fijas.**

- Ventajas: clasificación sencilla y resultados estadísticos uniformes.
- Desventajas: menor flexibilidad para adaptarse a las actividades del usuario.

**Opción B. Categorías personalizables.**

- Ventajas: permite adaptar el sistema a distintas rutinas y necesidades.
- Desventajas: dificulta comparar estadísticas si cambian los nombres o significados.

**Opción C. Categorías iniciales predefinidas y categorías adicionales opcionales.**

- Ventajas: combina una base común con flexibilidad.
- Desventajas: requiere definir reglas para la clasificación y las modificaciones posteriores.

### Preguntas pendientes

- ¿Las categorías históricas se conservarán con esos nombres?
- ¿El usuario podrá crear, renombrar, ocultar o archivar categorías?
- ¿Qué sucede con los registros históricos si una categoría cambia de nombre?
- ¿Se pueden combinar o dividir categorías sin modificar silenciosamente los registros anteriores?
- ¿Una actividad puede pertenecer a varias categorías?
- ¿Existirán actividades temporales o personalizadas?
- ¿Qué significa exactamente una actividad sin categoría?
- ¿Se permitirá registrar actividades simultáneas?

### Criterio de cierre

Definir la identidad de las actividades, sus atributos, sus reglas de clasificación y las consecuencias de modificar categorías ya utilizadas.

---

## DEC-032. Ciclo de vida del cronómetro

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Un cronómetro activo; iniciar, cambiar, pausar, reanudar y finalizar. El responsable pidió una solución segura basada en marcas de tiempo.  
**Prioridad:** Crítica

### Contexto

El cronómetro debe permitir iniciar, pausar, reanudar y finalizar el registro de una actividad. También debe conservar el estado necesario para continuar después de cerrar o reabrir la interfaz.

### Problema

Un cronómetro aparentemente sencillo puede generar inconsistencias si la aplicación se cierra, el equipo se suspende, se modifica la actividad o se interrumpe la conexión con una interfaz externa.

También debe diferenciarse el tiempo transcurrido de un intervalo de la cantidad de tiempo que finalmente se considera registrada.

### Alternativas consideradas

- Permitir un único cronómetro activo global.
- Permitir varios registros simultáneos.
- Mantener un único cronómetro activo y permitir corregir posteriormente el historial.
- Separar el tiempo transcurrido, el tiempo pausado y el tiempo efectivamente contabilizado.

### Preguntas pendientes

- ¿Puede existir más de una actividad en curso?
- ¿Cambiar de actividad finaliza automáticamente la anterior?
- ¿Una pausa crea un intervalo separado o mantiene un registro continuo con interrupciones?
- ¿Se conserva el estado del cronómetro al cerrar la aplicación?
- ¿Qué sucede si el sistema se apaga inesperadamente?
- ¿Cómo se contabiliza el tiempo durante suspensión o hibernación del equipo?
- ¿Se permite finalizar una actividad con una hora anterior?
- ¿Qué sucede si el usuario inicia una actividad cuando ya existe otra activa?
- ¿Qué precisión temporal se necesita?
- ¿Cómo se distingue una actividad en curso de una actividad cuyo estado no pudo verificarse?

### Criterio de cierre

Definir formalmente los estados del cronómetro, sus transiciones válidas y el tratamiento de interrupciones antes de implementar el registro temporal.

---

## DEC-033. Reconstrucción de intervalos y recuperación temporal

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** La duración se calcula por marcas de tiempo; al volver se puede corregir. No se inventan intervalos.  
**Prioridad:** Crítica

### Antecedentes

Se ha contemplado recuperar mensajes de Telegram enviados mientras el bot o el proceso correspondiente estaba apagado. Los mensajes recuperados deben conservar sus marcas de tiempo originales y evitar duplicados.

También se ha planteado reconstruir el historial temporal a partir de los datos disponibles, sin inventar intervalos que no puedan justificarse.

### Problema

Un conjunto de mensajes puede permitir conocer que una actividad comenzó o terminó en determinado momento, pero no necesariamente permite reconstruir todo lo ocurrido entre esos momentos.

Por ejemplo, un mensaje de inicio y otro de finalización pueden establecer los límites de un intervalo, pero no demuestran por sí solos que no hubo interrupciones intermedias.

### Alternativas consideradas

- Reconstruir únicamente los acontecimientos explícitamente registrados.
- Inferir intervalos cuando exista evidencia suficiente y documentada.
- Permitir que el usuario complete manualmente los períodos desconocidos.
- Combinar reconstrucción verificable, inferencias identificadas y correcciones manuales.

### Preguntas pendientes

- ¿Qué tipos de mensajes constituyen evidencia válida para reconstruir un registro?
- ¿Cómo se distinguen los acontecimientos confirmados de los inferidos?
- ¿Qué sucede cuando faltan mensajes intermedios?
- ¿Cómo se identifican mensajes repetidos?
- ¿Cómo se procesan mensajes recibidos fuera de orden?
- ¿Qué sucede si dos mensajes contradictorios tienen marcas de tiempo diferentes?
- ¿Se permiten intervalos incompletos con inicio o final desconocido?
- ¿Cómo se representa un período cuya duración no puede determinarse con certeza?
- ¿Cómo se informa al usuario de las limitaciones de una reconstrucción?
- ¿Puede el usuario aceptar, corregir o descartar una reconstrucción propuesta?

### Criterio de cierre

Toda reconstrucción debe conservar la procedencia de los datos y distinguir explícitamente lo conocido, lo inferido y lo desconocido. No se deben fabricar intervalos para completar artificialmente un historial.

---

## DEC-034. Historial, correcciones y solapamientos

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Editar y anular; sin solapamientos; sin historial de valores anteriores.  
**Prioridad:** Alta

### Contexto

El historial debe permitir consultar los registros temporales por períodos y revisar las actividades registradas. También puede ser necesario corregir errores después de que un intervalo haya terminado.

### Problema

Las correcciones retroactivas pueden modificar los resultados de estadísticas y producir solapamientos entre actividades.

### Alternativas consideradas

- Permitir únicamente editar la actividad y la descripción.
- Permitir modificar inicio y finalización.
- Permitir dividir, unir o eliminar registros con confirmación.
- Mantener un historial de correcciones para conservar la procedencia de los cambios.

### Preguntas pendientes

- ¿Qué campos puede modificar el usuario?
- ¿Se permite dividir un intervalo en varios registros?
- ¿Se permite unir intervalos contiguos?
- ¿Qué ocurre si dos intervalos se solapan?
- ¿Se permiten huecos sin actividad registrada?
- ¿Los intervalos simultáneos se consideran válidos?
- ¿Una corrección recalcula inmediatamente las estadísticas?
- ¿Se conservan los valores anteriores de un registro corregido?
- ¿Qué ocurre al modificar una actividad utilizada en muchos registros?
- ¿Se puede eliminar un registro sin borrar su historial de cambios?

### Criterio de cierre

Definir las reglas de integridad temporal y el comportamiento de las correcciones sin impedir la rectificación deliberada de errores.

---

## DEC-035. Registro y clasificación de gastos

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Importe, descripción y fecha, incluidas fechas pasadas. Moneda MXN (confirmada). Sin categorías de gasto.  
**Prioridad:** Alta

### Antecedentes

CanTime contempla registrar gastos mediante, al menos, un importe, una descripción y una fecha. También se ha considerado permitir introducir gastos correspondientes a fechas anteriores.

### Problema

Un registro económico necesita reglas claras para evitar errores de fecha, importe o interpretación. La función de gastos no debe confundirse automáticamente con un sistema contable completo.

### Alternativas consideradas

- Registrar únicamente importe, descripción y fecha.
- Añadir categorías y notas opcionales.
- Incorporar moneda, método de pago y otros atributos cuando exista una necesidad.
- Mantener el registro básico y ampliar el modelo de manera gradual.

### Preguntas pendientes

- ¿Qué moneda se utilizará inicialmente?
- ¿Se admitirán varias monedas?
- ¿Cómo se representarán importes con decimales?
- ¿La fecha del gasto será independiente de la fecha de creación del registro?
- ¿Se podrán editar gastos históricos?
- ¿Se permitirán gastos recurrentes?
- ¿Existirán categorías personalizables?
- ¿Se podrán asociar gastos con actividades o proyectos?
- ¿Cómo se distinguirá un gasto de un reembolso o una corrección?
- ¿Se permitirá eliminar un gasto y conservar evidencia de la modificación?
- ¿Qué información debe aparecer en los resúmenes y estadísticas?
- ¿Se contemplan ingresos o el alcance se limita a gastos?

### Criterio de cierre

Definir el modelo mínimo del gasto, sus reglas de validación y los límites de las funciones económicas. No asumir que se requiere un sistema de presupuestos, contabilidad o administración financiera completo.

---

## DEC-036. Integración con Telegram y comandos

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Prioridad baja, posterior a la v1. Confirmado: comandos de texto y actualización periódica cuando esté activo.  
**Prioridad:** Baja

### Antecedentes

Se han contemplado los siguientes comandos históricos:

- `/estado`
- `/historial hoy`
- `/estadisticas hoy`
- `/actividad`
- `/gasto`
- `/ayuda`

También se ha considerado el uso de botones y menús para facilitar la interacción.

### Problema

Telegram puede funcionar como interfaz de consulta y registro, pero deben definirse las operaciones permitidas, la validación de entradas y la relación entre los mensajes y el estado de CanTime.

### Alternativas consideradas

- Utilizar únicamente comandos de texto.
- Utilizar botones y menús.
- Combinar comandos, botones y mensajes guiados.
- Limitar inicialmente Telegram a consultar el estado y registrar operaciones básicas.

### Preguntas pendientes

- ¿Se conservarán los comandos históricos y sus nombres?
- ¿Qué parámetros admite cada comando?
- ¿Cómo se solicita una fecha anterior?
- ¿Cómo se desambiguan nombres de actividades?
- ¿Qué confirmación requieren las operaciones destructivas?
- ¿Cómo se informa de errores de entrada?
- ¿Qué operaciones pueden realizarse sin acceder a la aplicación principal?
- ¿Cómo se evita que un mensaje repetido registre dos veces un gasto o una actividad?
- ¿Qué ocurre si la aplicación principal y Telegram intentan modificar el mismo registro?
- ¿Qué información se devuelve en cada respuesta?
- ¿Cómo se gestionan los comandos desconocidos?
- ¿Qué funciones deben seguir disponibles cuando CanTime está cerrado?

### Criterio de cierre

Definir el contrato funcional de la integración, los comandos, sus parámetros, sus respuestas y las reglas para evitar duplicados o modificaciones ambiguas.

---

## DEC-037. Privacidad, permisos y operación de Telegram

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Se resuelve con Telegram. El responsable gestiona sus credenciales aparte.  
**Prioridad:** Baja

### Contexto

Telegram puede transmitir información sobre actividades personales, gastos y horarios. Además, una integración que admite operaciones de escritura puede modificar el historial del usuario.

### Problema

La comodidad de registrar datos desde una conversación debe equilibrarse con la privacidad y el control de acceso.

### Alternativas consideradas

- Permitir el acceso únicamente a una identidad autorizada.
- Incorporar controles adicionales para operaciones sensibles.
- Limitar las operaciones disponibles mediante Telegram.
- Permitir desactivar la integración por completo sin afectar al funcionamiento local de CanTime.

### Preguntas pendientes

- ¿Qué identidad o identidades pueden utilizar el bot?
- ¿Cómo se autoriza una nueva identidad?
- ¿Qué sucede si se pierde el acceso a la cuenta autorizada?
- ¿Qué datos personales aparecen en las respuestas?
- ¿Qué operaciones requieren confirmación adicional?
- ¿Cómo se almacenan y protegen las credenciales?
- ¿Qué información permanece en Telegram y qué información se conserva localmente?
- ¿Cómo se revoca el acceso?
- ¿Qué sucede si la integración deja de estar disponible?
- ¿Cómo se evita que una persona no autorizada consulte gastos o actividades?
- ¿Se necesita un registro de operaciones realizadas desde Telegram?

### Criterio de cierre

Definir el modelo de acceso, los límites de información expuesta y los mecanismos de revocación antes de considerar operativa la integración.

---

## DEC-038. Estadísticas temporales y criterios de cálculo

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Solo totales por categoría y periodo.  
**Prioridad:** Alta

### Antecedentes

CanTime contempla estadísticas sobre el tiempo registrado y su distribución entre actividades. También se han planteado consultas por períodos como hoy, ayer, semana y mes.

### Problema

Las estadísticas pueden ofrecer comprensión sobre el uso del tiempo, pero sus resultados dependen de cómo se traten los intervalos incompletos, las pausas, los solapamientos y los registros corregidos.

### Alternativas consideradas

- Mostrar únicamente duraciones acumuladas por actividad.
- Añadir distribución porcentual y comparaciones entre períodos.
- Permitir filtros por actividad y fecha.
- Incorporar estadísticas adicionales de manera gradual, según su utilidad.

### Preguntas pendientes

- ¿Qué métricas son necesarias en la primera versión?
- ¿Cómo se calcula el tiempo de una actividad que atraviesa dos días?
- ¿Cómo se tratan los intervalos parcialmente conocidos?
- ¿Se excluyen los períodos sin datos de los porcentajes?
- ¿Cómo se contabilizan las actividades simultáneas?
- ¿Qué ocurre cuando se corrige un registro antiguo?
- ¿Se permiten comparaciones con períodos anteriores?
- ¿Qué significa exactamente el total de tiempo registrado?
- ¿Se distingue entre tiempo transcurrido, tiempo pausado y tiempo contabilizado?
- ¿Se pueden ocultar métricas que el usuario no encuentre útiles?
- ¿Cómo se evita presentar las estadísticas como una calificación de productividad?

### Criterio de cierre

Definir cada métrica mediante una regla verificable y comunicar las limitaciones de los datos. Las estadísticas deben describir los registros disponibles, no atribuir automáticamente valor, éxito o productividad a una actividad.

---

## DEC-039. Relación entre tiempo, proyectos y pensamientos

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Sin vínculos entre tiempo, proyectos y pensamientos en la v1.  
**Prioridad:** Media

### Contexto

Se ha planteado una posible integración futura entre los registros temporales de CanTime y los proyectos o pensamientos de Cantask.

Por ejemplo, un período de trabajo podría asociarse con un proyecto, mientras que una actividad cotidiana podría permanecer independiente.

### Problema

La asociación puede aportar contexto, pero hacerla obligatoria aumentaría el trabajo necesario para registrar actividades y podría contradecir el principio de captura sencilla.

### Alternativas consideradas

- Mantener los registros temporales independientes.
- Permitir asociaciones manuales opcionales.
- Proponer asociaciones contextuales sin confirmarlas automáticamente.
- Incorporar relaciones más avanzadas en una fase posterior.

### Preguntas pendientes

- ¿Un intervalo puede relacionarse con varios proyectos?
- ¿Puede una actividad estar vinculada a un pensamiento?
- ¿La relación es una propiedad del registro o una entidad independiente?
- ¿Qué sucede al archivar o eliminar el proyecto relacionado?
- ¿Se puede cambiar la asociación sin modificar el intervalo temporal?
- ¿Cómo se evitan contabilizaciones duplicadas?
- ¿Se permitirán sugerencias automáticas de asociación?
- ¿Cómo se distinguirán las relaciones confirmadas de las propuestas por IA?
- ¿Debe esta función formar parte de la primera versión?

### Criterio de cierre

Mantener la independencia de los registros temporales y permitir que la asociación con proyectos o pensamientos se incorpore cuando exista una necesidad concreta. No asumir que todos los registros deben pertenecer a un proyecto.

---

## DEC-040. Persistencia e integridad del registro temporal

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** JSON local con escritura segura y copia .bak.  
**Prioridad:** Crítica

### Contexto

CanTime debe conservar el estado del cronómetro, las actividades registradas, el historial y los gastos. Los datos deben seguir siendo coherentes después de cerrar la interfaz, reiniciar el equipo o experimentar un fallo.

### Problema

Una interfaz puede mostrar un cronómetro aparentemente correcto sin que el estado subyacente se haya conservado de forma fiable.

### Alternativas consideradas

- Guardar el estado en cada transición importante.
- Mantener un estado persistente y reconstruir la duración a partir de marcas de tiempo.
- Combinar persistencia de acontecimientos con recuperación del estado.
- Definir mecanismos de recuperación que permitan detectar registros incompletos.

### Preguntas pendientes

- ¿Qué información debe guardarse inmediatamente?
- ¿Cómo se detecta un intervalo sin finalizar?
- ¿Qué ocurre si el sistema se cierra durante una escritura?
- ¿Cómo se comprueba la integridad de los registros?
- ¿Cómo se recuperan los datos después de un cierre inesperado?
- ¿Se requieren copias de seguridad automáticas?
- ¿Cómo se restauran los registros sin crear duplicados?
- ¿Qué comportamiento se espera ante datos corruptos?
- ¿Qué información necesita conservarse para reconstruir un cronómetro activo?
- ¿Cómo se garantiza que una corrección no deje estadísticas inconsistentes?

### Criterio de cierre

Definir los requisitos de persistencia, recuperación y consistencia antes de elegir la tecnología de almacenamiento. La duración mostrada no debe depender exclusivamente de que la interfaz permanezca abierta.

---

## DEC-041. Fechas, zonas horarias y períodos de consulta

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Instantes en UTC, presentación en hora local, semana desde el lunes.  
**Prioridad:** Alta

### Contexto

CanTime necesita registrar acontecimientos temporales y permitir consultas por períodos como hoy, ayer, semana y mes. También debe admitir la recuperación de acontecimientos recibidos posteriormente, pero ocurridos en el pasado.

### Problema

La fecha de recepción de un mensaje no siempre coincide con la fecha del acontecimiento que describe. Además, los cambios de zona horaria pueden modificar la interpretación de los límites diarios.

### Alternativas consideradas

- Utilizar la hora local del dispositivo para la presentación.
- Conservar marcas de tiempo que permitan ordenar acontecimientos independientemente de la presentación.
- Mantener separadas la fecha del acontecimiento, la fecha de registro y la fecha de modificación.
- Permitir correcciones manuales de fecha cuando sea necesario.

### Preguntas pendientes

- ¿Qué zona horaria determina el inicio y el final de un día?
- ¿Cómo se definen las semanas?
- ¿Cómo se tratan los cambios de horario estacional cuando corresponda?
- ¿Qué fecha se utiliza para un mensaje recibido tarde?
- ¿Cómo se representan las fechas desconocidas o incompletas?
- ¿Cómo se manejan acontecimientos registrados en otra zona horaria?
- ¿Se permite corregir la fecha original de un gasto o intervalo?
- ¿Cómo se evita que un cambio de zona horaria altere indebidamente la duración real de un intervalo?

### Criterio de cierre

Definir de forma consistente el tratamiento de las marcas de tiempo y los períodos de consulta, distinguiendo cuándo ocurrió un acontecimiento, cuándo fue registrado y cuándo fue modificado.

---

## DEC-042. Alcance de la primera versión de CanTime

**Estado:** Confirmado  
**Resolución v1 (2026-12-16):** CanTime entra en la v1 única; ver DEC-001.  
**Prioridad:** Crítica

### Contexto

CanTime contempla varias áreas funcionales: cronómetro, actividades, historial, gastos, estadísticas, Telegram y recuperación de mensajes.

Implementarlas simultáneamente podría dificultar la validación del registro temporal y la detección de errores de integridad.

### Alternativas consideradas

**Opción A. Comenzar con el registro temporal básico.**

- Ventajas: permite validar las actividades, los intervalos y la persistencia.
- Desventajas: posterga otras funciones visibles.

**Opción B. Incluir desde el principio la interfaz ampliada, los gastos y las estadísticas básicas.**

- Ventajas: permite evaluar una experiencia más completa.
- Desventajas: amplía las necesidades de validación y diseño.

**Opción C. Incorporar desde el inicio la integración completa con Telegram.**

- Ventajas: permite registrar y consultar información desde una interfaz externa.
- Desventajas: añade dependencias de acceso, comunicación, recuperación y seguridad.

**Opción D. Desarrollar CanTime por capas.**

- Ventajas: permite validar cada conjunto de funciones antes de añadir el siguiente.
- Desventajas: exige planificar las dependencias entre etapas.

### Preguntas pendientes

- ¿Qué operaciones mínimas hacen útil a CanTime?
- ¿Qué debe funcionar sin conexión?
- ¿El modo compacto es imprescindible para la primera versión?
- ¿Los gastos son una función inicial o posterior?
- ¿Qué estadísticas básicas son realmente necesarias?
- ¿Telegram es un requisito inicial o una ampliación?
- ¿La recuperación de mensajes pendientes debe estar presente desde la primera integración con Telegram?
- ¿Qué pruebas deben superarse antes de incorporar funciones adicionales?

### Criterio de cierre

Definir el alcance inicial mediante capacidades verificables, sin eliminar las funciones históricas que queden fuera de esa etapa. Las funciones pendientes deben conservarse en el inventario y en el roadmap.

---

## DEC-043. Correcciones, auditoría y procedencia de registros

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Anular en lugar de borrar; sin auditoría en la v1.  
**Prioridad:** Alta

### Contexto

CanTime puede recibir datos desde distintas vías: interfaz principal, cronómetro, comandos de Telegram y recuperación de mensajes. Los registros también pueden corregirse posteriormente.

### Problema

Si una misma operación llega por distintas vías o un usuario modifica un dato, puede resultar difícil determinar qué ocurrió originalmente y por qué cambió el resultado de una estadística.

### Alternativas consideradas

- Conservar únicamente el estado actual de cada registro.
- Mantener un historial limitado de cambios.
- Conservar acontecimientos originales y correcciones como operaciones diferenciadas.
- Combinar un registro actual con información de procedencia suficiente para resolver errores.

### Preguntas pendientes

- ¿Qué cambios requieren conservar un antecedente?
- ¿Se registra el origen de cada operación?
- ¿Cómo se identifican las operaciones recibidas desde Telegram?
- ¿Cómo se relacionan una reconstrucción y sus mensajes de origen?
- ¿Se conservan los valores anteriores al editar un gasto?
- ¿Cómo se corrige un registro duplicado?
- ¿Qué información puede consultar el usuario?
- ¿Durante cuánto tiempo se conserva el historial de cambios?
- ¿Cómo se concilia la trazabilidad con el derecho del usuario a eliminar información?
- ¿Qué operaciones pueden revertirse?

### Criterio de cierre

Definir la información mínima necesaria para explicar el origen de un registro y sus modificaciones, sin convertir cada interacción en un sistema de vigilancia ni conservar datos innecesarios.

---

## DEC-044. Integración documental y terminológica entre Cantask y CanTime

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Un solo glosario y un solo conjunto de documentos.  
**Prioridad:** Alta

### Contexto

La incorporación de CanTime afecta a la especificación funcional, las decisiones pendientes, el modelo conceptual y la planificación del proyecto.

La integración documental debe conservar las diferencias entre ambos subsistemas y evitar que una función de CanTime se interprete como una decisión ya aprobada sobre Cantask.

### Problema

Los documentos pueden utilizar términos parecidos con significados diferentes. Por ejemplo, el tiempo registrado, la actividad de una persona, la actividad de un proyecto y la relevancia de un pensamiento no representan necesariamente la misma información.

### Decisiones necesarias

- Determinar qué documento describe cada función de CanTime.
- Identificar qué decisiones de Cantask pueden verse afectadas por la integración.
- Mantener las decisiones pendientes separadas de las decisiones confirmadas.
- Registrar dependencias entre las funciones temporales y el núcleo de Cantask.
- Identificar qué funciones pueden desarrollarse independientemente.
- Conservar las funciones históricas aunque se pospongan.
- Evitar duplicar conceptos o asignarles significados contradictorios.
- Mantener trazabilidad entre los requisitos funcionales, las decisiones y las etapas del roadmap.

### Preguntas pendientes

- ¿CanTime tendrá un glosario propio o compartirá el de Cantask?
- ¿Qué términos necesitan una definición común?
- ¿Qué documento tendrá autoridad sobre el comportamiento temporal?
- ¿Qué documento describirá la integración entre proyectos, pensamientos y tiempo?
- ¿Cómo se registrarán los cambios que afecten a ambos subsistemas?
- ¿Cómo se identificarán requisitos que todavía no tengan una decisión asociada?
- ¿Cómo se comprobará que las funciones del anexo aparecen también en la planificación?

### Criterio de cierre

Conservar una relación verificable entre los requisitos, las decisiones y la planificación. Ningún cambio documental debe eliminar silenciosamente una función o convertir una propuesta en una decisión aprobada.

---

## A.4. Dependencias transversales entre las decisiones de CanTime

Las siguientes relaciones deben considerarse al resolver las decisiones. No representan decisiones nuevas ni sustituyen las dependencias registradas en las secciones originales.

### A.4.1. Cronómetro, recuperación y persistencia

DEC-032, DEC-033 y DEC-040 están relacionadas.

La definición del cronómetro condiciona qué datos deben persistirse y qué puede reconstruirse después de una interrupción. La recuperación de información no debe inventar acontecimientos que no estén respaldados por los datos disponibles.

### A.4.2. Historial, fechas y estadísticas

DEC-034, DEC-038, DEC-041 y DEC-043 están relacionadas.

Las reglas de corrección, los límites temporales y la procedencia de los registros determinan qué resultados pueden calcularse y cómo deben interpretarse.

### A.4.3. Actividades, proyectos e identidad de los registros

DEC-031 y DEC-039 están relacionadas.

La definición de las actividades debe preceder a cualquier asociación avanzada con proyectos o pensamientos. La asociación con Cantask no debe ser obligatoria si el registro temporal puede resultar útil de forma independiente.

### A.4.4. Telegram, privacidad y recuperación

DEC-033, DEC-036, DEC-037 y DEC-043 están relacionadas.

La recuperación de mensajes debe considerar los permisos, los duplicados, las marcas de tiempo originales y la procedencia de cada operación.

### A.4.5. Interfaz y persistencia

DEC-030, DEC-032 y DEC-040 están relacionadas.

La interfaz compacta y la ampliada deben reflejar el mismo estado funcional. Cerrar una ventana no debe implicar que el cronómetro se detenga, salvo que esa regla se decida expresamente.

### A.4.6. Alcance y planificación

DEC-029, DEC-042 y DEC-044 están relacionadas.

La definición del alcance de CanTime debe reflejarse posteriormente en la especificación funcional y el roadmap, conservando las funciones que se pospongan.

---

## A.5. Orden recomendado para resolver las decisiones de CanTime

Este orden es una propuesta de trabajo y no una aprobación del alcance definitivo.

### Etapa A. Fundamentos temporales

1. DEC-029: identidad funcional de CanTime.
2. DEC-031: modelo de actividades.
3. DEC-032: ciclo de vida del cronómetro.
4. DEC-041: fechas y períodos.
5. DEC-040: persistencia e integridad.

**Resultado esperado:** definir qué se registra, cómo se representa un intervalo y qué condiciones debe cumplir su conservación.

### Etapa B. Historial y recuperación

6. DEC-033: reconstrucción de intervalos.
7. DEC-034: historial y correcciones.
8. DEC-043: procedencia de registros.

**Resultado esperado:** establecer reglas fiables para recuperar, consultar y corregir información temporal.

### Etapa C. Funciones complementarias

9. DEC-035: gastos.
10. DEC-038: estadísticas.
11. DEC-030: modos de interfaz.
12. DEC-042: alcance inicial.

**Resultado esperado:** determinar qué funciones se incorporan inicialmente y qué requisitos deben satisfacer.

### Etapa D. Integración y expansión

13. DEC-036: integración con Telegram.
14. DEC-037: privacidad y permisos.
15. DEC-039: relación con proyectos y pensamientos.
16. DEC-044: integración documental.

**Resultado esperado:** definir las dependencias externas y la coherencia entre CanTime y Cantask.

El orden puede modificarse cuando se disponga de más información o se identifiquen dependencias adicionales.

---

## A.6. Reglas de conservación del anexo

1. Las funciones de CanTime que queden fuera de la v1 permanecen documentadas.
2. Un cambio de estado se registra con fecha, sin borrar alternativas ni antecedentes.
3. Ninguna alternativa se considera aprobada solo por estar descrita.

---

## A.7. Registro de cambios del anexo

| Versión | Cambio |
|---|---|
| 0.1 | Incorporación de 16 decisiones pendientes relativas a CanTime, sus dependencias y una propuesta de orden de resolución. |

**Estado final del anexo:** borrador de trabajo. No representa la aprobación automática de las alternativas recomendadas ni sustituye las decisiones originales de Cantask.

# PARTE III — VALIDACIÓN E INTEGRIDAD DE CANTIME

## B.1. Alcance y reglas de conservación

Este anexo complementa las decisiones DEC-029 a DEC-044. No las sustituye, duplica ni resuelve automáticamente.

Su finalidad es identificar criterios adicionales necesarios para validar la integridad de los registros, comprobar los límites de las integraciones externas y determinar cuándo una decisión puede considerarse suficientemente definida.

Vale el estado indicado en cada decisión. Los criterios aquí descritos no constituyen una selección de arquitectura, tecnología o implementación.

## B.2. Índice de decisiones adicionales

Las filas están en el índice único de la sección 4.

## DEC-045. Límites de recuperación de mensajes de Telegram

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Límite de 24 horas a comunicar cuando exista Telegram.  
**Prioridad:** Crítica  
**Decisiones relacionadas:** DEC-033, DEC-036, DEC-037, DEC-040 y DEC-043.

### Contexto

CanTime contempla recuperar mensajes enviados mientras el bot o el proceso encargado de recibirlos no estaba funcionando. Es necesario distinguir entre conservar los registros que ya están en CanTime y recuperar mensajes que todavía no se han procesado.

La API oficial de Telegram Bot indica que las actualizaciones pendientes se conservan en sus servidores durante un máximo de 24 horas. Por tanto, no se puede garantizar que todos los mensajes enviados durante cualquier período de desconexión estarán disponibles para recuperarlos posteriormente.

Referencia técnica: [Telegram Bot API — Updates](https://core.telegram.org/bots/api#update).

### Problema

Si CanTime depende exclusivamente de mensajes que todavía puedan recuperarse desde Telegram, una interrupción suficientemente larga puede producir una pérdida de información que el sistema no tiene medios para reconstruir.

No debe confundirse la capacidad de recuperar mensajes pendientes con la persistencia de los datos que CanTime ya había guardado.

### Alternativas consideradas

**Opción A. Aceptar únicamente la recuperación disponible en Telegram.**

- Ventaja: reduce las responsabilidades propias de almacenamiento de mensajes.
- Desventaja: no garantiza recuperar mensajes que hayan superado el período de retención de la plataforma.

**Opción B. Persistir localmente cada mensaje recibido antes de procesarlo.**

- Ventaja: permite conservar la información que CanTime ya recibió.
- Desventaja: no recupera mensajes que nunca llegaron a recibirse ni elimina las limitaciones de Telegram.

**Opción C. Combinar la recuperación de pendientes con almacenamiento local, deduplicación y comunicación explícita de las pérdidas posibles.**

- Ventaja: diferencia los datos conservados de los que todavía pueden recuperarse.
- Desventaja: requiere definir el estado de procesamiento y la recuperación ante fallos.

### Preguntas pendientes

- ¿Qué información se guarda inmediatamente al recibir un mensaje?
- ¿Cómo se registra que un mensaje fue recibido, procesado y aplicado?
- ¿Qué sucede si el mensaje se recibe, pero la aplicación falla antes de guardar el registro correspondiente?
- ¿Cómo se evitan operaciones duplicadas al reintentar el procesamiento?
- ¿Cómo se informa de que un período no puede recuperarse completamente?
- ¿Qué alternativas existen para introducir manualmente datos que ya no estén disponibles?
- ¿Qué garantías de recuperación se ofrecerán y cuáles dependerán de Telegram?

### Criterio de cierre

Documentar los límites reales de recuperación, conservar localmente la información recibida cuando corresponda y evitar prometer una recuperación completa de mensajes que la plataforma ya no proporcione.

La imposibilidad de recuperar un mensaje no autoriza a inventar su contenido ni los intervalos temporales que supuestamente representaba.

## DEC-046. Conflictos entre registros y fuentes de información

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** Se resuelve con Telegram.  
**Prioridad:** Alta  
**Decisiones relacionadas:** DEC-032, DEC-033, DEC-034, DEC-036, DEC-040 y DEC-043.

### Contexto

Un mismo registro puede verse afectado por distintas operaciones: una modificación desde la interfaz, un comando de Telegram, una recuperación posterior o una corrección manual.

### Problema

Si dos operaciones son incompatibles, CanTime necesita una regla explícita para evitar que el último mensaje recibido sobrescriba silenciosamente una corrección válida o que una recuperación restaure datos antiguos sin advertencia.

### Alternativas consideradas

- Aplicar automáticamente la última modificación recibida.
- Priorizar determinadas fuentes de información.
- Detectar conflictos y solicitar una decisión al usuario.
- Combinar reglas automáticas para conflictos simples con revisión manual para los casos ambiguos.

### Preguntas pendientes

- ¿Cómo se determina que dos operaciones afectan al mismo registro?
- ¿Qué identificadores permiten reconocer una operación repetida?
- ¿Cómo se distingue una corrección deliberada de un mensaje antiguo?
- ¿Qué ocurre cuando una recuperación contradice un registro editado manualmente?
- ¿Se conserva la información de ambas operaciones?
- ¿Qué cambios pueden resolverse automáticamente?
- ¿Cuáles requieren confirmación?
- ¿Cómo se informa al usuario de la resolución aplicada?

### Criterio de cierre

Definir reglas verificables para detectar, presentar y resolver conflictos. Ninguna fuente externa debe poder sobrescribir silenciosamente datos confirmados cuando exista una contradicción relevante.

## DEC-047. Criterios de aceptación y validación funcional

**Estado:** Propuesto  
**Resolución v1 (2026-12-16):** Cada tarea de la especificación tiene criterio de aceptación.  
**Prioridad:** Alta  
**Decisiones relacionadas:** DEC-032, DEC-033, DEC-034, DEC-035, DEC-038, DEC-040, DEC-042 y DEC-043.

### Contexto

Una función puede parecer operativa durante su uso normal y fallar al cerrar la aplicación, recibir mensajes repetidos, modificar un registro antiguo o recuperar información incompleta.

### Problema

Se necesitan criterios que permitan comprobar si CanTime funciona correctamente, independientemente de la interfaz o tecnología elegida.

### Propuesta de evaluación

Cada función importante debería contar con condiciones de aceptación observables. Según corresponda, las pruebas deben incluir:

- Inicio, pausa, reanudación y finalización del cronómetro.
- Cierre inesperado y recuperación posterior.
- Registros que atraviesan la medianoche.
- Correcciones de fechas e intervalos históricos.
- Mensajes de Telegram repetidos o recibidos fuera de orden.
- Interrupciones que superan los límites de recuperación de la plataforma.
- Gastos editados y cálculos estadísticos posteriores.
- Registros incompletos, contradictorios o sin una duración verificable.
- Copias de seguridad y restauración.
- Consistencia entre el historial almacenado y las estadísticas mostradas.

Esta lista es una base de evaluación, no una especificación de pruebas cerrada.

### Preguntas pendientes

- ¿Qué pruebas son obligatorias antes de considerar terminada una función?
- ¿Qué fallos impiden publicar una versión?
- ¿Qué información debe conservarse después de una recuperación?
- ¿Cómo se comprueba que una estadística corresponde a los registros reales?
- ¿Qué comportamiento se espera cuando faltan datos?
- ¿Cómo se documentan los errores conocidos?
- ¿Qué cambios requieren repetir pruebas anteriores?

### Criterio de cierre

Cada función incluida en una versión debe disponer de criterios de aceptación adecuados a sus riesgos. Las pruebas deben verificar tanto el funcionamiento normal como la conservación, recuperación y corrección de los datos.

## DEC-048. Dependencias externas y funcionamiento degradado

**Estado:** Aplazado  
**Resolución v1 (2026-12-16):** La v1 no usa servicios externos.  
**Prioridad:** Alta  
**Decisiones relacionadas:** DEC-029, DEC-036, DEC-037, DEC-040 y DEC-042.

### Contexto

CanTime puede depender de servicios externos para determinadas funciones, especialmente Telegram. La indisponibilidad de una integración no debería afectar automáticamente a las funciones locales que no la necesitan.

### Problema

Una dependencia externa puede fallar por falta de conexión, interrupciones del servicio, credenciales inválidas o límites de la plataforma.

### Alternativas consideradas

- Bloquear las funciones relacionadas hasta recuperar el servicio.
- Permitir que las funciones locales continúen y posponer las operaciones externas.
- Mostrar explícitamente qué capacidades están disponibles y cuáles no.
- Combinar funcionamiento local, cola de operaciones pendientes y recuperación cuando sea viable.

### Preguntas pendientes

- ¿Qué funciones deben operar sin Internet?
- ¿Qué operaciones pueden quedar pendientes de envío?
- ¿Cómo se detecta que una operación no se ha confirmado?
- ¿Cómo se evitan duplicados al reintentarla?
- ¿Qué información se muestra cuando Telegram no está disponible?
- ¿Qué sucede si una operación se registra localmente, pero no se consigue enviar una respuesta?
- ¿Qué garantías pueden ofrecerse sobre la sincronización posterior?

### Criterio de cierre

Definir qué funciones permanecen disponibles cuando falla una dependencia externa y cómo se comunican las operaciones pendientes o incompletas. Una respuesta fallida de Telegram no debe interpretarse automáticamente como prueba de que el registro local no se guardó.

## DEC-049. Cierre, revisión y trazabilidad de decisiones

**Estado:** Pendiente  
**Prioridad:** Alta  
**Decisiones relacionadas:** DEC-001, DEC-028, DEC-042 y DEC-044.

### Contexto

Las decisiones pendientes de CanTime pueden resolverse en distintos momentos. Algunas afectan a varias funciones y otras pueden permanecer aplazadas sin impedir el desarrollo de capacidades independientes.

### Problema

Marcar una cuestión como resuelta sin registrar sus consecuencias puede producir contradicciones entre la especificación funcional, el núcleo conceptual, el roadmap y este documento.

### Propuesta de evaluación

Al cerrar una decisión importante, registrar:

1. El identificador de la decisión original.
2. La opción aprobada y su justificación.
3. Las alternativas descartadas o aplazadas.
4. Las decisiones y funciones afectadas.
5. Los documentos que requieren actualización.
6. Los criterios de aceptación relacionados.
7. La fecha y el motivo de cualquier revisión posterior.

Esta propuesta complementa la plantilla existente en la sección 8 del documento original; no la reemplaza.

### Preguntas pendientes

- ¿Qué decisiones necesitan aprobación explícita antes de continuar?
- ¿Qué cuestiones pueden aplazarse sin bloquear otras funciones?
- ¿Cómo se registran las decisiones que afectan tanto a Cantask como a CanTime?
- ¿Cómo se identifica una contradicción introducida por un cambio posterior?
- ¿Qué documentos deben actualizarse después de confirmar una decisión?
- ¿Cómo se conserva el historial cuando una decisión se reemplaza?

### Criterio de cierre

Una decisión se considerará documentada cuando se conozcan su estado, justificación, consecuencias y dependencias. Su cierre no autoriza a borrar antecedentes ni a modificar silenciosamente otros documentos.

## B.3. Dependencias entre las decisiones añadidas

- **DEC-045 y DEC-046:** la recuperación limitada y los conflictos requieren identificar qué información llegó realmente, qué se procesó y qué cambios se aplicaron.
- **DEC-046 y DEC-047:** las reglas de resolución de conflictos deben poder verificarse mediante pruebas.
- **DEC-047 y DEC-040:** la validación debe comprobar que los datos sobreviven a interrupciones y recuperaciones.
- **DEC-048 y DEC-045:** la continuidad de las funciones locales debe distinguirse de la capacidad de recuperar mensajes externos.
- **DEC-049:** las decisiones aprobadas deben trasladarse a los documentos funcionales y de planificación afectados sin borrar el historial documental.

## B.4. Registro de cambios del anexo

| Versión | Cambio |
|---|---|
| 0.1 | Incorporación de cinco decisiones complementarias sobre recuperación de Telegram, conflictos, validación, dependencias externas y trazabilidad. |

## B.5. Criterio de integridad del anexo

La inclusión de estos criterios no demuestra que todos los materiales históricos de CanTime hayan sido revisados ni que la lista de decisiones esté completa.

---

**Estado final:** borrador de trabajo. No representa la aprobación automática de las alternativas recomendadas.
