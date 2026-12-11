# Ejercicio de motivación (inventado): pasarelas de pago

Un e-commerce cobra con tarjeta a través de **tres proveedores de pago**. Cada uno entrega su propia librería, que **no se puede modificar**:

- **PagosYa:** un SDK moderno.
  - Recibe el importe **en centavos** (`long`) y la moneda como texto.
  - Responde un `Status` (`"approved"` o `"rejected"`) y un `ReasonCode` en inglés (`"insufficient_funds"`, `"expired_card"`...).
  - Si el servicio está caído, lanza `WebException`.
  - Admite hasta **12 cuotas**.
- **CuyoPay:** una librería legacy.
  - `int Autorizar(string nroComercio, double monto, int cuotas, string tarjeta, out string autorizacion)`.
  - Devuelve **códigos numéricos**: `0` OK, `51` sin fondos, `54` vencida, `14` tarjeta inválida, `12` cuotas inválidas, `91` emisor no disponible.
  - Admite hasta **6 cuotas**.
- **BancoSur:** un gateway que recibe y devuelve **XML como texto**.
  - Responde `<estado>OK</estado><auth>...</auth>` o un `<codigo>` de rechazo (`R-FON`, `R-VEN`, `R-TAR`, `E-CUO`).
  - Si no responde, lanza `TimeoutException`.
  - Admite hasta **18 cuotas**.

Requerimientos:

1. La lógica de cobro **no debe depender de ningún proveedor**: no puede saber de centavos, de códigos numéricos ni de XML.
2. Los proveedores se prueban **en orden de prioridad** (PagosYa, CuyoPay, BancoSur). Se saltean los que no admiten la cantidad de cuotas pedida.
3. **Solo se pasa al siguiente proveedor si la falla es del servicio:** caído, sin respuesta o cuotas no admitidas. Si el **emisor rechazó la tarjeta** (sin fondos, vencida, inválida), no se reintenta con otro: sería insistir con un cobro que el banco ya negó.
4. Los motivos de rechazo se informan con un **vocabulario propio** del negocio, igual para los tres proveedores.
5. Se guarda cada cobro con **todos sus intentos**.
6. Un importe no positivo o con más de 2 decimales **no se envía** a ningún proveedor.
7. Mañana puede sumarse un cuarto proveedor.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿En qué variantes se puede implementar?
3. Diagrama de clases.
4. Implementación en capas, con casos de prueba de cada regla, incluidos los proveedores caídos.
