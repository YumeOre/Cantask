# CANTASK_GLOSSARY.md

**Proyecto:** Cantask  

**Versión:** 0.1  

**Estado:** Borrador de trabajo  

**Tipo de documento:** Glosario canónico y sistema de terminología  

**Idioma principal:** Español  

**Documentos relacionados:**

- `CANTASK_VISION.md`
- `CANTASK_FUNCTIONAL_SPEC.md`
- `CANTASK_CORE.md`
- `CANTASK_DECISIONS.md`
- `CANTASK_ROADMAP.md`

---


> **Revisión 2026-12-16.** Se añadieron los términos de tiempo, gastos y estado de proyecto (sección 8.11) y se corrigieron las definiciones que chocaban. Qué se implementa lo define `../CANTASK_SPEC_V1.md`; ante una contradicción, manda ese archivo.

## 1. Propósito

Este documento establece el vocabulario oficial de Cantask y define cómo deben interpretarse sus conceptos.

Su función es garantizar que el responsable del proyecto, los diseñadores, los desarrolladores y cualquier IA que participe en su evolución utilicen los mismos términos con el mismo significado.

Cantask contiene conceptos que pueden parecer similares, pero que representan cosas diferentes. Por ejemplo, la actividad de un pensamiento no equivale a su relevancia; la prioridad no equivale a su importancia; archivar no equivale a eliminar; y una relación entre pensamientos no equivale a una relación jerárquica.

Si estas diferencias no se mantienen, la documentación puede parecer coherente mientras describe comportamientos incompatibles.

Este glosario busca evitar ese problema.

## 2. Autoridad y alcance

Este documento es la referencia terminológica central de Cantask.

Establece qué significan los términos, pero no reemplaza los documentos que definen sus funciones, reglas o decisiones.

La autoridad de cada documento es la siguiente:

| Documento | Autoridad principal |
|---|---|
| `CANTASK_VISION.md` | Propósito, principios y experiencia deseada |
| `CANTASK_FUNCTIONAL_SPEC.md` | Funciones y comportamientos esperados |
| `CANTASK_CORE.md` | Modelo conceptual e invariantes |
| `CANTASK_DECISIONS.md` | Estado de las decisiones, alternativas y justificaciones |
| `CANTASK_ROADMAP.md` | Etapas, dependencias y criterios de avance |
| `CANTASK_GLOSSARY.md` | Significado oficial de los términos |

Si dos documentos utilizan una misma palabra con significados incompatibles, el conflicto debe registrarse en `CANTASK_DECISIONS.md` y resolverse explícitamente.

Una definición de este glosario no convierte automáticamente una función en requisito aprobado.

---

## 3. Estados de las definiciones

Las entradas pueden llevar una de estas etiquetas:

- **Canónico:** término y significado establecidos para la documentación.
- **Provisional:** definición de trabajo que todavía depende de una decisión pendiente.
- **Histórico:** término conservado para comprender documentos o prototipos anteriores.
- **Alias:** expresión alternativa que remite a un término preferido.
- **Evitar:** expresión que no debe utilizarse como sinónimo porque puede causar confusión.

Los términos canónicos de este borrador establecen una convención documental. No sustituyen las decisiones de producto que todavía necesitan aprobación.

---

# 4. Conceptos fundamentales

## 4.1. Cantask

**Estado:** Canónico.

Entorno cognitivo personal diseñado para preservar pensamientos, conectar ideas y permitir que los proyectos se retomen después de interrupciones.

Cantask no se define principalmente por una lista de tareas ni por la cantidad de actividad que produce. Su valor central es conservar el contexto y facilitar la continuidad del pensamiento.

## 4.2. Sistema cognitivo externo

**Estado:** Canónico.

Sistema que permite registrar y organizar información fuera de la memoria humana para facilitar su conservación, exploración y recuperación.

En Cantask, el término describe la función general del producto; no implica que el sistema posea conciencia, comprensión humana ni una memoria perfecta.

## 4.3. Continuidad

**Estado:** Canónico.

Capacidad de recuperar suficiente información sobre un proyecto y su contexto para retomarlo después de una interrupción.

Puede involucrar pensamientos, relaciones, acontecimientos, decisiones y estado del espacio de trabajo.

La continuidad no exige restaurar siempre cada detalle de una sesión anterior.

## 4.4. Preservación

**Estado:** Canónico.

Conservación deliberada de pensamientos e información para evitar que desaparezcan automáticamente por antigüedad, inactividad o pérdida de relevancia.

La preservación no impide que el usuario solicite una eliminación deliberada conforme a las reglas del sistema.

## 4.5. Exploración

**Estado:** Canónico.

Proceso mediante el cual el usuario descubre pensamientos, relaciones, recursos y posibilidades que no tenía presentes.

Puede realizarse mediante búsqueda, navegación, Serendipia, Eco del pensamiento, Canvas u otras herramientas.

## 4.6. Contexto

**Estado:** Canónico.

Conjunto de información que permite interpretar un pensamiento o comprender el estado de un proyecto en un momento determinado.

Puede incluir el proyecto, sus relaciones, decisiones anteriores, acontecimientos, recursos y estado del espacio de trabajo.

El contexto no debe confundirse con una única métrica ni con el nombre de la aplicación que estaba abierta.

## 4.7. Autonomía del usuario

**Estado:** Canónico.

Principio según el cual el usuario conserva el control sobre sus pensamientos, decisiones y datos.

Las sugerencias, clasificaciones y relaciones propuestas por el sistema o la IA no equivalen a decisiones confirmadas.

---

# 5. Entidades principales

## 5.1. Proyecto

**Estado:** Canónico.

Contexto persistente que reúne pensamientos, relaciones, recursos y otros elementos relacionados con una iniciativa, interés, investigación o proceso creativo.

Un proyecto no se define necesariamente por una tarea pendiente, una fecha límite o una obligación de terminar.

Puede permanecer activo, evolucionar, entrar en hibernación o archivarse sin perder por ello su valor histórico.

**No confundir con:** tarea, carpeta, objetivo temporal o lista de pendientes.

## 5.2. Pensamiento

**Estado:** Canónico.

Unidad de contenido identificable que representa una idea, tarea, pregunta, concepto, recurso u otra forma de información admitida por Cantask.

Un pensamiento tiene contenido y puede tener identidad estable, atributos, relaciones, historial y pertenencia a uno o varios proyectos, según las decisiones que se aprueben.

El pensamiento es el término preferido para la documentación conceptual y funcional.

## 5.3. Nodo

**Estado:** Histórico / Alias de compatibilidad.

Término utilizado en prototipos y documentos anteriores para referirse a una unidad de información del sistema.

En el contexto histórico de Cantask, un nodo normalmente corresponde a un pensamiento.

**Regla de uso:** emplear *pensamiento* en la documentación nueva. Conservar *nodo* cuando sea necesario describir funciones antiguas, nombres de código, comandos o elementos de una implementación existente.

No asumir que todo objeto gráfico dibujado en un Canvas es necesariamente un pensamiento: también podría representar un proyecto, una relación u otra entidad.

## 5.4. Identidad del pensamiento

**Estado:** Canónico.

Propiedad conceptual que permite reconocer un pensamiento como el mismo elemento a lo largo de su vida, incluso cuando cambia su contenido, tipo, posición o relevancia.

La identidad no debe depender exclusivamente del título ni de la posición en una jerarquía.

## 5.5. Atributo

**Estado:** Canónico.

Propiedad que describe una característica de una entidad.

Ejemplos: título, contenido, tipo, prioridad, estado o fecha de modificación.

Un atributo no debe convertirse automáticamente en una entidad independiente si no necesita identidad o comportamiento propios.

## 5.6. Recurso

**Estado:** Canónico.

Material interno o externo que aporta información útil a un proyecto o pensamiento.

Puede ser una URL, documento, archivo, referencia, imagen u otro contenido admitido.

Un recurso puede constituir un pensamiento de tipo `Resource` o ser un elemento asociado a otro pensamiento. La distinción exacta depende del modelo funcional aprobado.

## 5.7. Adjunto

**Estado:** Canónico.

Archivo incorporado o asociado a un elemento de Cantask.

Un adjunto no es necesariamente equivalente a un recurso externo: el sistema puede almacenar una copia local, conservar una referencia o utilizar otra estrategia aprobada.

## 5.8. Nota personal

**Estado:** Provisional.

Contenido libre utilizado para registrar información personal sin exigir que se clasifique como un pensamiento de un proyecto.

La relación entre notas personales, pensamientos y Diario sigue pendiente de definición funcional.

## 5.9. Entrada de Diario

**Estado:** Provisional.

Registro personal que se organiza principalmente por su relación con un momento, una reflexión o una secuencia temporal.

Todavía debe decidirse si una entrada de Diario constituye un tipo de pensamiento, una entidad diferenciada o una presentación específica de contenido existente.

---

# 6. Tipos de pensamiento

Los siguientes términos proceden del inventario funcional histórico. Su significado conceptual puede documentarse ahora, pero sus reglas completas deben resolverse en `DEC-002`.

## 6.1. Task

**Estado:** Provisional; término histórico conservado.

Tipo de pensamiento orientado a representar una acción que puede realizarse y, si se decide, marcarse como completada.

Una Task no implica por sí misma una fecha límite, una alarma, una secuencia obligatoria ni un sistema de productividad.

**No confundir con:** cualquier pensamiento que el usuario considere importante.

## 6.2. Idea

**Estado:** Provisional; término histórico conservado.

Tipo de pensamiento que representa una posibilidad, propuesta, intuición o línea de exploración.

No necesita tener un resultado definido ni convertirse en una tarea.

## 6.3. Question

**Estado:** Provisional; término histórico conservado.

Tipo de pensamiento que representa una pregunta abierta.

Puede dar lugar a respuestas tentativas, hipótesis, alternativas o consecuencias posibles.

Una respuesta tentativa no equivale automáticamente a una respuesta confirmada.

## 6.4. Resource

**Estado:** Provisional; término histórico conservado.

Tipo de pensamiento centrado en una referencia o recurso que se desea conservar y consultar.

Puede contener una URL, descripción, metadatos u otra referencia admitida.

No se garantiza que todos los recursos externos puedan abrirse dentro de un visor integrado.

## 6.5. Concept

**Estado:** Provisional; término histórico conservado.

Tipo de pensamiento destinado a representar una idea estructural, principio, categoría conceptual o elemento que ayude a organizar otros pensamientos.

No debe confundirse automáticamente con una carpeta ni limitarse a contener elementos hijos.

## 6.6. Tipo de pensamiento

**Estado:** Canónico.

Clasificación que identifica la naturaleza o el comportamiento funcional de un pensamiento.

El tipo no debe confundirse con la prioridad, relevancia, estado, pertenencia o representación visual del pensamiento.

## 6.7. Cambio de tipo

**Estado:** Canónico.

Operación mediante la cual un pensamiento pasa de un tipo a otro conservando, en la medida definida por las reglas del sistema, su identidad y su historial.

Los atributos incompatibles con el nuevo tipo necesitan una política explícita. No deben perderse silenciosamente.

---

# 7. Organización y relaciones

## 7.1. Jerarquía

**Estado:** Canónico.

Estructura de organización que expresa una relación de pertenencia u orden entre elementos, como la relación padre-hijo contemplada históricamente en Cantask.

La jerarquía responde a cómo se organiza un elemento dentro de una estructura.

No representa necesariamente una relación semántica.

## 7.2. Relación semántica

**Estado:** Canónico.

Vínculo explícito entre pensamientos que expresa una conexión de significado, contexto o función.

Puede representar, por ejemplo, una relación de apoyo, contradicción, dependencia, ampliación o respuesta, si esas categorías se aprueban.

## 7.3. Relación

**Estado:** Canónico.

Vínculo dirigido entre dos pensamientos (origen y destino), con tipo opcional.

En Cantask debe distinguirse entre las relaciones jerárquicas y las relaciones semánticas, aunque ambas puedan representarse visualmente.

## 7.4. Pensamiento padre

**Estado:** Canónico.

Pensamiento que ocupa una posición superior en una jerarquía respecto de otro pensamiento.

No implica necesariamente que sea más importante, más antiguo o semánticamente superior.

## 7.5. Pensamiento hijo

**Estado:** Canónico.

Pensamiento que ocupa una posición subordinada dentro de una jerarquía.

La relación no implica que el pensamiento hijo sea menos importante o que deba desaparecer si se archiva el padre.

## 7.6. Proyecto principal

**Estado:** Provisional.

Proyecto considerado como contexto principal de un pensamiento, si finalmente se permite que este pertenezca a varios proyectos.

No debe utilizarse como sinónimo de propiedad exclusiva hasta resolver `DEC-006`.

## 7.7. Pertenencia

**Estado:** Canónico.

Vínculo que determina en qué proyecto o contexto se incluye un pensamiento.

En la v1 la pertenencia es única; la múltiple queda como posibilidad futura.

## 7.8. Grafo

**Estado:** Canónico.

Representación de elementos y conexiones entre ellos.

En Cantask, un grafo puede mostrar pensamientos y relaciones, pero no constituye por sí mismo una entidad de contenido distinta de los elementos representados.

## 7.9. Canvas

**Estado:** Canónico como nombre de herramienta.

Espacio visual para explorar, organizar o manipular representaciones de pensamientos y relaciones.

Debe utilizar los datos existentes del sistema y no crear copias independientes del contenido por el simple hecho de representarlo visualmente.

## 7.10. Vista

**Estado:** Canónico.

Forma de presentar y recorrer la información.

Una vista puede cambiar la organización visual sin cambiar la identidad ni el contenido de los elementos.

## 7.11. Reordenamiento

**Estado:** Canónico.

Cambio en la posición de un elemento dentro de una presentación o estructura ordenada.

Reordenar un pensamiento no debe confundirse con cambiar su tipo, modificar su contenido o crear una relación semántica.

---

# 8. Prioridad, relevancia, actividad y vitalidad

Estos términos requieren especial cuidado. Son conceptos diferentes aunque puedan combinarse para producir indicadores o sugerencias.

## 8.1. Prioridad

**Estado:** Provisional; concepto histórico conservado.

Valor asignado por el usuario para expresar la preferencia o importancia relativa de atender un pensamiento.

El inventario histórico contemplaba una escala de 0 a 5.

La escala, sus límites y su comportamiento definitivo siguen pendientes de aprobación.

La prioridad no debe cambiar automáticamente porque pase el tiempo.

## 8.2. Relevancia

**Estado:** Canónico como concepto; cálculo pendiente.

Estimación de la utilidad o pertinencia de un pensamiento respecto de un contexto o propósito determinado.

La relevancia puede depender del proyecto, las relaciones, el contexto y otros factores definidos por el sistema.

No equivale necesariamente a una importancia universal o permanente.

## 8.3. Actividad

**Estado:** Canónico.

Descripción de la interacción o utilización que se produce en un elemento o proyecto durante un período.

Puede medirse mediante visitas, ediciones u otros acontecimientos expresamente definidos.

La actividad no demuestra por sí sola importancia, calidad ni productividad.

## 8.4. Vitalidad

**Estado:** Provisional; concepto histórico conservado.

Indicador propuesto para expresar alguna característica del estado o movimiento de un proyecto.

En el prototipo histórico, se relacionaba con la suma de la relevancia de sus pensamientos.

Su significado definitivo, fórmula y representación están pendientes de `DEC-004`.

La vitalidad no debe confundirse automáticamente con actividad, crecimiento o salud del proyecto.

## 8.5. Crecimiento

**Estado:** Provisional; concepto histórico conservado.

Indicador propuesto para representar la incorporación o evolución del contenido de un proyecto.

Históricamente se vinculó con el número de pensamientos activos.

Debe definirse qué cuenta como crecimiento y si es necesario medirlo.

## 8.6. Foco actual

**Estado:** Provisional; concepto histórico conservado.

Estimación de qué pensamientos pueden resultar especialmente pertinentes en un contexto de trabajo actual.

El prototipo contemplaba combinar relevancia, prioridad y última interacción.

Esta fórmula no está aprobada. El foco actual debe entenderse como una ayuda de navegación, no como una orden ni como una medida de productividad.

## 8.7. Decaimiento de relevancia

**Estado:** Histórico / En evaluación.

Mecanismo propuesto que reduce un valor de relevancia con el tiempo u otras condiciones.

El prototipo contemplaba velocidades diferentes según el tipo de pensamiento.

No se han aprobado los coeficientes, los umbrales ni la conveniencia de utilizar decaimiento automático.

**Regla fundamental:** el decaimiento de relevancia nunca debe equivaler a eliminar un pensamiento.

## 8.8. Interacción

**Estado:** Canónico.

Acción o acontecimiento mediante el cual el usuario o el sistema utiliza, consulta o modifica un elemento.

Una interacción puede registrarse como parte de la actividad o el historial si las reglas de privacidad y registro lo permiten.

No toda interacción implica un aumento de relevancia.

## 8.9. Inactividad

**Estado:** Canónico.

Ausencia de una actividad definida durante un período determinado.

La inactividad no implica que el usuario haya abandonado un proyecto ni que un pensamiento haya perdido su valor.

## 8.10. Indicador

**Estado:** Canónico.

Representación de una característica calculada o registrada del sistema.

Un indicador debe tener un significado explicable y no debe presentarse como una verdad absoluta cuando depende de estimaciones o supuestos.

---

## 8.11. Tiempo, gastos y estado del proyecto

**Estado:** Canónico.

| Término | Significado | Nombre en el código |
|---|---|---|
| Categoría de tiempo | Aquello que se registra: trabajar, dormir, etc. | `CategoriaTiempo` |
| Cronómetro | Mide el tiempo de la categoría o estado actual | `ServicioCronometro` |
| Intervalo | Tramo de tiempo registrado; los totales acumulan intervalos por periodo o categoría | `IntervaloTiempo` |
| Sesión | Contexto en el que quedaron el trabajo y el usuario | `EstadoSesion` |
| Gasto | Registro monetario en MXN | `Gasto` |
| Activo / Aletargado | Indica si el proyecto ha tenido interacción reciente | Calculado, no se guarda |

Evita usar "actividad" como nombre de una categoría de tiempo. `Sesion` en el código existente se refiere al usuario que inició sesión.

---

# 9. Estados y ciclo vital

## 9.1. Estado

**Estado:** Canónico.

Condición que describe una situación actual de un elemento según reglas definidas.

El significado de un estado depende de la entidad a la que pertenece.

Por ejemplo, el estado de un pensamiento no tiene por qué utilizar las mismas reglas que el ciclo vital de un proyecto.

## 9.2. Ciclo vital del proyecto

**Estado:** Canónico.

Modelo conceptual que representa las etapas simbólicas por las que puede pasar un proyecto.

La visión contempla:

- Germinando.
- Creciendo.
- Floreciendo.
- Hibernando.

Archivado no es una etapa: es una marca independiente con fecha.

El ciclo vital no debe confundirse automáticamente con la actividad, la relevancia o la vitalidad.

## 9.3. Germinando

**Estado:** Canónico como término de la visión.

Etapa simbólica de un proyecto que está comenzando a tomar forma.

No implica necesariamente que tenga pocos pensamientos o una duración determinada.

## 9.4. Creciendo

**Estado:** Canónico como término de la visión.

Etapa simbólica en la que un proyecto está desarrollándose, incorporando contenido o definiendo sus posibilidades.

No equivale necesariamente a aumentar una puntuación numérica.

## 9.5. Floreciendo

**Estado:** Canónico como término de la visión.

Etapa simbólica que representa un proyecto desarrollado o especialmente fértil en su evolución.

No debe interpretarse como una obligación de producir resultados ni como una clasificación de éxito.

## 9.6. Hibernando

**Estado:** Canónico como término de la visión.

Estado simbólico que representa un proyecto temporalmente apartado de la actividad principal.

No significa que haya perdido importancia ni que deba generar recordatorios.

## 9.7. Archivado

**Estado:** Canónico.

Condición mediante la cual un elemento se retira de la actividad principal y se conserva según las reglas del sistema.

Archivar no equivale a eliminar ni implica necesariamente impedir la consulta, la restauración o la edición.

## 9.8. Completado

**Estado:** Provisional.

Estado que puede expresar que una acción representada por una Task se ha realizado.

Completar una acción no implica eliminar el pensamiento ni archivar el proyecto.

## 9.9. Eliminado

**Estado:** Canónico como concepto de ciclo de vida.

Condición resultante de una operación de eliminación solicitada o autorizada según las reglas del sistema.

Debe distinguirse de archivar, ocultar y marcar como completado.

Las consecuencias exactas de eliminar y las posibilidades de recuperación están pendientes de `DEC-008`.

## 9.10. Recuperación

**Estado:** Canónico.

Proceso de restaurar el acceso o el estado de un elemento que se había archivado, eliminado de forma recuperable o perdido temporalmente de la vista principal.

La recuperación debe respetar las reglas de conservación, historial e integridad.

---

# 10. Memoria e historial

## 10.1. Historial

**Estado:** Canónico.

Registro de acontecimientos relevantes que permite comprender cambios y evolución de los elementos.

El historial puede incluir creación, edición, relaciones, cambios de estado y otras operaciones expresamente definidas.

No implica que se almacene cada interacción realizada por el usuario.

## 10.2. Acontecimiento

**Estado:** Canónico.

Registro de algo que sucedió dentro de Cantask y que se conserva por una finalidad definida.

Un acontecimiento puede utilizarse para reconstruir una evolución, presentar actividad reciente o alimentar una línea temporal.

## 10.3. Registro fósil

**Estado:** Histórico / Nombre funcional conservado.

Herramienta propuesta que permite recuperar los pensamientos visitados recientemente.

El prototipo contemplaba una lista de los últimos 50 pensamientos visitados.

Su límite, persistencia y reglas definitivas siguen pendientes de aprobación.

El Registro fósil es principalmente un mecanismo de navegación; no debe confundirse con el historial completo ni con el versionado.

## 10.4. Historia viva

**Estado:** Nombre funcional conservado; definición provisional.

Representación de la evolución de un proyecto o pensamiento mediante acontecimientos significativos.

Puede incluir cambios de contenido, decisiones y relaciones, siempre que estas funciones se definan.

No implica necesariamente registrar todos los acontecimientos de forma exhaustiva.

## 10.5. Versionado

**Estado:** Canónico.

Mecanismo que conserva versiones anteriores de un elemento para consultar o recuperar su contenido histórico.

El versionado debe distinguirse de un simple registro de acontecimientos: un acontecimiento puede indicar que algo cambió sin contener una copia completa de su versión anterior.

## 10.6. Procedencia

**Estado:** Canónico.

Información que permite conocer el origen de un elemento o de un cambio, cuando ese dato se registra.

Puede ayudar a distinguir contenido introducido por el usuario, importado, generado o sugerido por el sistema.

## 10.7. Memoria profunda

**Estado:** Provisional; nombre funcional conservado.

Concepto propuesto para preservar contexto de mayor duración, como decisiones, evolución y conocimiento acumulado de un proyecto.

Todavía debe decidirse si corresponde a una combinación de historial, versiones, acontecimientos, resúmenes u otros mecanismos.

No debe asumirse que requiere IA.

## 10.8. Continuidad del espacio de trabajo

**Estado:** Canónico.

Capacidad de recuperar aspectos relevantes de la disposición visual y la navegación anterior.

Puede incluir ventanas, proyecto activo, selección, zoom y vista utilizada.

Se diferencia de la memoria de contenido: una cosa es conservar pensamientos y otra recordar cómo se presentaban.

---

# 11. Herramientas de exploración y asistencia

## 11.1. Serendipia

**Estado:** Nombre funcional canónico; implementación pendiente.

Herramienta de descubrimiento que propone pensamientos potencialmente relacionados, inicialmente mediante coincidencias de palabras clave.

Una coincidencia es una oportunidad de exploración, no una prueba de que dos pensamientos estén relacionados de manera significativa.

## 11.2. Eco del pensamiento

**Estado:** Nombre funcional canónico; implementación pendiente.

Herramienta propuesta para descubrir pensamientos semánticamente similares o conceptualmente relacionados.

Puede utilizar métodos convencionales o IA, según las decisiones técnicas futuras.

Sus resultados deben distinguirse de las relaciones confirmadas por el usuario.

## 11.3. Sugerencia

**Estado:** Canónico.

Propuesta generada por el sistema para que el usuario evalúe una posible acción, clasificación, relación o interpretación.

Una sugerencia no se considera aplicada hasta que se ejecute mediante el mecanismo autorizado.

## 11.4. Automatización

**Estado:** Canónico.

Operación ejecutada por el sistema sin requerir que el usuario realice manualmente cada paso.

La automatización debe tener un alcance y unas condiciones definidos. No implica autorización general para modificar cualquier dato.

## 11.5. Inteligencia artificial (IA)

**Estado:** Canónico.

Conjunto de técnicas utilizadas para realizar tareas como generar texto, analizar contenido, estimar similitudes o proponer relaciones.

En Cantask, la IA es una capacidad opcional. No es la fuente de verdad de los datos ni un requisito para que funcionen las operaciones esenciales.

## 11.6. Modelo local

**Estado:** Canónico.

Modelo de IA ejecutado en un entorno local, cuando el hardware y el software lo permiten.

Puede reducir la necesidad de enviar determinados datos a servicios externos, pero no garantiza por sí mismo privacidad absoluta, calidad uniforme ni ausencia de costes.

## 11.7. Servicio remoto de IA

**Estado:** Canónico.

Servicio externo que procesa solicitudes mediante modelos o capacidades de inteligencia artificial.

Su uso requiere definir los datos enviados, las condiciones de privacidad, las dependencias, los costes y el comportamiento cuando el servicio no está disponible.

## 11.8. Confirmación del usuario

**Estado:** Canónico.

Acto mediante el cual el usuario acepta explícitamente una propuesta o autoriza una operación.

Debe distinguirse de una mera visualización, una inferencia o una sugerencia generada automáticamente.

---

# 12. Interfaz y experiencia

## 12.1. Minimenu

**Estado:** Canónico como nombre funcional provisional.

Interfaz inicial compacta que presenta los proyectos o accesos principales de Cantask.

Su diseño definitivo y la relación con el escritorio están pendientes de decisiones de experiencia.

## 12.2. Escritorio

**Estado:** Canónico como concepto de interfaz.

Espacio visual principal donde se organizan y presentan las herramientas y los proyectos de Cantask.

No debe confundirse con el escritorio del sistema operativo, aunque pueda adoptar una metáfora visual semejante.

## 12.3. Ventana flotante

**Estado:** Canónico como patrón de interfaz.

Panel independiente que puede desplazarse y, si se decide, redimensionarse dentro del espacio de trabajo.

Su posición visual no debe convertirse en la fuente de verdad de los datos que presenta.

## 12.4. Foco visual

**Estado:** Canónico.

Elemento que actualmente recibe la atención de navegación o interacción dentro de la interfaz.

No equivale al foco actual de un proyecto ni demuestra atención humana.

## 12.5. Aplicación enfocada

**Estado:** Canónico.

Aplicación del sistema operativo que recibe actualmente la entrada o posee el foco de ventana.

La aplicación enfocada no demuestra por sí sola que el usuario esté prestando atención a su contenido.

## 12.6. Avatar

**Estado:** Canónico como concepto de experiencia.

Representación visual de un asistente o presencia contextual de Cantask.

La dirección de diseño disponible contempla un único avatar que puede adaptarse al proyecto activo. Los comportamientos específicos siguen pendientes.

El avatar no es una entidad que deba controlar la conservación, el estado o la importancia de los pensamientos.

## 12.7. Tema

**Estado:** Canónico.

Conjunto de decisiones visuales que determinan la apariencia de la interfaz, como colores, contraste y estilo.

Un tema no debe alterar el significado de los datos.

## 12.8. Atajo de teclado

**Estado:** Canónico.

Combinación de teclas asociada a una operación de Cantask.

Los atajos deben definirse de forma consistente y no ejecutar acciones destructivas de manera inesperada.

## 12.9. Inspector

**Estado:** Nombre funcional canónico; alcance pendiente.

Herramienta destinada a consultar o modificar información detallada de un elemento seleccionado.

## 12.10. Biblioteca

**Estado:** Nombre funcional canónico; alcance pendiente.

Herramienta destinada a consultar y organizar recursos conservados o referenciados en Cantask.

## 12.11. Terminal interna

**Estado:** Nombre funcional histórico; alcance pendiente.

Interfaz de comandos propios de Cantask.

No implica que el usuario tenga acceso a una terminal del sistema operativo ni que pueda ejecutar comandos arbitrarios.

---

# 13. Conservación, privacidad e integridad

## 13.1. Archivo

**Estado:** Canónico.

Operación que retira un elemento de la actividad principal mientras lo conserva de acuerdo con las reglas de Cantask.

Archivar no es una forma de eliminación automática.

## 13.2. Eliminación

**Estado:** Canónico.

Operación destinada a retirar un elemento según las reglas expresamente definidas.

Debe especificarse si la eliminación es recuperable, definitiva, local o propagada a otros almacenes.

## 13.3. Papelera

**Estado:** Provisional.

Espacio o mecanismo de recuperación para elementos eliminados de forma recuperable, si finalmente se incorpora.

No es equivalente al archivo: su propósito es facilitar la recuperación de una eliminación, no organizar contenido apartado de la actividad principal.

## 13.4. Persistencia

**Estado:** Canónico.

Capacidad de conservar información más allá de la sesión actual, de acuerdo con el mecanismo de almacenamiento elegido.

La persistencia no garantiza por sí sola que existan copias de seguridad o recuperación ante cualquier fallo.

## 13.5. Copia de seguridad

**Estado:** Canónico.

Copia de información destinada a permitir su recuperación ante pérdida, corrupción o errores.

Una exportación de datos puede servir como copia de seguridad si incluye la información necesaria y se ha comprobado que puede recuperarse.

## 13.6. Integridad de datos

**Estado:** Canónico.

Propiedad por la cual la información conserva su coherencia y cumple las reglas estructurales del sistema.

Incluye, entre otras cosas, evitar referencias inválidas, modificaciones parciales inconsistentes y pérdidas silenciosas.

## 13.7. Privacidad

**Estado:** Canónico.

Conjunto de garantías y controles relacionados con el acceso, uso, almacenamiento y divulgación de la información del usuario.

La privacidad requiere decisiones explícitas sobre el funcionamiento local, los servicios externos, el seguimiento contextual, las copias y la eliminación.

## 13.8. Funcionamiento local

**Estado:** Canónico.

Capacidad de ejecutar determinadas funciones y gestionar información en el dispositivo del usuario.

No implica automáticamente que todas las funciones de Cantask estén disponibles sin conexión ni que no existan comunicaciones externas.

## 13.9. Sincronización

**Estado:** Canónico.

Proceso de mantener información consistente entre diferentes dispositivos o almacenes.

No es equivalente a una copia de seguridad y requiere resolver conflictos, eliminaciones y cambios concurrentes.

## 13.10. Portabilidad

**Estado:** Canónico.

Capacidad de trasladar la información a otros entornos o formatos sin perder injustificadamente contenido, relaciones o contexto.

## 13.11. Importación

**Estado:** Canónico.

Proceso mediante el cual Cantask incorpora información procedente de un archivo, otra instalación o una fuente externa.

Debe validar los datos y aplicar las reglas de identidad, relaciones y conflictos definidas.

## 13.12. Exportación

**Estado:** Canónico.

Proceso mediante el cual Cantask genera una representación externa de la información para su respaldo, consulta, traslado o reutilización.

Una exportación debe documentar qué incluye y qué elementos no puede representar.

---

# 14. Métricas y conceptos de evolución

## 14.1. Estadística

**Estado:** Canónico.

Resumen cuantitativo de una característica de los datos o de la actividad registrada.

Una estadística describe lo que mide; no establece por sí misma si el usuario está progresando o trabajando bien.

## 14.2. Logro personal

**Estado:** Provisional; concepto histórico conservado.

Reconocimiento opcional de un acontecimiento o hito definido por el usuario o el sistema.

No debe implicar castigos, pérdida de rachas ni presión por mantener una frecuencia de uso.

## 14.3. Jardín de nodos olvidados

**Estado:** Nombre histórico conservado; definición pendiente.

Herramienta propuesta para revisar pensamientos que el sistema considera poco activos o poco relevantes.

El umbral histórico `RelevanceScore < 0.2` es provisional y no constituye una regla aprobada.

La herramienta debe fomentar la exploración voluntaria, no declarar que un pensamiento ha perdido su valor.

## 14.4. Regar

**Estado:** Metáfora histórica provisional.

Acción propuesta en el Jardín para expresar una intervención que recupera la relevancia o la atención dedicada a un pensamiento.

Su efecto real debe definirse antes de implementarse.

## 14.5. Compostar

**Estado:** Metáfora histórica provisional.

Acción propuesta para retirar un pensamiento de la actividad principal, históricamente asociada al archivado.

No debe interpretarse como eliminación definitiva mientras esa equivalencia no se apruebe expresamente.

## 14.6. Mutación de tipos

**Estado:** Nombre histórico conservado; función pendiente.

Propuesta del sistema para considerar que un pensamiento podría encajar mejor en otro tipo.

La mutación debe distinguirse de una reclasificación automática y no debe perder contenido ni historial.

---

# 15. Términos históricos y equivalencias

Esta sección permite interpretar documentación antigua sin perpetuar ambigüedades.

| Término histórico | Interpretación preferida | Precaución |
|---|---|---|
| Nodo | Pensamiento | Confirmar el contexto; puede referirse a un elemento gráfico |
| `RelevanceScore` | Valor o puntuación de relevancia | La fórmula histórica no está aprobada |
| Registro fósil | Historial de pensamientos visitados recientemente | No equivale al historial completo |
| Historia viva | Evolución contextual de un proyecto | El alcance todavía debe definirse |
| Task | Tipo de pensamiento orientado a una acción | No implica fechas límite |
| Idea | Tipo de pensamiento creativo | No exige convertirse en una tarea |
| Question | Tipo de pensamiento que representa una pregunta | Las respuestas tentativas no son hechos confirmados |
| Resource | Tipo de pensamiento centrado en un recurso | No garantiza un visor integrado |
| Concept | Tipo de pensamiento estructural | No equivale necesariamente a una carpeta |
| Vitalidad | Indicador histórico de un proyecto | No confundir con actividad |
| Crecimiento | Evolución o incorporación de contenido | La métrica histórica no está aprobada |
| Foco actual | Estimación de pertinencia contextual | No equivale a productividad |
| Jardín de nodos olvidados | Herramienta para revisar pensamientos poco activos | No debe borrar contenido |
| Mutación | Sugerencia de cambio de tipo | No implica cambio automático |
| Terminal | Terminal interna de Cantask | No implica shell del sistema operativo |
| Memoria profunda | Memoria contextual de largo plazo | No asumir que requiere IA |

---

# 16. Distinciones que nunca deben perderse

Estas reglas son especialmente importantes para diseñar funciones, redactar requisitos y generar código.

### 16.1. Pensamiento frente a proyecto

Un pensamiento es una unidad de contenido. Un proyecto es un contexto persistente que reúne y relaciona contenido.

Un proyecto no es simplemente una Task grande.

### 16.2. Jerarquía frente a relación semántica

La jerarquía organiza elementos. Una relación semántica expresa una conexión de significado.

Mover un pensamiento en una jerarquía no debe borrar automáticamente sus relaciones semánticas.

### 16.3. Prioridad frente a relevancia

La prioridad expresa una preferencia asignada por el usuario. La relevancia representa una estimación contextual.

No deben tratarse como dos nombres para la misma puntuación.

### 16.4. Relevancia frente a actividad

Un pensamiento puede ser poco consultado y seguir siendo muy relevante.

La ausencia de interacción no demuestra que haya perdido su valor.

### 16.5. Actividad frente a productividad

La actividad registra o describe interacciones. La productividad es una interpretación más amplia que no puede deducirse simplemente del tiempo de uso.

Cantask no debe utilizar el seguimiento de aplicaciones como una medida automática de productividad.

### 16.6. Vitalidad frente a ciclo vital

La vitalidad es un indicador propuesto. El ciclo vital es una representación simbólica de las etapas de un proyecto.

No deben fusionarse sin una decisión explícita.

### 16.7. Archivo frente a eliminación

Archivar conserva un elemento fuera de la actividad principal. Eliminar ejecuta una operación de retirada conforme a las reglas de eliminación.

Ambas acciones deben tener consecuencias diferenciadas y comprensibles.

### 16.8. Historial frente a Registro fósil

El historial registra acontecimientos relevantes. El Registro fósil facilita volver a pensamientos visitados recientemente.

Uno no sustituye necesariamente al otro.

### 16.9. Historial frente a versionado

El historial puede registrar que ocurrió un cambio. El versionado conserva estados anteriores del contenido.

Pueden coexistir sin ser equivalentes.

### 16.10. Sugerencia frente a decisión

Una sugerencia propone una posibilidad. Una decisión confirmada refleja una elección autorizada.

El sistema y la IA deben mantener esta diferencia.

### 16.11. Contexto frente a inferencia

El contexto reúne información disponible. Una inferencia es una interpretación derivada de esa información.

Una inferencia no debe presentarse como un hecho comprobado.

### 16.12. Persistencia frente a respaldo

La persistencia conserva datos durante el funcionamiento normal. El respaldo permite recuperarlos ante determinados fallos.

Se necesitan estrategias diferenciadas.

### 16.13. Funcionamiento local frente a funcionamiento offline

Una función puede ejecutarse localmente y aun así depender de servicios externos para otras operaciones.

Debe especificarse qué capacidades funcionan sin conexión.

### 16.14. Interfaz frente a modelo de datos

La interfaz presenta y permite manipular la información. El modelo de datos define qué información existe y cómo se relaciona.

Cambiar una vista no debe crear accidentalmente una segunda copia del contenido.

### 16.15. Automatización frente a autonomía

La automatización ejecuta operaciones sin intervención manual en cada paso. La autonomía del usuario establece los límites y permisos de esas operaciones.

La existencia de automatizaciones no autoriza al sistema a decidir sin restricciones.

---

# 17. Convenciones de escritura y documentación

Para mantener la coherencia en los documentos y en las futuras instrucciones a herramientas de IA, se establecen estas convenciones.

## 17.1. Idioma

La documentación conceptual y funcional se redactará principalmente en español.

Los nombres históricos de funciones y los identificadores técnicos podrán conservarse en inglés cuando faciliten la compatibilidad con prototipos o código.

## 17.2. Términos preferidos

Utilizar de forma consistente:

- Pensamiento, en lugar de alternar libremente entre pensamiento y nodo.
- Proyecto, para el contexto persistente.
- Relación semántica, cuando se hable de conexiones de significado.
- Jerarquía, cuando se hable de organización padre-hijo.
- Prioridad, para la preferencia asignada por el usuario.
- Relevancia, para la estimación contextual.
- Actividad, para las interacciones registradas.
- Vitalidad, únicamente con el significado que finalmente se apruebe.
- Ciclo vital, para las etapas simbólicas del proyecto.
- Archivo, para retirar un elemento de la actividad principal sin equipararlo a eliminación.
- Historial, para acontecimientos registrados.
- Versionado, para conservar versiones anteriores.
- Sugerencia, para propuestas que todavía no se han confirmado.

## 17.3. Identificadores técnicos

Los nombres como `RelevanceScore` pueden conservarse en documentos técnicos cuando se refieran a identificadores concretos.

No deben utilizarse como sustitutos de una definición conceptual.

## 17.4. Nombres de funciones

Los nombres distintivos de Cantask, como Serendipia, Eco del pensamiento, Registro fósil y Jardín de nodos olvidados, pueden utilizarse como nombres de producto.

Cada uno debe tener una descripción funcional que explique su propósito, evitando depender únicamente de la metáfora.

## 17.5. Términos nuevos

Antes de introducir un término nuevo en la documentación oficial:

1. Comprobar si el concepto ya existe.

2. Determinar si realmente se necesita un concepto distinto.

3. Definir el término y diferenciarlo de los conceptos cercanos.

4. Añadirlo al glosario.

5. Actualizar los documentos afectados.

No deben crearse términos diferentes únicamente para describir el mismo concepto desde distintos documentos.

## 17.6. Términos pendientes

Cuando una definición dependa de una decisión abierta, debe indicarse expresamente.

No se debe presentar una fórmula, un umbral, un comportamiento o una estructura provisional como una especificación aprobada.

---

# 18. Reglas para asistentes de IA y herramientas de desarrollo

Cualquier IA que trabaje sobre Cantask debe seguir estas instrucciones.

1. Leer este glosario junto con los documentos pertinentes antes de modificar conceptos fundamentales.

2. Utilizar los términos preferidos y conservar los términos históricos cuando sea necesario para la compatibilidad.

3. No inventar decisiones que no estén registradas.

4. No convertir una propuesta en un requisito confirmado.

5. No eliminar funciones del inventario porque no formen parte de la etapa actual.

6. No confundir prioridad, relevancia, actividad, vitalidad y ciclo vital.

7. No confundir jerarquía y relación semántica.

8. No asumir que archivar equivale a eliminar.

9. En la v1, cada pensamiento pertenece a un solo proyecto; no asumir que será así en versiones futuras.

10. No introducir automatizaciones destructivas sin autorización definida.
11. No considerar una inferencia de IA como un hecho confirmado.
12. Si encuentra contradicciones, identificarlas y proponer cómo resolverlas.
13. Si una tarea exige decidir algo pendiente, exponer las alternativas antes de modificar el modelo.
14. Si una decisión aprobada contradice una definición provisional, actualizar el glosario y los documentos afectados.
15. Evitar cambios de nombres, estructuras o comportamientos que no sean necesarios para el objetivo solicitado.

Estas reglas buscan reducir las interpretaciones divergentes entre distintas herramientas y sesiones de trabajo.

---

# 19. Cuestiones terminológicas pendientes

El glosario no resuelve las siguientes decisiones. Solo establece cómo hablar de ellas mientras se aclaran.

| Tema | Decisión relacionada |
|---|---|
| Definición definitiva de los cinco tipos | DEC-002 |
| Fórmula y significado de relevancia | DEC-003 |
| Significado y cálculo de vitalidad | DEC-004 |
| Pertenencia única o múltiple a proyectos | DEC-006 |
| Tipos y dirección de las relaciones | DEC-007 |
| Archivo, eliminación y recuperación | DEC-008 |
| Alcance del historial y versionado | DEC-009 |
| Definición de contexto registrado | DEC-012 |
| Relación entre notas, Diario y memoria | DEC-013 |
| Métodos de Serendipia y Eco | DEC-014 |
| Significado de estadísticas y logros | DEC-017 |
| Semántica del Jardín y la mutación | DEC-018 |
| Definición de recursos y adjuntos | DEC-019 |
| Funcionamiento local y offline | DEC-021 |
| Límites de la IA y la automatización | DEC-022 |
| Semántica de actividad y notificaciones | DEC-027 |

Cuando una decisión quede confirmada, deberá actualizarse su definición correspondiente.

---

# 20. Registro de cambios

| Versión | Cambio |
|---|---|
| 0.1 | Creación del glosario canónico inicial, definición de conceptos fundamentales, entidades, tipos de pensamiento, relaciones, métricas, estados, historial, herramientas, privacidad y convenciones documentales. |

Las futuras modificaciones deberán registrar los términos añadidos, renombrados, redefinidos o sustituidos y explicar su impacto sobre los documentos existentes.

---

# 21. Criterio de éxito del glosario

Este documento cumple su propósito cuando una persona o IA puede leer la documentación de Cantask y distinguir sin ambigüedad:

- Qué es un proyecto y qué es un pensamiento.
- Qué diferencia una jerarquía de una relación semántica.
- Qué significan prioridad, relevancia, actividad y vitalidad.
- Qué implica el ciclo vital de un proyecto.
- Qué diferencia archivo, eliminación, historial y versionado.
- Qué funciones son herramientas de exploración y cuáles son mecanismos de conservación.
- Qué operaciones son automáticas y cuáles requieren autorización.
- Qué decisiones están confirmadas y cuáles siguen pendientes.

**Estado final:** borrador terminológico de referencia. Las definiciones marcadas como provisionales deberán revisarse cuando se resuelvan las decisiones correspondientes en `CANTASK_DECISIONS.md`.
