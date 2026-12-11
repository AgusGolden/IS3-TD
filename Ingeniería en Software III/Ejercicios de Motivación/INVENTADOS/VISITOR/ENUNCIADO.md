# Ejercicio de motivación (inventado): patrimonio e impuestos

Un estudio contable carga el patrimonio de sus clientes al cierre de cada año. El patrimonio tiene **cinco tipos de bienes**, cada uno con datos distintos:

| Bien | Datos |
|---|---|
| Inmueble | partida, valuación fiscal, si es casa-habitación |
| Automotor | dominio, modelo, valuación fiscal |
| Cuenta bancaria | banco, moneda (ARS o USD), saldo, si está en el país |
| Plazo fijo | capital, tasa nominal anual, fecha de constitución y de vencimiento |
| Acciones | especie, cantidad, cotización, moneda, si el emisor es argentino |

**Sobre el mismo patrimonio, el estudio hace varias operaciones:**

1. **Declaración jurada:** un renglón por bien, con los datos propios de su tipo y su valor.
2. **Valuación** en pesos al 31/12:
   - los bienes en dólares se convierten a la cotización del cierre;
   - el plazo fijo suma el interés devengado hasta el cierre (interés simple, año de 365 días);
   - las acciones valen cantidad × cotización.
3. **Impuesto sobre el patrimonio** (simplificado y con **valores ficticios**):
   - **Exenciones:**
     - la casa-habitación, hasta $ 350.000.000;
     - los depósitos y plazos fijos en pesos en el país;
     - las acciones de emisor argentino, por las que paga la sociedad.
   - **Mínimo no imponible:** $ 290.000.000.
   - **Escala sobre el excedente:**

     | Tramo del excedente | Alícuota |
     |---|---|
     | Primeros $ 200.000.000 | 0,5 % |
     | Hasta $ 600.000.000 | 0,75 % |
     | El resto | 1 % |
4. **Validación** antes de presentar:
   - inmueble sin partida;
   - dominio que no respeta el formato `AAA999` ni `AA999AA`;
   - automotor de un modelo posterior al período;
   - plazo fijo constituido después del cierre;
   - acciones sin cotización.

Requerimientos:

- El estudio **sabe que va a sumar operaciones**: un informe para el banco, el impuesto de otra jurisdicción, una exportación a planilla.
- Agregar una operación **no** debe obligar a modificar las clases de los bienes, ni a llenar el código de `if (bien is Inmueble) ... else if (bien is Automotor) ...`.
- Cada operación tiene que **acumular** su resultado mientras recorre (totales, exenciones, observaciones).

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Qué es el *doble despacho*? ¿Qué pasaría si mañana apareciera un **sexto tipo de bien** (por ejemplo, criptomonedas)?
3. Diagrama de clases.
4. Implementación en capas, con un contribuyente que alcance cada tramo de la escala y otro con datos inconsistentes.
