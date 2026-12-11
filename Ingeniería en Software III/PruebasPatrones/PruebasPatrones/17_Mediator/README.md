# 17 · Mediator (Comportamiento)

> **En una frase:** en vez de que muchos objetos se hablen **todos con todos**, todos hablan con **un mediador central** que reparte los mensajes.

> Los nombres reales llevan el prefijo `P17_Mediator_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Muchos objetos se comunican entre sí y las referencias cruzadas se vuelven inmanejables. Con N objetos hay hasta N×(N−1) conexiones.

- **Sin el patrón:** cada usuario del chat tiene una lista con todos los demás y les manda los mensajes uno por uno. Agregar un usuario obliga a actualizar a todos.
- **Con el patrón:** cada usuario conoce **solo a la sala** (el mediador). La sala sabe quién está y reparte los mensajes.

```text
Sin mediador:  A ⇄ B, A ⇄ C, B ⇄ C ...          Con mediador:  A → Sala → B, C
```

## 2. El ejemplo de este proyecto

Una **sala de chat** con tres usuarios (Mateo, Sofía y Lucas). Mateo envía "¡Hola equipo!" y la sala se lo entrega a los otros dos. **Ningún usuario tiene referencia a otro usuario.**

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Mediator** | `IChatMediator` (`RegistrarUsuario`, `EnviarMensaje`) | Domain |
| **ConcreteMediator** | `SalaChatMediator`: lista de usuarios + reglas de reparto | BLL |
| **Colleague** | `UsuarioChat`: conoce solo al mediador (`Enviar`, `Recibir`) | Domain |

## 4. Cómo funciona paso a paso

```csharp
// Colleague: no conoce a otros usuarios, solo al mediador
public IList<string> Enviar(string mensaje) => _mediador.EnviarMensaje(mensaje, this);

// Mediator: decide a quién le llega
public IList<string> EnviarMensaje(string mensaje, UsuarioChat emisor)
{
    foreach (var u in _usuarios)
        if (u != emisor) lineas.Add(u.Recibir(mensaje, emisor.Nombre));   // a todos menos al emisor
    ...
}
```

```text
Mateo.Enviar("¡Hola!") ──► Sala.EnviarMensaje() ──► Sofía.Recibir()
                                                  └──► Lucas.Recibir()
```

## 5. Lo que vas a ver (opción 17)

```text
[Mateo envía]: ¡Hola equipo!
  -> [Sofía recibió de Mateo]: ¡Hola equipo!
  -> [Lucas recibió de Mateo]: ¡Hola equipo!
```

## 6. Cómo reconocerlo en un enunciado

- "muchos objetos se comunican **entre sí**", "evitar **dependencias cruzadas**"
- "**centralizar** la comunicación / coordinación"
- Casos típicos: sala de chat, **torre de control** de aviones, controles de un formulario que se habilitan o deshabilitan entre sí.

## 7. Receta para un ejercicio nuevo

1. **Interfaz del mediador** con los mensajes que los participantes le pueden mandar (`Notificar(emisor, evento)`).
2. **Participantes**, que reciben el mediador por constructor y le avisan cuando les pasa algo.
3. **Mediador concreto**, que conoce a todos los participantes y tiene las reglas: "si pasa X en A, hacer Y en B".

```csharp
public class TorreControl : ITorreControl
{
    private readonly List<Avion> _aviones = new List<Avion>();
    private bool _pistaOcupada;
    public void Registrar(Avion a) => _aviones.Add(a);
    public bool SolicitarAterrizaje(Avion a)
    {
        if (_pistaOcupada) { a.Esperar(); return false; }
        _pistaOcupada = true;
        foreach (var otro in _aviones) if (otro != a) otro.AvisoPistaOcupada();
        return true;
    }
}
```

## 8. A tener en cuenta

- Las reglas de coordinación quedan **todas en el mediador**. Es una ventaja porque están en un solo lugar, pero si crece demasiado conviene dividirlo.
- Los participantes **no deben** guardar referencias entre sí. Si lo hacen, se pierde el sentido del patrón.
- En la demo, el usuario se registra en la sala después de crearse. Si envía un mensaje sin estar registrado, la sala lanza una excepción a propósito.

## 9. No confundir con

- **Observer (19):** el sujeto **avisa** a sus suscriptores, en un solo sentido y sin saber qué hacen. El Mediator **coordina** en los dos sentidos y tiene reglas propias.
- **Facade (10):** simplifica el acceso a subsistemas que **no saben** que existe la fachada. En Mediator los participantes **sí** conocen al mediador.
