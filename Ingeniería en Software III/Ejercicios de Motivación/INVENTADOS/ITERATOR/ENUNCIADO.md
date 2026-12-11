# Ejercicio de motivación (inventado): reproductor de música

Una app de música tiene dos tipos de colecciones:

- **Playlists** del usuario: decenas de canciones, en memoria.
- **El catálogo:** miles de canciones en la base de datos, que **solo se pueden leer por páginas**, como con `OFFSET/FETCH` en SQL.

El reproductor tiene que poder reproducir **desde cualquiera de las dos** y de varias formas:

1. **En orden.**
2. **Aleatorio sin repetir.** Con la misma semilla tiene que dar **el mismo orden**, para poder "volver a escuchar este shuffle".
3. **Filtrado:** solo un género, sin canciones explícitas, solo las cortas...
4. **Repetir la lista** N vueltas.
5. **Combinaciones** de lo anterior: aleatorio + solo un género; filtrado + repetir.

Requerimientos:

- El reproductor **no debe conocer** cómo está guardada cada colección: arreglo, páginas de la base, lo que sea.
- Una sesión se corta al llegar a una cantidad de temas o a un tiempo máximo.
- Recorrer el catálogo para buscar "los primeros 5 temas de jazz de más de 6 minutos" **no** debe leer las 20 páginas: solo las necesarias.
- Dos recorridos sobre la misma playlist tienen que poder avanzar **por separado** (por ejemplo, la cola de reproducción y la vista previa).
- Si la playlist se modifica **mientras se la recorre**, el recorrido tiene que fallar con un mensaje claro, en vez de saltear o repetir canciones en silencio.
- Agregar un modo nuevo no debe obligar a escribir una variante por cada combinación.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Cómo lo resuelve .NET de forma nativa?
3. Diagrama de clases.
4. Implementación en capas, con casos de prueba de cada modo, de las combinaciones, del catálogo paginado y de la modificación durante el recorrido.
