# 01 · Singleton (Creacional)

> **En una frase:** una clase que **solo puede tener un objeto** en todo el programa, y todos acceden a ese mismo objeto.

> Los nombres reales de las clases llevan el prefijo `P01_Singleton_` (ej. `P01_Singleton_ConfiguracionSistema`). Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Hay datos o recursos que **tienen que ser únicos**: la configuración del sistema, la sesión del usuario logueado, un logger, la conexión a la base.

- **Sin el patrón:** cada parte del programa hace `new Configuracion()`. Si uno cambia el IVA en su copia, el resto sigue con el valor viejo → datos inconsistentes.
- **Con el patrón:** nadie puede hacer `new`. Todos piden `Configuracion.Instancia` y reciben **el mismo objeto**.

## 2. El ejemplo de este proyecto

Una empresa de reparaciones tiene una configuración global (nombre de la empresa e IVA). El módulo de facturación (BLL) necesita leer el IVA para calcular totales.

La demo pide la configuración **dos veces** y comprueba que es el mismo objeto. Después cambia el IVA desde una variable y muestra que la otra variable, y también la BLL, ven el cambio.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa | Qué hace |
|---|---|---|---|
| **Singleton** | `ConfiguracionSistema` | Services | Constructor `private` + propiedad estática `Instancia` |
| Cliente | `FacturacionBLL` | BLL | Lee el IVA desde `ConfiguracionSistema.Instancia` |
| Cliente | `DemoSingleton` | UI | Pide la instancia dos veces y compara referencias |

¿Por qué en **Services**? Porque la configuración es un servicio *transversal*: no es una regla de negocio ni acceso a datos, y la puede usar cualquier capa.

## 4. Cómo funciona paso a paso

```csharp
public sealed class ConfiguracionSistema            // sealed: nadie puede heredar y saltear la regla
{
    private static readonly Lazy<ConfiguracionSistema> _instancia =
        new Lazy<ConfiguracionSistema>(() => new ConfiguracionSistema());   // se crea la 1ª vez que se usa

    private ConfiguracionSistema() { ... }          // ① private: prohibido hacer new desde afuera

    public static ConfiguracionSistema Instancia     // ② único punto de acceso
        => _instancia.Value;                         // ③ siempre devuelve el mismo objeto
}
```

1. El constructor es `private`, así que `new ConfiguracionSistema()` **no compila** fuera de la clase.
2. `Instancia` es `static`: se usa sin tener un objeto, escribiendo `ConfiguracionSistema.Instancia`.
3. `Lazy<T>` crea el objeto la primera vez que alguien lo pide y garantiza que, aunque haya varios hilos, se cree uno solo (*thread-safe*).

## 5. Lo que vas a ver (opción 1 del menú)

```text
Empresa: SGR Reparaciones S.A.
¿config1 y config2 son la misma instancia?: True      <- ReferenceEquals: es el MISMO objeto
IVA actual leído desde config2: 10,5%                  <- se cambió desde config1 y config2 lo ve
Total sobre $1000 calculado en BLL: $1.105,00          <- la BLL también lee el valor nuevo
```

## 6. Cómo reconocerlo en un enunciado

- "debe existir **una única instancia**…", "**acceso global** a…"
- "la configuración / la sesión / el logger debe ser **compartida** por todo el sistema"
- "evitar que se creen múltiples objetos que manejen el mismo recurso"

## 7. Receta para un ejercicio nuevo

1. Elegí la clase que debe ser única (ej. `SesionUsuario`).
2. Hacé el constructor `private` y la clase `sealed`.
3. Agregá un campo `private static readonly Lazy<T>` y una propiedad `public static T Instancia`.
4. En el resto del código, usá siempre `T.Instancia`, nunca `new`.

```csharp
public sealed class SesionUsuario
{
    private static readonly Lazy<SesionUsuario> _instancia = new Lazy<SesionUsuario>(() => new SesionUsuario());
    public static SesionUsuario Instancia => _instancia.Value;
    private SesionUsuario() { }

    public string UsuarioLogueado { get; private set; }
    public void Login(string usuario) { UsuarioLogueado = usuario; }
}
```

**Versión "de pizarrón"** (la que suelen pedir en el examen si no aceptan `Lazy`):

```csharp
private static SesionUsuario _instancia;
private static readonly object _lock = new object();
public static SesionUsuario Instancia
{
    get { lock (_lock) { return _instancia ?? (_instancia = new SesionUsuario()); } }
}
```

## 8. A tener en cuenta

- **Usalo poco.** Es un "global" disfrazado: esconde dependencias y complica las pruebas, porque no se puede reemplazar por un objeto falso. Si la clase solo necesita *recibir* el objeto, preferí pasarlo por constructor.
- Si el Singleton guarda estado que se modifica (como el IVA), cualquier cambio afecta a todo el programa. Por eso la demo restaura el IVA al final.
- Sin `lock` ni `Lazy<T>`, dos hilos podrían crear dos instancias al mismo tiempo.

## 9. No confundir con

- **Clase `static`**: no tiene instancia, no puede implementar interfaces ni pasarse como parámetro. El Singleton sí es un objeto.
- **Flyweight**: también comparte objetos, pero hay **un objeto compartido por cada combinación de datos**, no uno solo en total.
