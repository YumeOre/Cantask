# Reglas para agentes en este repositorio

1. Antes de cualquier cambio, lee `cantask_documentos/CANTASK_SPEC_V1.md` completo. Si existe `cantask_documentos/docs/INVENTARIO.md`, léelo también.
2. Ejecuta solo la tarea T-XX que se te pida y detente al terminar. Si no se indica, pregunta cuál. T00, T01, T02, T03, T03B, T04, T06, T07, T09 y T10 ya están completadas: no las repitas.
3. El proyecto Godot está en `cantask/`. Es Godot + C# en Windows.
4. No añadas dependencias, funciones ni archivos fuera de la especificación.
5. Conserva el código existente; cambia lo mínimo necesario.
6. `cantask_documentos/docs/CANTASK_*.md` son contexto. Consulta solo la sección que necesites (`CANTASK_GLOSSARY.md` para términos, `CANTASK_DECISIONS.md` para el porqué). Manda `cantask_documentos/CANTASK_SPEC_V1.md`; lo que no esté allí no se implementa.
7. Ante una contradicción entre el código y la especificación que afecte datos o reglas, detente y pregunta.
8. Verifica con `dotnet build cantask/Cantask.csproj` y, desde T02, `dotnet test tests/Cantask.Tests`.
9. No afirmes que algo funciona si no lo ejecutaste. Lista las pruebas manuales pendientes.
10. Si necesitas tocar un archivo que la tarea no menciona (solo para compilar), justifícalo en el informe.
11. No edites `.godot/`, `.uid`, `.import` ni `Cantask.csproj.old`.
12. Cada tarea lleva `[LOGICA]` o `[UI]`. En `[LOGICA]` no modifiques `.tscn` ni rutas de UI; en `[UI]` no modifiques `modelos/`, `dominio/`, `servicios/`, `tests/` ni `cantask_documentos/docs/`. Las rutas de cada propietario están en la sección 3.1 de la especificación. Si necesitas un cambio en la otra parte, detente y pídelo.
13. Las interfaces de la sección 4.8 son un contrato: no cambies una firma sin aprobación.
14. Trabaja en la rama que se te indique y no fusiones ni cambies de rama por tu cuenta.
