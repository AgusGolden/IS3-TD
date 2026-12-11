# 12 · Proxy (Estructural)

> **En una frase:** un **intermediario** con la **misma interfaz** que el objeto real, que se pone delante para **controlar el acceso** a él.

> Los nombres reales llevan el prefijo `P12_Proxy_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Querés controlar **quién, cuándo o cómo** se usa un objeto (permisos, caché, carga diferida, logging) **sin tocar** ese objeto ni a quienes lo usan.

- **Sin el patrón:** se agregan `if (usuario.TienePermiso(...))` dentro de `ArchivoReal`, mezclando seguridad con manejo de archivos, o se repiten esos chequeos en cada lugar donde se usa.
- **Con el patrón:** `ArchivoReal` solo maneja archivos. `ArchivoProxy` implementa la misma interfaz, verifica el permiso y recién entonces delega.

## 2. El ejemplo de este proyecto

Basado en `Patrones.pdf`, ejercicio 2: un gestor de archivos donde cada usuario tiene permisos (`LEER`, `ESCRIBIR`, `ELIMINAR`).
- **Juan (Invitado)** solo puede leer: leer funciona y eliminar se **deniega**.
- **Ana (Admin)** tiene todos los permisos: escribir y eliminar funcionan.

La UI no sabe que está hablando con un proxy: recibe un `IArchivo`.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Subject** | `IArchivo` (`Leer`, `Escribir`, `Eliminar`) | Services |
| **RealSubject** | `ArchivoReal`: hace el trabajo y no sabe nada de permisos | Services |
| **Proxy** | `ArchivoProxy`: misma interfaz, verifica permisos y delega | Services |
| Datos | `Usuario` (nombre + conjunto de permisos) | Domain |
| Client / creación | `GestorArchivosBLL.ObtenerGestorParaUsuario(usuario)` devuelve un `IArchivo` (el proxy) | BLL |

## 4. Cómo funciona paso a paso

```csharp
public class ArchivoProxy : IArchivo                   // ① misma interfaz que el real
{
    private readonly ArchivoReal _real = new ArchivoReal();   // ② conoce al real
    private readonly ICollection<string> _permisos;

    public void Eliminar(string ruta)
    {
        if (!_permisos.Contains("ELIMINAR"))           // ③ control ANTES de delegar
        {
            Console.WriteLine("ACCESO DENEGADO");
            return;
        }
        _real.Eliminar(ruta);                          // ④ si pasa el control, delega
    }
}
```

## 5. Lo que vas a ver (opción 12)

```text
[ArchivoReal] Leyendo contenido de 'contrato.pdf'.                          <- Juan puede leer
[Proxy - ACCESO DENEGADO] 'Juan (Invitado)' no tiene permiso ELIMINAR.      <- el proxy lo frena
-- Usuario Admin --
[ArchivoReal] Escribiendo 'Anexo 1' en 'contrato.pdf'.
[ArchivoReal] Eliminando 'contrato.pdf'.
```

## 6. Cómo reconocerlo en un enunciado

- "**controlar el acceso**", "verificar **permisos** antes de…"
- "cargar el objeto **solo cuando se necesite**" (*lazy loading*: imágenes pesadas, documentos grandes)
- "**cachear** resultados de un servicio lento", "registrar cada acceso (log)"
- "representar un objeto **remoto**"

**Tipos de proxy** que conviene nombrar en un examen:
- **de protección**: permisos (este ejemplo);
- **virtual**: carga diferida;
- **de caché**;
- **remoto**.

## 7. Receta para un ejercicio nuevo

1. **Interfaz** común (Subject).
2. **Objeto real**, que solo hace su trabajo.
3. **Proxy** que implementa la misma interfaz, tiene (o crea) el real y antes o después de delegar aplica el control.
4. El cliente recibe la interfaz. Quien la arma decide si le da el real o el proxy.

```csharp
// Proxy virtual + caché
public class ImagenProxy : IImagen
{
    private readonly string _ruta;
    private ImagenReal _real;                                   // todavía no se cargó
    public ImagenProxy(string ruta) { _ruta = ruta; }
    public void Mostrar()
    {
        if (_real == null) _real = new ImagenReal(_ruta);       // se carga recién la 1ª vez
        _real.Mostrar();
    }
}
```

## 8. A tener en cuenta

- El proxy **controla**, no agrega funcionalidades de negocio.
- El cliente no tiene que notar la diferencia: **misma interfaz y mismo resultado** cuando el acceso está permitido.
- Acá el proxy crea el `ArchivoReal` de entrada. En un **proxy virtual** se crea recién cuando se usa por primera vez, como en la receta.

## 9. No confundir con

- **Decorator (09):** la estructura es casi idéntica (misma interfaz + objeto envuelto). La diferencia es la **intención**: Decorator *suma comportamiento* y se apila; Proxy *controla el acceso* y suele administrar él mismo el ciclo de vida del objeto real.
- **Adapter (06):** cambia la interfaz. El proxy la mantiene igual.
