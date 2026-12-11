# 11 · Flyweight (Estructural)

> **En una frase:** cuando tenés **miles de objetos parecidos**, sacás los datos repetidos a un objeto **compartido** para ahorrar memoria.

> Los nombres reales llevan el prefijo `P11_Flyweight_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Un juego tiene un bosque con **1000 árboles**. Cada árbol tiene posición (X, Y), y además especie, color y textura, que son datos "pesados" y **los mismos** para todos los árboles de una especie.

- **Sin el patrón:** 1000 objetos, cada uno con su propia copia de la textura → 1000 texturas en RAM.
- **Con el patrón:** la parte repetida va en un objeto `TipoArbol` **compartido**. Hay 1000 árboles livianos (solo X, Y y una referencia) y **2** objetos `TipoArbol` (Pino y Roble).

## 2. Los dos tipos de estado (lo central del patrón)

| | Estado **intrínseco** | Estado **extrínseco** |
|---|---|---|
| Qué es | lo que se **repite** entre muchos objetos | lo que es **propio** de cada objeto |
| En el ejemplo | especie, color, textura | posición X, Y |
| Dónde vive | en el **Flyweight** compartido (`TipoArbol`) | en el **contexto** (`Arbol`) |
| ¿Cambia? | **no**, debe ser inmutable | sí |

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Flyweight** | `TipoArbol` (inmutable: propiedades con `private set`) | Domain |
| **Context** | `Arbol` (X, Y + referencia a un `TipoArbol`) | Domain |
| **FlyweightFactory** | `ArbolFactory.ObtenerTipoArbol(especie, color, textura)` con un `Dictionary` como caché | BLL |

## 4. Cómo funciona paso a paso

```csharp
public TipoArbol ObtenerTipoArbol(string especie, string color, string textura)
{
    var clave = Tuple.Create(especie, color, textura);
    if (!_cache.TryGetValue(clave, out TipoArbol tipo))      // ¿ya existe uno igual?
    {
        tipo = new TipoArbol(especie, color, textura);       // no → se crea UNA vez
        _cache.Add(clave, tipo);
    }
    return tipo;                                              // sí → se reutiliza
}

// En la demo, 500 veces cada uno:
bosque.Add(new Arbol(x, y, factory.ObtenerTipoArbol("Pino", "Verde Oscuro", "TexturaPino.png")));
```

## 5. Lo que vas a ver (opción 11)

```text
Total de árboles plantados en el mapa: 1000
Total de objetos TipoArbol creados en RAM: 2        <- 1000 árboles comparten solo 2 tipos
Dibujando Pino (Verde Oscuro) en (0, 0)
Dibujando Roble (Verde Claro) en (10, 0)
```

## 6. Cómo reconocerlo en un enunciado

- "**miles / millones** de objetos", "problemas de **memoria / RAM**"
- "muchos objetos **comparten** gran parte de sus datos"
- Casos típicos: caracteres en un editor de texto, partículas, árboles o balas en un juego, íconos en un mapa.

## 7. Receta para un ejercicio nuevo

1. Separá los atributos en **intrínsecos** (repetidos) y **extrínsecos** (únicos).
2. Clase **flyweight** inmutable con los intrínsecos.
3. **Fábrica** con un `Dictionary<clave, flyweight>` que devuelve el existente o crea uno nuevo.
4. Clase **contexto** con los extrínsecos y una referencia al flyweight. Si el flyweight necesita los datos extrínsecos, se los pasa el contexto como parámetro (`Dibujar(x, y)`).

```csharp
public sealed class EstiloCaracter { public string Fuente { get; } public int Tamaño { get; } ... }   // inmutable
public class Caracter { public char Letra; public int Fila, Columna; public EstiloCaracter Estilo; }
public class EstiloFactory
{
    private readonly Dictionary<string, EstiloCaracter> _cache = new Dictionary<string, EstiloCaracter>();
    public EstiloCaracter Obtener(string fuente, int tam)
    {
        string k = fuente + "|" + tam;
        if (!_cache.ContainsKey(k)) _cache[k] = new EstiloCaracter(fuente, tam);
        return _cache[k];
    }
}
```

## 8. A tener en cuenta

- **El flyweight debe ser inmutable.** Si un árbol pudiera cambiar el color de su `TipoArbol`, cambiarían **todos** los árboles de esa especie.
- Siempre se crea **a través de la fábrica**. Si alguien hace `new TipoArbol(...)` directo, se pierde el ahorro.
- Solo vale la pena con **muchos** objetos. Con 10 árboles agrega complejidad sin ningún beneficio.

## 9. No confundir con

- **Singleton (01):** un solo objeto en total. Flyweight tiene **uno por cada combinación** de estado intrínseco.
- **Prototype (05):** *copia* objetos. Flyweight *comparte* el mismo objeto sin copiarlo.
