# CANTASK_ROADMAP.md

**Proyecto:** Cantask  

**Versión:** 0.1  

**Estado:** Borrador de planificación  

**Tipo de documento:** Hoja de ruta conceptual y funcional  

**Documentos relacionados:**

- `CANTASK_VISION.md`
- `CANTASK_FUNCTIONAL_SPEC.md`
- `CANTASK_CORE.md`
- `CANTASK_DECISIONS.md`

---


> **Revisión 2026-12-16.** Hay una sola v1, que une el núcleo de Cantask y la base de CanTime. Las etapas siguientes describen la evolución completa. Qué se implementa lo define `../CANTASK_SPEC_V1.md`; ante una contradicción, manda ese archivo.

## 1. Propósito

Este documento establece una ruta para transformar la visión de Cantask en un sistema funcional, coherente, verificable y ampliable.

No es una lista definitiva de tareas de programación ni un calendario con fechas comprometidas. Es una guía de evolución que determina:

- Qué debe aclararse antes de avanzar.
- Qué capacidades deben construirse primero.
- Qué funciones dependen de otras.
- Qué resultados deben obtenerse en cada etapa.
- Cómo comprobar que una etapa está suficientemente terminada.
- Qué funciones pueden posponerse sin perder su lugar en la visión.
- Cómo incorporar cambios sin desorganizar el proyecto.

El roadmap deberá actualizarse conforme se resuelvan decisiones, se prueben ideas y se conozcan las limitaciones reales de la implementación.

## 2. Objetivo general

Construir Cantask como un entorno cognitivo personal capaz de preservar pensamientos, conectar ideas y permitir que los proyectos se retomen con continuidad, sin depender de sistemas de productividad convencionales ni de una IA obligatoria.

La evolución debe avanzar desde un núcleo de información fiable hacia una experiencia de exploración, contexto, memoria y asistencia cada vez más rica.

La prioridad no es acumular funciones rápidamente, sino conseguir que las funciones existentes se integren en un sistema coherente.

## 3. Reglas de planificación

### 3.1. Etapas basadas en resultados

Una etapa no se considera completada simplemente porque se haya programado una lista de funciones.

Debe producir una capacidad verificable y cumplir sus criterios de salida.

### 3.2. Dependencias explícitas

No se debe construir una función avanzada sobre una regla conceptual que todavía puede cambiar de forma importante.

Ejemplos:

- La eliminación depende de las reglas de pertenencia y conservación.
- La vitalidad depende de la definición de relevancia y actividad.
- El Canvas depende del modelo de relaciones.
- La memoria profunda depende de la definición del historial.
- La IA depende de datos y operaciones que el núcleo pueda ofrecer de manera fiable.

### 3.3. Desarrollo incremental

Cada etapa debe producir algo que pueda probarse antes de añadir nuevas capas.

No es necesario esperar a completar todo Cantask para validar si las decisiones fundamentales funcionan.

### 3.4. Separación entre alcance y prioridad

Una función puede pertenecer a la visión completa y no formar parte de la primera versión.

Posponerla no significa descartarla.

### 3.5. Sin fechas artificiales

No se asignarán fechas de entrega hasta conocer el alcance de cada etapa, la arquitectura elegida y la capacidad real de desarrollo.

Las estimaciones deberán realizarse cuando existan tareas suficientemente definidas.

---

# 4. Vista general de la hoja de ruta

La siguiente secuencia es una propuesta de trabajo, no un compromiso irreversible.

| Etapa | Nombre | Resultado principal |
|---|---|---|
| 0 | Consolidación documental | Una visión coherente y decisiones críticas identificadas |
| 1 | Diseño lógico | Modelo de información y reglas de comportamiento definidos |
| 2 | Núcleo persistente | Proyectos y pensamientos fiables |
| 3 | Organización y navegación | Jerarquía, relaciones, búsqueda y acceso al contenido |
| 4 | Experiencia Cantask | Interfaz, escritorio y continuidad visual |
| 5 | Memoria y exploración | Historial, Serendipia y recuperación contextual |
| 6 | Herramientas avanzadas | Canvas, terminal, Biblioteca y otras herramientas |
| 7 | Contexto y personalización | Avatar, seguimiento opcional y ambientes adaptativos |
| 8 | Inteligencia asistida | IA opcional, sugerencias y modelos locales o remotos |
| 9 | Expansión y madurez | Portabilidad ampliada, sincronización y nuevas capacidades |

Las etapas pueden solaparse cuando sus dependencias estén resueltas. La numeración indica una dirección general, no obliga a terminar todas las funciones de una etapa antes de explorar otra.

---

# 5. Etapa 0: consolidación documental

**Estado:** En preparación  

**Prioridad:** Crítica  

**Dependencias:** Ninguna

## Objetivo

Convertir los documentos actuales en una base conceptual coherente antes de elegir una arquitectura técnica.

## Trabajo previsto

1. Revisar la visión general de Cantask.

2. Conservar el inventario completo de funciones históricas.

3. Identificar contradicciones entre la visión y las especificaciones.

4. Resolver o delimitar las decisiones conceptuales críticas.

5. Establecer la terminología oficial.

6. Definir los límites de la primera versión.

7. Identificar las funciones que pueden investigarse sin comprometer el núcleo.

## Decisiones especialmente importantes

- Alcance inicial: `DEC-001`.
- Tipos de pensamiento: `DEC-002`.
- Relevancia y prioridad: `DEC-003`.
- Pertenencia a proyectos: `DEC-006`.
- Jerarquía y relaciones: `DEC-007`.
- Conservación y eliminación: `DEC-008`.
- Privacidad y almacenamiento: `DEC-021`.

No es necesario resolver todas las decisiones de Cantask en esta etapa. Sí es necesario resolver las que podrían obligar a reconstruir el núcleo.

## Entregables

- Documentación conceptual revisada.
- Registro de decisiones actualizado.
- Alcance inicial definido.
- Glosario de conceptos.
- Lista de requisitos confirmados, propuestos y aplazados.

## Criterios de salida

- No existen contradicciones críticas sin identificar.
- Las decisiones esenciales tienen una resolución o una estrategia explícita para investigarlas.
- El alcance inicial puede describirse sin depender de funciones avanzadas.
- Se sabe qué información debe conservar el sistema y qué operaciones puede realizar el usuario.

**No avanzar a una arquitectura definitiva mientras sigan sin aclararse las decisiones que alteran la estructura fundamental de los datos.**

---

# 6. Etapa 1: diseño lógico

**Estado:** Pendiente  

**Prioridad:** Crítica  

**Dependencia:** Etapa 0

## Objetivo

Traducir el modelo conceptual a reglas lógicas precisas, todavía sin elegir necesariamente un lenguaje de programación o una tecnología concreta.

## Trabajo previsto

### 6.1. Definir las entidades

Precisar los atributos y responsabilidades de:

- Proyecto.
- Pensamiento.
- Relación.
- Estado y ciclo vital.
- Historial y acontecimientos.
- Recursos y adjuntos.
- Contexto de trabajo.
- Notas personales.
- Preferencias de visualización.

No todas estas categorías tienen que convertirse en entidades independientes en la implementación. El diseño deberá determinar cuáles requieren identidad y ciclo de vida propios.

### 6.2. Definir las operaciones

Documentar qué significa:

- Crear un pensamiento.
- Editar un pensamiento.
- Cambiar su tipo.
- Moverlo dentro de una jerarquía.
- Crear o eliminar una relación.
- Archivar un pensamiento.
- Restaurar un pensamiento.
- Eliminar un elemento.
- Archivar un proyecto.
- Exportar o importar información.

### 6.3. Definir invariantes

Establecer qué condiciones nunca deben romperse.

Ejemplos:

- Un pensamiento conserva su identidad al editarse.
- El decaimiento de relevancia no elimina información.
- Una relación no debe apuntar a un elemento inexistente sin una política explícita.
- Archivar no equivale automáticamente a borrar.
- Las sugerencias automáticas no se confunden con decisiones confirmadas.
- Una operación fallida no debe dejar datos parcialmente modificados sin recuperación.

### 6.4. Definir el comportamiento ante errores

Documentar qué ocurre ante:

- Cierre inesperado.
- Datos incompletos.
- Importaciones inválidas.
- Referencias rotas.
- Conflictos de edición.
- Fallos de almacenamiento.
- Actualizaciones incompatibles del formato de datos.

## Entregables

- Modelo lógico.
- Catálogo de operaciones.
- Reglas de integridad.
- Especificación de persistencia a nivel conceptual.
- Casos de prueba derivados de las invariantes.

## Criterios de salida

Las operaciones fundamentales pueden describirse con entradas, resultados esperados, errores posibles y reglas de conservación.

---

# 7. Etapa 2: núcleo persistente

**Estado:** Pendiente  

**Prioridad:** Crítica  

**Dependencia:** Etapa 1

## Objetivo

Conseguir que Cantask pueda almacenar, recuperar y modificar información de forma fiable antes de construir todas las herramientas visuales.

## Alcance funcional previsto

- Crear y gestionar proyectos.
- Crear, editar y consultar pensamientos.
- Mantener identificadores estables.
- Guardar las relaciones admitidas por el diseño lógico.
- Conservar los datos al cerrar y volver a abrir la aplicación.
- Aplicar las reglas de archivo y eliminación aprobadas.
- Gestionar errores básicos de almacenamiento.
- Permitir una exportación inicial de respaldo, si ya está definida en el alcance.
- Verificar la integridad de los datos.

La implementación de relaciones complejas podrá avanzar en paralelo con otras partes si no compromete las reglas esenciales del modelo.

## Pruebas fundamentales

1. Crear un proyecto y reiniciar Cantask.

2. Crear pensamientos y comprobar que persisten.

3. Editar un pensamiento sin cambiar su identidad.

4. Crear relaciones y comprobar que se conservan.

5. Archivar y restaurar según las reglas definidas.

6. Intentar operaciones inválidas y verificar que no corrompan los datos.

7. Cerrar la aplicación durante operaciones de prueba y evaluar la recuperación.

8. Exportar los datos y comprobar que la información esencial se conserva.

## Entregable

Un núcleo funcional que pueda operar sin necesitar el avatar, el Canvas, la IA ni otras herramientas avanzadas.

## Criterios de salida

- La información sobrevive a reinicios normales.
- Las operaciones principales cumplen las reglas lógicas.
- Los identificadores y las relaciones permanecen consistentes.
- Los errores no provocan pérdidas silenciosas.
- Existe una estrategia comprobada de respaldo y recuperación apropiada para el alcance inicial.

**Esta etapa es uno de los hitos más importantes de Cantask.** La interfaz puede cambiar muchas veces; la pérdida de información comprometería la confianza en todo el sistema.

---

# 8. Etapa 3: organización y navegación

**Estado:** Pendiente  

**Prioridad:** Alta  

**Dependencia:** Etapa 2

## Objetivo

Permitir que el usuario organice, encuentre y recorra sus pensamientos sin depender de una única forma de visualización.

## Alcance previsto

- Jerarquía padre-hijo, si queda confirmada.
- Relaciones semánticas.
- Navegación entre proyectos y pensamientos.
- Búsqueda global.
- Edición del contenido.
- Reordenamiento.
- Plantillas iniciales para tipos de pensamiento.
- Vista de detalles o Inspector básico.
- Apertura de recursos mediante el mecanismo aprobado.
- Indicadores comprensibles del estado de cada elemento.

## Consideraciones

La búsqueda y la navegación deben funcionar aunque el usuario no recuerde dónde guardó un pensamiento.

La jerarquía no debe convertirse en el único medio para encontrar información.

Las plantillas deben facilitar la captura sin obligar al usuario a completar campos innecesarios.

## Entregable

Un entorno de organización utilizable que permita trabajar con un conjunto creciente de proyectos y pensamientos.

## Criterios de salida

- El usuario puede crear y encontrar contenido sin seguir una secuencia rígida.
- Las relaciones no desaparecen por reorganizar la jerarquía.
- La búsqueda produce resultados útiles y permite abrirlos.
- El sistema distingue los diferentes tipos de pensamiento según las reglas aprobadas.

---

# 9. Etapa 4: experiencia Cantask

**Estado:** Pendiente  

**Prioridad:** Alta  

**Dependencia:** Etapas 2 y 3

## Objetivo

Construir la experiencia visual característica de Cantask sin sacrificar estabilidad ni facilidad de uso.

## Alcance previsto

- Pantalla inicial y minimenu de proyectos.
- Escritorio o espacio de trabajo.
- Barra superior y navegación.
- Ventanas o paneles según el diseño elegido.
- Tema claro y oscuro.
- Reloj, si se mantiene.
- Selección y foco visual.
- Guardado y recuperación de posiciones y tamaños.
- Apertura y cierre de ventanas.
- Orden de superposición.
- Adaptación a distintas resoluciones.
- Atajos básicos de teclado.
- Estados vacíos y mensajes de error comprensibles.

## Continuidad del espacio de trabajo

La experiencia debe permitir que el usuario retome el contexto anterior cuando resulte útil.

El sistema podrá conservar, según lo que se apruebe:

- Proyecto abierto.
- Pensamiento seleccionado.
- Ventanas abiertas.
- Posiciones y tamaños.
- Zoom.
- Vista utilizada.
- Paneles visibles.

No es necesario implementar todos estos aspectos simultáneamente. Deben priorizarse los que tengan mayor impacto en la recuperación del contexto.

## Entregable

Una experiencia visual integrada con el núcleo de datos, no una interfaz aislada que almacene su propia versión de la información.

## Criterios de salida

- La navegación funciona de forma predecible.
- Las ventanas no se pierden ni se superponen de forma inutilizable.
- El estado visual se recupera de manera consistente.
- La interfaz permite acceder a las funciones esenciales mediante teclado y controles visibles.
- Los errores visuales no comprometen la persistencia del contenido.

---

# 10. Etapa 5: memoria y exploración

**Estado:** Pendiente  

**Prioridad:** Alta  

**Dependencia:** Núcleo persistente y modelo de relaciones

## Objetivo

Hacer que Cantask no solo almacene pensamientos, sino que ayude a recuperar contexto, reconocer conexiones y volver a ideas anteriores.

## Alcance previsto

### 10.1. Registro fósil

Recuperar los pensamientos visitados recientemente, con apertura directa y reglas de conservación definidas.

### 10.2. Historial

Registrar los acontecimientos que realmente aporten valor para comprender la evolución de proyectos y pensamientos.

### 10.3. Serendipia

Descubrir posibles conexiones mediante palabras clave u otros métodos no dependientes de IA.

### 10.4. Continuidad contextual

Facilitar el regreso a proyectos, pensamientos y espacios de trabajo utilizados anteriormente.

### 10.5. Diario y notas

Integrar estas herramientas si sus funciones y su relación con los pensamientos ya están definidas.

## Funciones que pueden posponerse

- Versionado profundo.
- Reconstrucción completa de sesiones antiguas.
- Análisis avanzado de patrones.
- Resúmenes automáticos.
- Recuperación contextual mediante IA.

## Criterios de salida

- El usuario puede recuperar pensamientos recientes.
- Los acontecimientos registrados son comprensibles.
- Las sugerencias de conexión no se presentan como verdades confirmadas.
- El historial no introduce cambios inesperados en el contenido.
- Las funciones de memoria respetan los controles de privacidad.

---

# 11. Etapa 6: herramientas avanzadas

**Estado:** Pendiente  

**Prioridad:** Media  

**Dependencia:** Núcleo estable y navegación funcional

## Objetivo

Ampliar las formas de interactuar con el conocimiento almacenado sin duplicar información ni convertir cada herramienta en un sistema independiente.

## Herramientas candidatas

| Herramienta | Propósito |
|---|---|
| ThoughtCanvas | Explorar visualmente pensamientos y relaciones |
| Biblioteca | Organizar recursos externos y adjuntos |
| Inspector | Examinar y modificar detalles de un elemento |
| Terminal interna | Ejecutar comandos propios de Cantask |
| Línea temporal | Comprender la evolución de proyectos y pensamientos |
| Mapa de fases | Representar etapas del proyecto |
| Galería | Explorar contenidos visuales o entidades creativas |
| Jardín de nodos olvidados | Revisar voluntariamente pensamientos poco activos |
| Mutación de tipos | Sugerir cambios de clasificación |
| Estadísticas | Comprender características del contenido y su evolución |

## Estrategia de incorporación

Cada herramienta debe incorporarse cuando exista un caso de uso concreto y el núcleo ya ofrezca los datos que necesita.

El orden entre ellas puede cambiar según su valor y su coste de implementación.

### ThoughtCanvas

Debe consumir los pensamientos y relaciones existentes, no crear una estructura paralela incompatible.

### Biblioteca

Debe distinguir referencias externas de archivos almacenados localmente.

### Terminal

Debe limitar sus operaciones a las capacidades autorizadas de Cantask en su primera versión, si se incorpora.

### Jardín y mutación

Deben funcionar como herramientas voluntarias de exploración. No deben archivar, borrar o reclasificar información automáticamente.

## Criterios de salida

- Cada herramienta resuelve una necesidad identificable.
- No duplica el almacenamiento del núcleo.
- Sus acciones respetan las reglas de identidad, historial y conservación.
- La ausencia de una herramienta no impide utilizar el resto del sistema.

---

# 12. Etapa 7: contexto y personalización

**Estado:** Pendiente  

**Prioridad:** Media  

**Dependencias:** Experiencia visual estable, privacidad definida y modelo contextual

## Objetivo

Introducir las características que hacen que Cantask se adapte al contexto de cada proyecto y a las preferencias del usuario.

## 12.1. Avatar 3D

**v1:** el avatar son sprites PNG. El 3D corresponde a esta etapa futura.

Incorporar un único avatar adaptable al proyecto activo, si se confirma el alcance visual definido en la visión.

Posibles capacidades:

- Animaciones y expresiones.
- Estados contextuales.
- Personalidad visual.
- Reacciones discretas a cambios de proyecto.
- Personalización.
- Modo oculto o reducido.

El avatar no debe controlar la existencia, prioridad ni conservación de los pensamientos.

Debe mantener un comportamiento básico sin IA.

## 12.2. Contexto de trabajo

Investigar cómo registrar información contextual útil sin confundirla con productividad.

## 12.3. Seguimiento de aplicaciones

Incorporarlo solo si se aprueban las reglas de privacidad y existe una forma fiable de:

- Detectar la aplicación enfocada.
- Registrar el contexto permitido.
- Asociar información con proyectos cuando corresponda.
- Pausar la captura.
- Excluir aplicaciones.
- Consultar y eliminar registros.

## 12.4. Ambientes y música

Evaluar música ambiental y adaptación visual como funciones opcionales, sin convertirlas en dependencias de la experiencia principal.

## Criterios de salida

- La personalización es opcional.
- La información contextual tiene un propósito definido.
- El usuario conserva el control de la captura.
- Las inferencias no se presentan como hechos.
- El avatar y los ambientes no interfieren con el acceso a los datos.

---

# 13. Etapa 8: inteligencia asistida

**Estado:** Pendiente  

**Prioridad:** Media  

**Dependencias:** Núcleo estable, relaciones definidas y política de privacidad

## Objetivo

Incorporar capacidades de IA que aporten valor real sin hacer que Cantask dependa de ellas para funcionar.

## Funciones candidatas

- Eco del pensamiento mediante similitud semántica.
- Sugerencias de relaciones.
- Resúmenes de contexto.
- Ayuda para retomar proyectos.
- Exploración asistida.
- Detección de posibles contradicciones.
- Clasificación sugerida.
- Asistencia contextual.
- Generación de hipótesis o alternativas.
- Adaptación del comportamiento del avatar, si se considera conveniente.

## Requisitos previos

Antes de incorporar cada función deben definirse:

- El problema que resuelve.
- Los datos que necesita.
- Si puede funcionar sin IA.
- Si utiliza procesamiento local o remoto.
- Su coste y sus limitaciones.
- Cómo comunica la incertidumbre.
- Qué decisiones requieren confirmación.
- Cómo se desactiva.

## Modelos locales y remotos

La compatibilidad con modelos locales y proveedores remotos debe evaluarse como una decisión técnica posterior.

No debe asumirse que los modelos locales ofrecerán siempre la misma calidad, velocidad o consumo de recursos que un servicio remoto.

Tampoco debe asumirse que todas las funciones necesitan un modelo generativo.

## Criterios de salida

- Cantask sigue funcionando cuando la IA está desactivada.
- Las sugerencias pueden aceptarse, rechazarse o ignorarse.
- Las operaciones automáticas tienen límites definidos.
- El usuario conoce cuándo se utiliza un servicio externo.
- Los costes y las dependencias están controlados.

---

# 14. Etapa 9: expansión y madurez

**Estado:** Aplazado  

**Prioridad:** Variable según necesidades

## Objetivo

Ampliar Cantask cuando el núcleo, la experiencia y las herramientas principales hayan demostrado ser útiles y estables.

## Funciones candidatas

- Sincronización entre dispositivos.
- Copias de seguridad automatizadas.
- Exportación avanzada a Markdown, HTML u OPML.
- Colaboración.
- Extensiones y herramientas adicionales.
- Integraciones externas.
- Plantillas avanzadas.
- Personalización por proyecto.
- Entidades creativas y nuevas formas de representación.
- Funciones de IA más sofisticadas.
- Mejoras de accesibilidad y adaptación a diferentes dispositivos.

Estas funciones no están descartadas. Su incorporación dependerá de las decisiones pendientes, la demanda real y las limitaciones de la arquitectura elegida.

## Criterios de salida

No existe un punto único de finalización para esta etapa. Cada ampliación deberá cumplir los criterios de calidad, privacidad, integridad y coherencia de Cantask.

---

# 15. Dependencias entre capacidades

La siguiente representación resume las dependencias principales.

```text
CONSOLIDACIÓN DOCUMENTAL
          |
          v
       DISEÑO LÓGICO
          |
          v
    NÚCLEO PERSISTENTE
          |
          +----------------------+
          |                      |
          v                      v
 ORGANIZACIÓN Y NAVEGACIÓN   INTEGRIDAD Y RESPALDO
          |
          v
   EXPERIENCIA CANTASK
          |
          +----------------------+
          |                      |
          v                      v
 MEMORIA Y EXPLORACIÓN    HERRAMIENTAS AVANZADAS
          |                      |
          +-----------+----------+
                      |
                      v
             CONTEXTO Y PERSONALIZACIÓN
                      |
                      v
                IA OPCIONAL
                      |
                      v
              EXPANSIÓN Y MADUREZ
```

Este esquema no impide investigar funciones en paralelo. Indica que una implementación integrada debe respetar las dependencias conceptuales y de datos.

Por ejemplo, es posible investigar la apariencia del avatar antes de que exista el núcleo completo. Sin embargo, no conviene vincularlo definitivamente con estados de relevancia que todavía no se han definido.

---

# 16. Alcance de la primera versión (v1)

**Confirmado:** una sola v1 con notas persistentes, conversión de notas en pensamientos con tipo, creación y búsqueda de pensamientos, avatar PNG en menú y escritorio, y cronómetro con registro de tiempo y gastos. El orden de trabajo son las tareas T00-T16 de `../CANTASK_SPEC_V1.md`.

Lo que sigue es el análisis previo.

El MVP debe determinarse formalmente en `CANTASK_DECISIONS.md`. Hasta entonces, el siguiente conjunto es una propuesta para orientar la discusión.

## Capacidades candidatas esenciales

- Crear y gestionar proyectos.
- Crear, editar y consultar pensamientos.
- Conservar los datos de forma persistente.
- Mantener la identidad de los pensamientos.
- Navegar por los elementos según las reglas de organización aprobadas.
- Buscar contenido.
- Gestionar las relaciones esenciales.
- Archivar y recuperar elementos cuando corresponda.
- Recuperar información después de cerrar y abrir Cantask.
- Proteger la integridad de los datos.
- Exportar o respaldar la información de manera verificable.

## Capacidades que podrían esperar

- Avatar 3D completo.
- Seguimiento automático de aplicaciones.
- IA generativa.
- Eco semántico avanzado.
- Sincronización.
- Colaboración.
- Música adaptativa.
- Logros.
- Jardín de nodos olvidados.
- Terminal avanzada.
- Versionado profundo.

**Importante:** la interfaz característica de Cantask puede formar parte de una primera versión visual temprana, aunque el conjunto completo de herramientas avanzadas se posponga. La decisión depende de qué experiencia mínima quieras validar.

---

# 17. Estrategia de pruebas y validación

Las pruebas deben acompañar el desarrollo, no aparecer únicamente al final.

## 17.1. Integridad

Comprobar que crear, editar, relacionar, archivar y restaurar elementos no produzca pérdidas o inconsistencias.

## 17.2. Continuidad

Comprobar que el usuario pueda volver a un proyecto después de una interrupción y recuperar suficiente contexto para continuar.

## 17.3. Recuperación

Comprobar que las búsquedas, el historial y la navegación permitan encontrar pensamientos cuyo lugar exacto se ha olvidado.

## 17.4. Autonomía

Comprobar que las sugerencias, la relevancia y la automatización no modifiquen silenciosamente las decisiones del usuario.

## 17.5. Privacidad

Comprobar que las funciones de contexto y las integraciones respeten los permisos y controles definidos.

## 17.6. Usabilidad

Comprobar que registrar un pensamiento siga siendo sencillo y que la interfaz no exija mantener una organización perfecta.

## 17.7. Evolución

Comprobar que se puedan añadir funciones sin romper las invariantes del núcleo.

---

# 18. Riesgos principales

| Riesgo | Consecuencia | Estrategia preventiva |
|---|---|---|
| Elegir arquitectura demasiado pronto | Rehacer componentes fundamentales | Resolver decisiones críticas antes de comprometer el diseño |
| Intentar construir todo simultáneamente | Desarrollo lento y difícil de validar | Trabajar por resultados verificables |
| Perder funciones históricas | Empobrecimiento de la visión | Mantener inventario y trazabilidad |
| Confundir actividad con importancia | Pensamientos valiosos relegados | Separar relevancia, prioridad y actividad |
| Eliminar datos por simplificar el modelo | Pérdida de confianza | Definir explícitamente archivo y eliminación |
| Sobrecargar la interfaz | Dificultad para recuperar contexto | Incorporar herramientas según necesidades reales |
| Dependencia excesiva de IA | Costes y fallos que bloquean funciones | Mantener un núcleo autónomo |
| Seguimiento invasivo | Pérdida de privacidad | Captura explícita, limitada y controlable |
| Sobreingeniería | Complejidad prematura | Incorporar abstracciones cuando resuelvan problemas reales |
| Cambios documentales contradictorios | Implementaciones incompatibles | Registrar decisiones y actualizar documentos dependientes |

---

# 19. Gestión del cambio

El roadmap debe tratarse como un documento vivo.

Cuando aparezca una nueva función o se modifique una decisión:

1. Registrar la idea en el documento funcional o en el registro de decisiones.

2. Determinar si afecta a una etapa existente.

3. Identificar las dependencias.

4. Evaluar su impacto sobre la visión y el núcleo.

5. Decidir si se incorpora, aplaza, modifica o descarta.

6. Actualizar este roadmap cuando cambie el orden de trabajo.

7. Registrar el motivo del cambio.

No se deben mover funciones a una etapa posterior únicamente para ocultar una dificultad. Debe quedar claro si el aplazamiento responde a prioridad, incertidumbre, coste o dependencia.

---

# 20. Seguimiento del progreso

Cada etapa debe registrar:

- **Estado:** pendiente, en preparación, en curso, bloqueada o completada.
- **Objetivo:** capacidad que se busca conseguir.
- **Dependencias:** decisiones y etapas necesarias.
- **Entregables:** documentación, diseño, implementación o pruebas.
- **Criterios de salida:** condiciones verificables para considerarla completada.
- **Riesgos:** problemas conocidos.
- **Decisiones pendientes:** identificadores relacionados.
- **Cambios:** modificaciones relevantes del alcance.

Una etapa no se considera completada solo porque todos sus componentes existan. También deben cumplir sus criterios de salida.

---

# 21. Relación con los demás documentos

| Documento | Función |
|---|---|
| `CANTASK_VISION.md` | Define el propósito, los principios y la experiencia deseada |
| `CANTASK_FUNCTIONAL_SPEC.md` | Conserva el inventario funcional y los comportamientos previstos |
| `CANTASK_CORE.md` | Define las entidades, reglas e invariantes conceptuales |
| `CANTASK_DECISIONS.md` | Registra decisiones, alternativas, contradicciones y justificaciones |
| `CANTASK_ROADMAP.md` | Organiza la evolución, las dependencias y los criterios de avance |

El roadmap no sustituye ninguno de estos documentos.

Si una función se aplaza, debe seguir presente en el inventario correspondiente. Si una decisión cambia el núcleo, deben revisarse los documentos afectados.

---

# 22. Registro de cambios

| Versión | Cambio |
|---|---|
| 0.1 | Creación de la hoja de ruta conceptual, definición de etapas, dependencias, alcance inicial provisional, riesgos y criterios de salida. |

---

# 23. Criterio general de éxito

Cantask avanzará correctamente si cada etapa aumenta la capacidad del sistema para preservar, conectar y recuperar pensamientos sin comprometer la confianza del usuario.

El éxito no se medirá por el número de funciones implementadas, la frecuencia de uso ni la cantidad de automatizaciones.

Se evaluará mediante preguntas como:

- ¿Es más fácil conservar una idea antes de olvidarla?
- ¿Es más fácil encontrarla cuando vuelve a ser relevante?
- ¿Se puede retomar un proyecto sin reconstruir todo el contexto?
- ¿Las conexiones ayudan a descubrir posibilidades sin imponer interpretaciones?
- ¿El usuario mantiene el control de su información?
- ¿Se puede ampliar el sistema sin perder coherencia?
- ¿Cantask sigue siendo útil sin IA y sin seguimiento automático?



# PARTE II — EVOLUCIÓN DE CANTIME

## 24. Propósito del anexo

Este anexo incorpora al roadmap la evolución prevista de CanTime, el módulo de tiempo y gastos de Cantask.

Su incorporación no reemplaza, modifica ni invalida ninguna etapa, función, prioridad, dependencia o criterio de salida definido anteriormente en este documento.

CanTime se planifica como un módulo interno de Cantask, con necesidades propias de persistencia, registro temporal, consulta histórica, interacción e integración externa.

La planificación deberá permitir desarrollar sus capacidades gradualmente sin exigir que todas estén disponibles desde la primera versión.

### 24.1. Principios de planificación

- Conservar el inventario funcional de CanTime, aunque algunas funciones se aplacen.
- Separar las funciones confirmadas de las propuestas y las decisiones pendientes.
- Evitar que la interfaz de CanTime se convierta en la fuente única de sus datos.
- Garantizar que el registro temporal no dependa de que la ventana permanezca abierta.
- Distinguir el tiempo registrado de manera manual del tiempo inferido mediante seguimiento automático.
- Evitar inventar intervalos temporales cuando los registros disponibles no permitan reconstruirlos.
- Mantener separados el historial de actividades y el historial de gastos, aunque puedan consultarse desde una misma interfaz.
- Incorporar Telegram sin convertirlo en un requisito para utilizar CanTime localmente.
- Mantener las funciones avanzadas independientes cuando no sean necesarias para el funcionamiento básico.
- No descartar funciones históricas únicamente porque no formen parte de la primera versión utilizable.

---

## 25. Integración de CanTime con las etapas existentes

La siguiente correspondencia es una propuesta de planificación. No modifica la numeración ni el contenido de las etapas 0–9 del roadmap original.

| Etapa existente | Relación con CanTime |
|---|---|
| 0. Consolidación documental | Consolidar los requisitos temporales, de gastos y de Telegram; identificar contradicciones y decisiones pendientes. |
| 1. Diseño lógico | Definir el modelo de actividades, intervalos, registros, gastos, correcciones y recuperación de datos. |
| 2. Núcleo persistente | Incorporar una base fiable para guardar y recuperar los registros de CanTime. |
| 3. Organización y navegación | Permitir consultar, localizar y filtrar registros temporales y gastos. |
| 4. Experiencia Cantask | Incorporar los modos compacto y ampliado de CanTime y su integración visual. |
| 5. Memoria y exploración | Aprovechar los registros temporales como historial consultable y, cuando se apruebe, como contexto de proyectos. |
| 6. Herramientas avanzadas | Incorporar estadísticas, consultas especializadas e integraciones adicionales cuando sus dependencias estén resueltas. |
| 7. Contexto y personalización | Evaluar la relación entre actividad registrada y contexto de trabajo, sin confundirla con seguimiento automático. |
| 8. Inteligencia asistida | Evaluar análisis asistido de patrones temporales, siempre como capacidad opcional y posterior. |
| 9. Expansión y madurez | Considerar sincronización, automatizaciones e integraciones ampliadas si resultan necesarias. |

La correspondencia no significa que todas las funciones de CanTime deban esperar a que la etapa relacionada de Cantask esté completamente terminada. Pueden desarrollarse en paralelo cuando las reglas de datos y las dependencias estén suficientemente definidas.

---

## 26. Etapa CT-0: consolidación documental de CanTime

**Estado:** En preparación  
**Prioridad:** Crítica  
**Dependencias:** Consolidación documental general de Cantask.

### Objetivo

Reunir y contrastar los requisitos originales de CanTime con la especificación funcional y el registro de decisiones de Cantask.

### Trabajo previsto

1. Revisar el anexo funcional de CanTime incorporado a `CANTASK_FUNCTIONAL_SPEC.md`.
2. Contrastar cada función con las conversaciones, documentos y materiales originales disponibles.
3. Identificar requisitos que todavía no estén documentados.
4. Detectar duplicidades y posibles contradicciones con las reglas generales de Cantask.
5. Separar requisitos conocidos, propuestas y decisiones pendientes.
6. Identificar las funciones necesarias para una primera versión utilizable.
7. Registrar las dependencias entre el subsistema temporal y el resto de Cantask.
8. Añadir al registro de decisiones las cuestiones que deban resolverse explícitamente.

### Entregables

- Inventario contrastado de funciones de CanTime.
- Relación de requisitos pendientes de verificar.
- Lista de decisiones pendientes.
- Dependencias funcionales identificadas.
- Propuesta de alcance inicial, sin convertirla todavía en una decisión definitiva.

### Criterios de salida

- Los requisitos originales disponibles han sido contrastados.
- Las funciones conocidas cuentan con una ubicación documental.
- Las dudas y contradicciones están identificadas.
- El alcance inicial puede discutirse sin confundirlo con la visión completa.

**Restricción:** no considerar este anexo un inventario exhaustivo hasta haberlo contrastado con los materiales originales de CanTime.

---

## 27. Etapa CT-1: diseño lógico temporal

**Estado:** Pendiente  
**Prioridad:** Crítica  
**Dependencia:** CT-0 y las decisiones generales de diseño lógico que afecten a la persistencia.

### Objetivo

Definir las reglas del subsistema temporal antes de comprometer una arquitectura técnica.

### Trabajo previsto

Precisar conceptualmente:

- Qué representa una actividad.
- Qué representa un intervalo de tiempo.
- Cómo se inicia, pausa, reanuda y finaliza un registro.
- Cómo se representan los intervalos incompletos.
- Cómo se gestionan los cambios de actividad.
- Cómo se almacenan las fechas y horas originales.
- Cómo se registran correcciones posteriores.
- Cómo se distinguen los registros manuales de los registros inferidos.
- Cómo se detectan duplicados.
- Cómo se manejan registros superpuestos.
- Cómo se representa la información incompleta o incierta.
- Cómo se vinculan opcionalmente actividades con proyectos y pensamientos.
- Cómo se representan los gastos y sus modificaciones.
- Cómo se relacionan los mensajes de Telegram con los registros generados a partir de ellos.

### Decisiones que deben aclararse

1. Si las actividades son categorías fijas, personalizables o una combinación de ambas.
2. Si se permite registrar varias actividades simultáneas.
3. Qué significa exactamente pausar un registro.
4. Cómo se gestionan cambios retroactivos.
5. Cómo se resuelven los registros temporales superpuestos.
6. Qué reglas se utilizan para recuperar información después de una interrupción.
7. Cómo se calculan los totales cuando existen intervalos incompletos.
8. Qué precisión y qué formato temporal se utilizarán.
9. Cómo se identifican y corrigen gastos duplicados.
10. Qué datos se conservan cuando una integración externa no puede reconstruir un acontecimiento por completo.

### Entregables

- Modelo lógico temporal.
- Reglas de integridad.
- Catálogo de operaciones.
- Reglas de cálculo de duraciones.
- Modelo conceptual de gastos.
- Casos de prueba derivados de las reglas aprobadas.

### Criterios de salida

Las operaciones fundamentales pueden describirse con sus resultados esperados, errores posibles, reglas de conservación y tratamiento de los datos incompletos.

---

## 28. Etapa CT-2: núcleo temporal persistente

**Estado:** Pendiente  
**Prioridad:** Crítica  
**Dependencia:** CT-1.

### Objetivo

Conseguir que CanTime registre y recupere información temporal de manera fiable, sin depender de que la interfaz esté abierta permanentemente.

### Alcance previsto

- Guardar registros temporales.
- Recuperar registros después de cerrar y abrir la aplicación.
- Conservar la identidad de cada registro.
- Mantener fechas, horas y duraciones de acuerdo con las reglas aprobadas.
- Iniciar y finalizar registros de actividades.
- Gestionar las operaciones de pausa y reanudación, según el modelo definitivo.
- Evitar duplicados en operaciones repetidas.
- Detectar estados incompletos.
- Conservar la integridad ante cierres inesperados.
- Permitir corregir registros según las reglas definidas.
- Registrar gastos y conservar su información.
- Proporcionar los datos necesarios para las consultas posteriores.

### Pruebas fundamentales

1. Iniciar una actividad y reiniciar la aplicación.
2. Comprobar que el registro pueda recuperarse.
3. Finalizar un intervalo y verificar su duración.
4. Comprobar las operaciones de pausa y reanudación.
5. Intentar registrar dos veces una misma operación.
6. Simular un cierre inesperado.
7. Corregir un registro y verificar que los datos queden consistentes.
8. Registrar un gasto con una fecha anterior.
9. Comprobar que los registros anteriores no desaparezcan al añadir otros nuevos.
10. Verificar que un error de almacenamiento no produzca pérdidas silenciosas.

### Criterios de salida

- Los registros sobreviven a reinicios normales.
- Las duraciones se calculan de acuerdo con las reglas aprobadas.
- Las operaciones repetidas no producen duplicados indebidos.
- Los datos incompletos se detectan y se tratan explícitamente.
- La recuperación no inventa información que no pueda justificarse.

---

## 29. Etapa CT-3: interfaz y modos de CanTime

**Estado:** Pendiente  
**Prioridad:** Alta  
**Dependencia:** Reglas lógicas suficientes y acceso fiable a los datos del núcleo temporal.

### Objetivo

Proporcionar una interfaz compacta para las operaciones habituales y una interfaz ampliada para consultar y administrar la información.

### 29.1. Modo compacto

Incorporar progresivamente:

- Visualización de la actividad actual.
- Indicador del tiempo transcurrido.
- Controles temporales definidos por las reglas aprobadas.
- Acceso a las funciones principales.
- Acceso al modo ampliado.
- Presentación clara de los estados del registro.

### 29.2. Modo ampliado

Incorporar apartados para:

- Actividad.
- Historial.
- Gastos.
- Estadísticas.

La organización visual definitiva podrá cambiar durante las pruebas de usabilidad, sin que eso implique alterar el modelo de datos.

### Criterios de salida

- Los dos modos muestran información coherente.
- Las acciones visuales actualizan el mismo núcleo persistente.
- Cerrar o minimizar la interfaz no destruye registros.
- Los estados temporales resultan comprensibles.
- El acceso a las funciones esenciales no depende exclusivamente de una vista ampliada.

---

## 30. Etapa CT-4: actividades e historial temporal

**Estado:** Pendiente  
**Prioridad:** Alta  
**Dependencia:** CT-2.

### Objetivo

Permitir registrar actividades y revisar cómo se distribuye el tiempo a lo largo de diferentes periodos.

### Actividades históricas que deben conservarse en el inventario

- Trabajando.
- Transporte.
- Comiendo.
- Durmiendo.
- Descansando.
- Ocio.

La presencia de estas categorías en el inventario no determina por sí sola si serán obligatorias, editables o ampliables. Esa cuestión deberá resolverse en el diseño lógico.

### Alcance previsto

- Consultar la actividad registrada.
- Revisar el historial temporal.
- Consultar periodos como hoy, ayer, semana y mes.
- Consultar registros individuales.
- Revisar las duraciones calculadas.
- Identificar intervalos incompletos.
- Corregir registros cuando esté permitido.
- Diferenciar los datos originales de los resultados calculados.
- Conservar el historial de acuerdo con las reglas de integridad aprobadas.

### Criterios de salida

- Los registros pueden consultarse por periodo.
- Las duraciones presentadas corresponden a los datos almacenados.
- Los intervalos incompletos no se presentan como datos exactos.
- Las correcciones no destruyen silenciosamente información necesaria para comprender el historial.

---

## 31. Etapa CT-5: gestión de gastos

**Estado:** Pendiente  
**Prioridad:** Alta  
**Dependencia:** CT-2.

### Objetivo

Incorporar el registro y la consulta de gastos sin confundirlos con el registro temporal.

### Alcance previsto

- Registrar un gasto.
- Almacenar el importe.
- Almacenar una descripción.
- Conservar la fecha correspondiente.
- Permitir registrar gastos de fechas anteriores.
- Consultar los registros guardados.
- Corregir datos cuando las reglas lo permitan.
- Evitar duplicados involuntarios.
- Preparar los datos para consultas y estadísticas posteriores.

### Decisiones pendientes

- Moneda predeterminada y posible soporte para varias monedas.
- Categorías de gastos.
- Tratamiento de reembolsos y gastos anulados.
- Reglas de corrección y eliminación.
- Filtros y agrupaciones.
- Cálculos agregados que estarán disponibles.
- Posible relación de gastos con actividades o proyectos.

Estas cuestiones deben resolverse antes de considerar definitivo el alcance de esta etapa.

### Criterios de salida

- Los gastos persisten y pueden recuperarse.
- Las fechas anteriores se conservan correctamente.
- Los importes no se modifican por errores de presentación.
- Los cálculos posteriores pueden verificarse a partir de los registros almacenados.

---

## 32. Etapa CT-6: integración con Telegram

**Estado:** Pendiente  
**Prioridad:** Baja (posterior a la v1)  
**Dependencias:** CT-2 y definición de las reglas de comunicación e integración.

### Objetivo

Permitir consultar y registrar información de CanTime mediante Telegram, sin convertir esta integración en un requisito del núcleo local.

### Comandos históricos que deben conservarse en el inventario

- `/estado`
- `/historial hoy`
- `/estadisticas hoy`
- `/actividad`
- `/gasto`
- `/ayuda`

También deben contemplarse botones y menús de interacción.

La sintaxis definitiva, las respuestas, los permisos y el comportamiento de cada comando deben verificarse antes de su implementación.

### Alcance previsto

- Consultar el estado de la actividad actual.
- Consultar el historial disponible.
- Consultar estadísticas admitidas.
- Registrar o cambiar actividades según las reglas aprobadas.
- Registrar gastos.
- Mostrar ayuda.
- Evitar que una misma acción produzca múltiples registros por reintentos.
- Mantener consistencia entre Telegram y CanTime.

### Recuperación de mensajes enviados durante interrupciones

Se conservará como requisito por verificar la capacidad de recuperar mensajes enviados mientras el bot o el proceso correspondiente estaba apagado.

La recuperación deberá:

- Utilizar las marcas de tiempo originales cuando estén disponibles.
- Evitar procesar varias veces un mismo mensaje.
- Distinguir la hora del acontecimiento de la hora en que se procesa.
- Reconstruir únicamente la información respaldada por los datos disponibles.
- Marcar o tratar explícitamente los periodos que no puedan reconstruirse con fiabilidad.
- Evitar inventar actividades, duraciones o gastos.
- Aplicar las reglas de integridad y corrección definidas para CanTime.

La viabilidad y el alcance real de esta recuperación dependen de las capacidades de la integración y de la información que Telegram permita recuperar. No se considerará garantizada hasta haberla validado técnicamente.

### Criterios de salida

- Los comandos implementados producen resultados verificables.
- Los datos de Telegram y los de CanTime son consistentes.
- Los mensajes repetidos no crean duplicados indebidos.
- Los fallos de conexión no corrompen el historial.
- La aplicación sigue siendo utilizable sin Telegram.

---

## 33. Etapa CT-7: estadísticas temporales y de gastos

**Estado:** Pendiente  
**Prioridad:** Media  
**Dependencias:** Núcleo persistente, historial consultable y reglas de cálculo definidas.

### Objetivo

Transformar los registros almacenados en consultas comprensibles, sin perder la distinción entre los datos originales y sus interpretaciones.

### Alcance previsto

- Consultar estadísticas temporales por periodo.
- Calcular duraciones a partir de los intervalos registrados.
- Agrupar resultados por actividad cuando corresponda.
- Consultar estadísticas de gastos a partir de los registros disponibles.
- Permitir comparar periodos cuando las reglas de comparación estén definidas.
- Mostrar la información incompleta o incierta de forma comprensible.
- Mantener consistencia entre las estadísticas locales y las consultas equivalentes mediante Telegram, si ambas existen.

### Consideraciones

Las estadísticas no deben presentar inferencias como registros confirmados.

Un periodo con datos incompletos no debe tratarse automáticamente como si estuviera completamente registrado. Las decisiones sobre intervalos ausentes, superpuestos o corregidos deberán resolverse en CT-1.

### Criterios de salida

- Los resultados pueden reproducirse a partir de los datos de origen.
- Los filtros y periodos se aplican consistentemente.
- Los registros incompletos se tratan conforme a las reglas aprobadas.
- Las estadísticas no alteran los registros originales.

---

## 34. Etapa CT-8: relación entre tiempo, actividades, proyectos y pensamientos

**Estado:** Pendiente de evaluación  
**Prioridad:** Media  
**Dependencias:** Modelo temporal estable y reglas de pertenencia de Cantask suficientemente definidas.

### Objetivo

Evaluar cómo conectar los registros de CanTime con el contexto de Cantask sin obligar a que cada actividad pertenezca a un proyecto o pensamiento.

### Alcance candidato

- Asociar opcionalmente una actividad con un proyecto.
- Consultar registros temporales relacionados con un proyecto.
- Evaluar relaciones entre periodos de actividad y pensamientos.
- Facilitar la recuperación de contexto.
- Preparar información para estadísticas contextuales.
- Mantener separados los registros temporales originales y las asociaciones añadidas posteriormente.

### Restricciones

- No asumir que toda actividad corresponde a un proyecto.
- No convertir el tiempo registrado en una medida automática del valor de un pensamiento.
- No confundir actividad con importancia, prioridad o progreso.
- No crear asociaciones automáticas como hechos confirmados.
- No modificar los datos temporales originales al cambiar una asociación.
- No hacer que la ausencia de asociaciones impida utilizar CanTime.

### Criterios de salida

- Las asociaciones son comprensibles y controlables.
- La información puede consultarse sin duplicar los registros originales.
- Las asociaciones no alteran el historial temporal.
- El funcionamiento básico permanece independiente de esta integración.

---

## 35. Etapa CT-9: expansión y automatización opcional

**Estado:** Aplazado  
**Prioridad:** Por determinar  
**Dependencias:** Validación de las etapas esenciales y decisiones pendientes correspondientes.

### Objetivo

Investigar ampliaciones que aumenten la utilidad de CanTime sin comprometer la fiabilidad de los registros.

### Funciones candidatas

- Seguimiento automático de aplicaciones.
- Contexto de trabajo asociado al tiempo.
- Integraciones adicionales.
- Automatizaciones de registro.
- Sincronización, si se aprueba.
- Análisis de patrones.
- Funciones asistidas por IA.
- Consultas avanzadas.
- Ampliaciones del sistema de estadísticas.

### Separación entre registro manual y seguimiento automático

El registro manual y el seguimiento automático deben conservar identidades y procedencias distinguibles.

El tiempo que el usuario registra explícitamente no debe confundirse con el tiempo inferido a partir de la aplicación enfocada u otras señales.

Antes de implementar seguimiento automático, deberán definirse:

- Qué información se captura.
- En qué condiciones se captura.
- Cómo se activa y desactiva.
- Qué aplicaciones pueden excluirse.
- Cómo se consultan y corrigen los registros.
- Cómo se tratan las inferencias inciertas.
- Qué información se conserva y durante cuánto tiempo.
- Qué controles de privacidad se ofrecen.

### Criterios de salida

Cada ampliación debe tener un propósito verificable, respetar los controles del usuario y funcionar sin introducir dependencias innecesarias en el núcleo temporal.

---

## 36. Dependencias principales de CanTime

La siguiente secuencia representa las dependencias conceptuales propuestas, no un calendario rígido de desarrollo.

```text
CT-0. CONSOLIDACIÓN DOCUMENTAL
             |
             v
CT-1. DISEÑO LÓGICO TEMPORAL
             |
             v
CT-2. NÚCLEO TEMPORAL PERSISTENTE
             |
       +-----+------------------+
       |                        |
       v                        v
CT-3. INTERFAZ             CT-4. ACTIVIDADES
Y MODOS                   E HISTORIAL
       |                        |
       +------------+-----------+
                    |
        +-----------+------------+
        |                        |
        v                        v
CT-5. GASTOS              CT-6. TELEGRAM
        |                        |
        +------------+-----------+
                     |
                     v
           CT-7. ESTADÍSTICAS
                     |
                     v
       CT-8. RELACIÓN CON CANTASK
                     |
                     v
       CT-9. EXPANSIÓN OPCIONAL
```

Este esquema es orientativo. Algunas partes pueden desarrollarse en paralelo cuando sus dependencias estén resueltas. Por ejemplo, el diseño de la interfaz puede comenzar antes de que toda la persistencia esté implementada, pero no deberá convertirse en una fuente de datos paralela.

Telegram tampoco tiene que esperar a que estén terminadas todas las estadísticas: puede incorporar comandos básicos en cuanto existan las operaciones persistentes que necesita.

---

## 37. Alcance de CanTime en la v1

**Confirmado:** forma parte de la v1 única (sección 16). No tiene un MVP separado.

**Estado:** Propuesta pendiente de decisión.

La primera versión utilizable deberá determinarse formalmente en `CANTASK_DECISIONS.md`. La siguiente lista sirve como base para discutir el alcance; no constituye una decisión aprobada.

### Capacidades candidatas esenciales

- Iniciar y finalizar registros temporales.
- Conservar los registros de forma persistente.
- Recuperar los datos tras cerrar y volver a abrir la aplicación.
- Consultar la actividad actual.
- Consultar un historial básico.
- Gestionar las actividades definidas para la versión inicial.
- Registrar gastos con importe, descripción y fecha.
- Registrar gastos correspondientes a fechas anteriores.
- Corregir errores de registro mediante operaciones definidas.
- Mantener la integridad y evitar duplicados indebidos.
- Distinguir los datos conocidos de los incompletos.
- Disponer de una interfaz suficiente para las operaciones esenciales.

### Capacidades que podrían incorporarse posteriormente

- Estadísticas avanzadas.
- Telegram completo.
- Recuperación avanzada de mensajes después de interrupciones.
- Asociaciones con proyectos y pensamientos.
- Seguimiento automático de aplicaciones.
- Automatizaciones.
- Análisis asistido por IA.
- Sincronización y otras integraciones.

Que una función aparezca en esta segunda lista no significa que se descarte. Su ubicación definitiva dependerá de las necesidades, las dependencias y las decisiones aprobadas.

### Criterio para cerrar el alcance inicial

La versión inicial debe ser capaz de registrar, conservar y consultar información de forma fiable. No deberá considerarse utilizable únicamente porque tenga una interfaz funcional si los datos pueden perderse, duplicarse o interpretarse incorrectamente.

---

## 38. Pruebas específicas de CanTime

Las pruebas de CanTime complementan las pruebas generales definidas en la sección 17 del roadmap original.

### 38.1. Persistencia temporal

- Iniciar un registro y reiniciar la aplicación.
- Recuperar un registro después de una interrupción.
- Verificar las operaciones de pausa y reanudación.
- Comprobar los resultados de las correcciones.
- Verificar el tratamiento de intervalos incompletos.

### 38.2. Integridad del historial

- Consultar días anteriores.
- Comprobar que los registros históricos permanecen disponibles.
- Detectar registros duplicados.
- Comprobar el tratamiento de intervalos superpuestos.
- Verificar que los totales coincidan con las reglas aprobadas.

### 38.3. Integridad de gastos

- Registrar gastos con fechas diferentes.
- Corregir un importe o una descripción.
- Comprobar que los totales se actualicen de acuerdo con las reglas.
- Verificar que los gastos anteriores no desaparezcan por operaciones posteriores.

### 38.4. Integración con Telegram

- Enviar cada comando implementado.
- Comprobar que los mensajes repetidos no generen duplicados.
- Simular interrupciones y fallos de conexión.
- Verificar las marcas de tiempo originales disponibles.
- Comprobar que los datos recuperados no incluyan información inventada.

### 38.5. Coherencia con Cantask

- Verificar que CanTime funcione sin proyectos asociados.
- Comprobar que las asociaciones opcionales no alteren los registros originales.
- Verificar que las funciones temporales no modifiquen automáticamente la relevancia de los pensamientos.
- Comprobar que desactivar una integración no impida consultar los datos existentes.

---

## 39. Riesgos específicos de CanTime

| Riesgo | Consecuencia | Estrategia preventiva |
|---|---|---|
| Pérdida de registros temporales | Historial poco fiable | Persistencia y pruebas de recuperación |
| Intervalos duplicados | Totales incorrectos | Identidad de registros y control de idempotencia |
| Intervalos incompletos | Duraciones engañosas | Reglas explícitas para datos incompletos |
| Reconstrucción temporal incorrecta | Historial inventado o impreciso | Usar únicamente evidencia disponible y conservar la incertidumbre |
| Diferencias entre Telegram y la aplicación | Registros inconsistentes | Operaciones compartidas y validación |
| Mezclar tiempo manual y automático | Interpretaciones incorrectas | Distinguir procedencia y método de registro |
| Mezclar gastos con actividades | Modelo confuso | Mantener responsabilidades diferenciadas |
| Estadísticas prematuras | Resultados difíciles de verificar | Definir primero las reglas de cálculo |
| Vinculación forzada con proyectos | Trabajo innecesario para el usuario | Asociaciones opcionales |
| Añadir todas las funciones de inmediato | Complejidad difícil de validar | Desarrollo incremental por capacidades verificables |

---

## 40. Decisiones pendientes para el seguimiento del roadmap

**Revisión 2026-12-16:** varias ya tienen resolución para la v1; consulta `CANTASK_DECISIONS.md`.

Las siguientes cuestiones deben mantenerse abiertas hasta que se resuelvan explícitamente:

1. Alcance exacto de la primera versión de CanTime.
2. Modelo definitivo de actividades.
3. Reglas de inicio, pausa, reanudación y finalización.
4. Tratamiento de actividades simultáneas y registros superpuestos.
5. Reglas de corrección retroactiva.
6. Manejo de intervalos incompletos.
7. Reglas de recuperación tras interrupciones.
8. Alcance y viabilidad de la recuperación de mensajes de Telegram.
9. Comportamiento definitivo de los comandos y menús.
10. Categorías y moneda de los gastos.
11. Reglas de corrección, anulación y posible eliminación de gastos.
12. Estadísticas que estarán disponibles inicialmente.
13. Relación opcional entre actividades, proyectos y pensamientos.
14. Alcance del seguimiento automático de aplicaciones.
15. Controles de privacidad aplicables a los registros.
16. Sincronización y demás ampliaciones futuras.

Estas decisiones deberán registrarse en `CANTASK_DECISIONS.md` y revisarse junto con los documentos afectados cuando se resuelvan.

---

## 41. Gestión de cambios y trazabilidad de CanTime

Cuando se añada, modifique o aplace una función de CanTime:

1. Identificar el requisito funcional afectado.
2. Registrar el cambio o la decisión pendiente en el documento correspondiente.
3. Identificar las etapas del roadmap afectadas.
4. Evaluar las dependencias y los criterios de salida.
5. Determinar si cambian las pruebas necesarias.
6. Registrar el motivo de la modificación.
7. Mantener el requisito en el inventario aunque se aplace.
8. Revisar los documentos relacionados cuando una decisión altere su contenido.

Los cambios que corrijan contradicciones se anotan con fecha en la sección afectada.

---

## 42. Criterio general de éxito de CanTime

CanTime avanzará correctamente si permite registrar y recuperar información temporal y económica de forma fiable, consultar los datos con claridad y ampliar sus capacidades sin comprometer su integridad.

Su éxito no se medirá por la cantidad de estadísticas, automatizaciones o integraciones disponibles, sino por la confianza que ofrezca en sus registros y por la utilidad que proporcione al usuario.

La integración con Cantask deberá ampliar la continuidad contextual sin convertir el tiempo registrado en una medida automática del valor de las ideas, de la importancia de los proyectos ni de la productividad del usuario.

**Estado final del anexo:** propuesta de planificación. Las etapas, prioridades y el alcance de la primera versión de CanTime requieren validación antes de convertirse en un plan de implementación definitivo.

---

**Estado final:** borrador de trabajo. Las etapas, prioridades y el alcance del MVP requieren validación antes de convertirse en un plan de implementación definitivo.
