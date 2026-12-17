# CANTASK — MODELO CONCEPTUAL Y REGLAS DEL NÚCLEO

**Versión:** 0.1  

**Estado:** Borrador de trabajo  

**Tipo:** Especificación conceptual independiente de la tecnología  

**Documentos relacionados:** `CANTASK_VISION.md`, `CANTASK_FUNCTIONAL_SPEC.md`

---


> **Revisión 2026-12-16.** Este documento es el modelo conceptual completo, incluidas ideas posteriores a la v1. Qué se implementa lo define `../CANTASK_SPEC_V1.md`; ante una contradicción, manda ese archivo.

## 1. Propósito

Este documento define los conceptos fundamentales de Cantask, sus relaciones y las reglas que deben mantenerse independientemente de la interfaz, el lenguaje de programación, el motor gráfico o el sistema de almacenamiento que se elija.

Su función es evitar que las decisiones de implementación alteren accidentalmente el significado de los datos o limiten la evolución futura del proyecto.

El modelo conceptual debe servir como referencia para diseñar posteriormente la arquitectura, la persistencia, las interfaces y los mecanismos de recuperación.

**Regla principal:** la interfaz representa y permite manipular el conocimiento; no define por sí misma qué es ese conocimiento.

## 2. Principios estructurales

El núcleo de Cantask se fundamenta en las siguientes reglas:

1. Los proyectos proporcionan contexto persistente.

2. Los pensamientos son unidades de contenido con identidad propia.

3. Las relaciones expresan conexiones entre elementos, sin reducirse a una jerarquía.

4. Los estados describen situaciones o condiciones; no sustituyen la identidad de los elementos.

5. La historia registra cambios y acontecimientos sin confundirse con el estado actual.

6. Las vistas y herramientas son diferentes maneras de acceder al mismo contenido.

7. La posición visual no determina la identidad, pertenencia ni significado de un pensamiento.

8. La inactividad no provoca por sí sola pérdida, eliminación ni archivo.

9. Las sugerencias automáticas se distinguen de las decisiones confirmadas por el usuario.

10. El usuario conserva el control sobre las modificaciones y la eliminación de sus datos.

Estas reglas son conceptuales. No prescriben una arquitectura concreta ni obligan a utilizar clases, tablas, nodos de un motor gráfico o estructuras de almacenamiento específicas.

## 3. Entidades fundamentales

### 3.1. Proyecto

Un proyecto representa un contexto persistente de exploración, creación, investigación o desarrollo intelectual.

No es una tarea, una fecha límite ni un contenedor temporal que deba cerrarse al terminar una actividad.

#### Identidad

Todo proyecto debe poder distinguirse de los demás mediante una identidad estable.

Cambiar su nombre, apariencia, estado o contenido no debe equivaler a crear un proyecto completamente nuevo.

#### Información conceptual

Un proyecto puede tener:

- Identidad y nombre.
- Descripción opcional.
- Pensamientos asociados.
- Relaciones relevantes para su contexto.
- Estado de evolución.
- Historial de acontecimientos.
- Recursos y referencias.
- Fases o etapas, si se habilitan.
- Contextos de trabajo.
- Preferencias visuales y configuración propia.
- Información necesaria para recuperar su espacio de trabajo.

Esta lista no significa que todos los campos deban existir desde la primera versión.

#### Ciclo vital

La visión contempla estados simbólicos como Germinando, Creciendo, Floreciendo e Hibernando. Archivar no es una etapa: es una marca independiente, con su fecha, que puede aplicarse en cualquier etapa.

Estos estados describen una interpretación de la vida del proyecto, no una secuencia rígida.

Un proyecto puede permanecer en reposo, recuperar actividad, cambiar de dirección o volver a una etapa anterior.

El estado de un proyecto no debe determinarse exclusivamente por el número de pensamientos, su antigüedad o el tiempo de uso de una aplicación.

Los estados históricos calculados mediante vitalidad y actividad quedan pendientes de reconciliación con este modelo.

### 3.2. Pensamiento

Un pensamiento es una unidad de contenido que representa una idea, pregunta, observación, hipótesis, concepto, tarea opcional, recurso, conclusión provisional u otra forma de pensamiento.

Es una de las entidades centrales de Cantask.

#### Identidad

Cada pensamiento debe tener una identidad estable e independiente de:

- Su título.
- Su contenido actual.
- Su tipo.
- Su posición visual.
- Su estado.
- El proyecto en el que se consulta.
- Las relaciones que mantiene.

Editar un pensamiento no debe generar una identidad nueva automáticamente.

Si el usuario cambia una idea, el sistema debe poder reconocer que se trata del mismo elemento, salvo que el usuario decida crear otro.

#### Información conceptual

Un pensamiento puede incluir:

- Identificador estable.
- Título.
- Contenido o descripción.
- Tipo.
- Estado.
- Fecha de creación.
- Información de modificación.
- Procedencia, cuando corresponda.
- Referencias o recursos adjuntos.
- Relaciones con otros elementos.
- Antecedentes o versiones, si existe versionado.
- Información contextual necesaria para su consulta.

La prioridad manual, el cálculo de relevancia y otros atributos históricos no se consideran obligatorios hasta resolver las decisiones correspondientes.

#### Existencia independiente

Un pensamiento puede existir sin:

- Tener relaciones.
- Poseer una clasificación completa.
- Estar visible en el Canvas.
- Ser reciente.
- Recibir visitas frecuentes.
- Formar parte del foco actual.
- Estar asociado a una tarea.
- Ser considerado importante por un cálculo automático.

La falta de cualquiera de estas condiciones no invalida su existencia.

### 3.3. Relación

Una relación es un vínculo dirigido entre dos pensamientos: origen y destino, con tipo opcional. Varias relaciones forman redes; no existe una relación única entre tres o más elementos.

Las relaciones permiten conservar la estructura del razonamiento y explorar conexiones sin obligar a que todos los elementos pertenezcan a un árbol único.

En la v1 hay dos tipos: `Vinculo` (por defecto) y `Precede` (antes/después).

#### Información conceptual

Una relación puede necesitar:

- Identidad propia, si el modelo final requiere administrarla individualmente.
- Elemento de origen.
- Elemento de destino.
- Tipo de relación, cuando esté definido.
- Descripción opcional.
- Procedencia o justificación, si corresponde.
- Información de creación y modificación.
- Estado de confirmación cuando provenga de una sugerencia automática.

Los atributos definitivos y la necesidad de identidad propia para cada relación se determinarán en el diseño lógico.

#### Tipos posibles

Entre los tipos de relación contemplados están:

- Relacionado con.
- Desarrolla.
- Contradice.
- Explica.
- Ejemplifica.
- Inspira.
- Cuestiona.
- Responde a.
- Depende de.
- Forma parte de.
- Revisa o sustituye.
- Comparte contexto.

Esta lista es orientativa y ampliable. No debe asumirse que todos los tipos serán obligatorios ni que son equivalentes entre sí.

#### Reglas

Una relación no significa automáticamente que:

- El contenido de los elementos sea verdadero.
- Ambos elementos sean equivalentes.
- Uno sea más importante que el otro.
- El elemento de destino deba modificarse.
- Exista una jerarquía padre-hijo.
- Una sugerencia automática haya sido aceptada.

Las relaciones deben conservar su significado aunque cambie la vista desde la que se consultan.

## 4. Jerarquía y relaciones semánticas

Cantask distingue entre estructura jerárquica y conexión semántica.

### 4.1. Jerarquía

La jerarquía padre-hijo y los subnodos se conservan como idea posterior a la v1. La v1 organiza con relaciones dirigidas.

La jerarquía no debe convertirse en la única forma de relacionar información.

### 4.2. Relaciones semánticas

Las relaciones semánticas expresan cómo se vinculan los pensamientos en significado, razonamiento o contexto.

Dos pensamientos pueden estar relacionados sin que uno sea hijo del otro.

También pueden mantener más de una relación, si cada una tiene un significado distinto.

### 4.3. Regla de independencia

La pertenencia jerárquica y las relaciones semánticas deben poder evolucionar sin destruir la identidad de los pensamientos.

La forma concreta de representar una jerarquía dentro del sistema de relaciones queda pendiente de diseño lógico.

## 5. Pertenencia a proyectos

En la v1 cada pensamiento pertenece a un solo proyecto y las relaciones unen pensamientos del mismo proyecto. La pertenencia múltiple queda como posibilidad futura.

Archivar un proyecto no modifica ni elimina sus pensamientos.

## 6. Estados y ciclo de vida

El estado describe la condición actual de un elemento. No es su tipo ni su identidad.

### 6.1. Estados de pensamiento contemplados

- **Activo:** disponible para la exploración actual.
- **Aletargado:** conservado, pero fuera del foco actual.
- **Archivado:** apartado del espacio habitual, sin ser eliminado.

Son estados conceptuales propuestos. Sus transiciones exactas deben definirse en la especificación funcional.

### 6.2. Estado de proyecto

Los proyectos tienen su propio ciclo vital, que puede expresarse mediante estados simbólicos.

El estado de un proyecto no debe confundirse con la fase de trabajo. Por ejemplo, un proyecto puede estar Hibernando mientras su fase conceptual continúa siendo Investigación.

### 6.3. Estado y actividad

La actividad reciente puede servir como información contextual, pero no determina por sí sola el estado.

No deben producirse automáticamente las siguientes equivalencias:

- Antiguo = irrelevante.
- Inactivo = abandonado.
- Archivado = eliminado.
- Activo = productivo.
- Floreciendo = exitoso.
- Pocos pensamientos = proyecto poco valioso.

Las reglas históricas de decaimiento y vitalidad deben resolverse sin debilitar estas distinciones.

## 7. Relevancia, prioridad y foco

Estos conceptos deben mantenerse separados, aunque un futuro sistema pueda utilizarlos conjuntamente.

### 7.1. Prioridad manual

Es una valoración explícita asignada por el usuario.

El borrador histórico contempla valores de 0 a 5 para determinados tipos de nodo.

Su continuidad como atributo formal sigue pendiente.

### 7.2. Relevancia calculada

Es una señal computada que podría ayudar a explorar pensamientos.

El borrador histórico contempla un `RelevanceScore` inicial de 1.0, decaimiento por tipo y actualización tras interacciones.

No debe asumirse que esta puntuación mide el valor intelectual del pensamiento.

Su fórmula, persistencia y relación con el estado siguen pendientes de decisión.

### 7.3. Actividad

Describe interacciones o acontecimientos registrados.

La frecuencia de visitas no demuestra comprensión, calidad ni importancia.

### 7.4. Foco actual

Representa un elemento que el sistema considera pertinente para la exploración presente.

El modelo histórico propone calcularlo combinando relevancia, prioridad y última interacción.

Esta regla no es definitiva. El foco debe ser una ayuda de navegación, no una orden ni una sustitución de la elección del usuario.

### 7.5. Vitalidad del proyecto

Es un indicador histórico que combina la relevancia de sus pensamientos.

Debe distinguirse del ciclo vital simbólico. La necesidad, fórmula y presentación de esta métrica quedan pendientes.

## 8. Historial y acontecimientos

Cantask debe poder distinguir entre el estado actual de un elemento y los acontecimientos que han ocurrido durante su existencia.

### 8.1. Historial de navegación

El Registro fósil conserva los pensamientos visitados recientemente.

Su finalidad es permitir volver sobre el recorrido de exploración.

No constituye por sí mismo un historial de modificaciones.

### 8.2. Historial de acontecimientos

La Historia viva contempla acontecimientos significativos del proyecto y sus pensamientos.

Puede incluir, cuando se defina:

- Creación.
- Edición.
- Cambio de estado.
- Creación o modificación de relaciones.
- Archivo o recuperación.
- Cambios relevantes de contexto.

No es necesario registrar indiscriminadamente cada acción de la interfaz. El nivel de detalle debe responder a necesidades reales de continuidad y recuperación.

### 8.3. Versiones

Una versión representa un estado anterior de un pensamiento u otro elemento versionable.

El versionado futuro debe permitir distinguir el contenido actual de sus antecedentes.

Consultar una versión no debe sustituir automáticamente el estado actual. Restaurar una versión será una operación explícita con reglas propias.

### 8.4. Procedencia

Cuando resulte útil, Cantask podrá distinguir si un contenido fue creado por el usuario, derivado de otro pensamiento, importado o propuesto por una IA.

La procedencia no debe confundirse con veracidad ni con aprobación.

## 9. Contexto de trabajo

El contexto representa información que ayuda a comprender en qué condiciones se desarrolla un proyecto.

Puede abarcar:

- Proyecto activo.
- Herramienta o espacio de trabajo abierto.
- Selección actual.
- Disposición visual.
- Aplicaciones enfocadas.
- Sesión de trabajo.
- Fase o actividad, si se habilita.
- Preferencias del entorno.

El contexto no es necesariamente contenido intelectual. Es información auxiliar para facilitar la continuidad.

### 9.1. Seguimiento de aplicaciones

El registro de una aplicación enfocada constituye una observación contextual.

No demuestra que el usuario estuviera prestando atención ni permite concluir automáticamente que estuviera trabajando en un proyecto concreto.

La asociación entre aplicación y proyecto debe poder revisarse y corregirse.

### 9.2. Estado del espacio de trabajo

La disposición de ventanas, el zoom, la selección y otras preferencias visuales constituyen información de presentación.

No deben convertirse en atributos esenciales de un pensamiento ni condicionar su existencia.

## 10. Recursos y contenido adjunto

Un pensamiento puede referenciar materiales que amplían su contenido.

Entre los formatos contemplados se encuentran texto, imágenes, enlaces y, como ampliaciones, audio y modelos 3D.

El recurso puede tener identidad propia si las necesidades del sistema lo justifican, especialmente cuando deba reutilizarse en varios pensamientos.

El modelo conceptual no obliga a almacenar los archivos dentro de la misma estructura que los pensamientos.

La forma de gestionar archivos, enlaces externos, referencias rotas y recursos compartidos queda pendiente del diseño lógico.

## 11. Avatar y representación visual

El avatar pertenece a la experiencia del usuario, no al núcleo semántico. Hay un solo avatar que puede adaptarse al proyecto.

En la v1 se representa con sprites PNG creados por el responsable del proyecto: junto a cada proyecto en el menú y en la esquina inferior derecha del escritorio. El avatar 3D es una evolución posterior.

- No define el estado real de los datos ni modifica pensamientos.
- Funciona sin IA y no penaliza la inactividad.
- Si falta un sprite, el contenido sigue siendo accesible.

## 12. Notas personales y contenido independiente

Una nota puede existir sin proyecto. Convertirla en pensamiento es una operación explícita que exige elegir proyecto y tipo.

La relación entre notas, Diario y acontecimientos queda para después de la v1.

## 13. Eliminación, archivo y conservación

Estas operaciones deben tener significados diferentes.

### 13.1. Archivo

Aparta un elemento del espacio habitual sin destruir su identidad ni su contenido.

### 13.2. Eliminación

Elimina deliberadamente un elemento de acuerdo con una operación explícita del usuario.

Las consecuencias sobre elementos relacionados deben explicarse antes de confirmar la operación cuando puedan provocar pérdida de información.

### 13.3. Eliminación de proyectos

La acción normal es archivar. La v1 no ofrece borrado físico de proyectos; la eliminación en cascada del borrador histórico no se implementa.

### 13.4. Conservación histórica

El archivo y la inactividad no deben eliminar automáticamente el historial ni las relaciones.

La política de borrado definitivo, incluidas sus consecuencias sobre versiones, registros y archivos asociados, debe especificarse antes de implementarse.

## 14. Integridad conceptual

El modelo debe mantener las siguientes invariantes:

1. Cada proyecto y pensamiento tiene identidad estable.

2. Editar contenido no implica crear una identidad nueva.

3. Un pensamiento puede existir sin relaciones.

4. La posición visual no determina identidad ni pertenencia.

5. Las relaciones conservan un significado distinguible.

6. El estado no sustituye el tipo ni la identidad.

7. El archivo no equivale a eliminación.

8. La actividad no equivale a importancia.

9. Las sugerencias no equivalen a decisiones confirmadas.

10. La procedencia no equivale a veracidad.
11. El historial no equivale al estado actual.
12. La disposición visual no equivale al contenido intelectual.
13. La ausencia de IA no debe invalidar el núcleo de Cantask.
14. Las operaciones destructivas deben respetar las reglas de conservación y consentimiento.
15. Las vistas diferentes deben representar coherentemente el mismo contenido subyacente.

Estas reglas deberán traducirse posteriormente en requisitos verificables y pruebas.

## 15. Cuestiones pendientes para el diseño lógico

**Revisión 2026-12-16:** varias ya tienen resolución para la v1; consulta `CANTASK_DECISIONS.md`.

Antes de definir estructuras de almacenamiento o componentes técnicos, deben resolverse o documentarse expresamente las siguientes cuestiones:

1. ¿Puede un pensamiento pertenecer a varios proyectos?

2. ¿Las relaciones tendrán identidad propia?

3. ¿Cómo se representan las jerarquías respecto de las relaciones semánticas?

4. ¿Cuáles serán los tipos de pensamiento definitivos?

5. ¿Se mantendrán prioridad manual y relevancia calculada?

6. ¿Qué estados definitivos tendrán pensamientos y proyectos?

7. ¿Cómo se registrarán acontecimientos y versiones?

8. ¿Qué operaciones serán reversibles?

9. ¿Qué sucede con las relaciones al archivar o eliminar un elemento?

10. ¿Cómo se tratarán los recursos compartidos?
11. ¿Cómo se relacionarán las notas personales con los pensamientos?
12. ¿Qué información de contexto se conservará?
13. ¿Qué datos se compartirán entre proyectos?
14. ¿Qué identidad tendrá el avatar por proyecto?
15. ¿Qué política de exportación, recuperación y eliminación se adoptará?

Las decisiones deberán registrarse en `CANTASK_DECISIONS.md` y reflejarse en los documentos afectados.

## 16. Relación con los demás documentos

- `CANTASK_VISION.md` define la finalidad y los principios.
- `CANTASK_FUNCTIONAL_SPEC.md` describe las funciones y comportamientos esperados.
- `CANTASK_CORE.md` define los conceptos, las relaciones y las reglas fundamentales.
- `CANTASK_DECISIONS.md` registra cuestiones abiertas, decisiones y justificaciones.
- `CANTASK_ROADMAP.md` ordena la implementación y sus dependencias.

Si aparece una contradicción, no debe resolverse silenciosamente. Debe identificarse su origen, evaluar qué documentos afecta y registrar la resolución.

## 17. Criterio para pasar a diseño técnico

El núcleo conceptual estará suficientemente definido cuando:

- Las entidades fundamentales tengan significados claros.
- Sus relaciones y restricciones sean comprensibles.
- Los estados no se confundan con métricas ni tipos.
- Las reglas de identidad, archivo y eliminación estén resueltas.
- Las decisiones pendientes relevantes para el MVP estén identificadas.
- El modelo pueda traducirse a distintas arquitecturas sin cambiar su significado.
- Cada regla esencial pueda comprobarse mediante ejemplos o pruebas.

**Estado final:** modelo conceptual inicial. Es independiente de la tecnología y debe revisarse junto con la especificación funcional antes de considerarse aprobado.
