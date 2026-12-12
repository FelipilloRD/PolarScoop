# Documento de Requerimientos
## Sistema de Control de Ventas de Helados - PolarScoop

Versión 1.0
Autor: Luis Felipe Del Rosario Casilla
Asignatura: Programación I (2026-C-3)
Fecha: 12 de diciembre de 2026

---

## 1. Contexto y modelo de negocio real

Una heladería pequeña vende helados por bolas y bebidas en mostrador. Tiene una o dos cajas,
un inventario de sabores que se gasta por bolas y bebidas que se gasta por unidades. No maneja
meseros ni cuentas abiertas: el cliente pide, paga y se va.

El control actual es manual. Esa forma de trabajo genera los problemas que el sistema ataca:

1. Al final del día no se sabe con certeza cuánto se vendió ni cuántas bolas quedan por sabor.
2. Los precios se calculan a mano: base del helado, bolas extra y costo extra del sabor premium.
3. Los descuentos por cliente frecuente o VIP se aplican de memoria y sin registro.
4. No existe un historial que permita responder "cuánto se vendió el martes" o
   "quién pagó con tarjeta".
5. Nadie avisa cuando un sabor está por agotarse hasta que el cliente lo pide.

Referencias del modelo usadas para escribir estos requisitos:

- Operación de mostrador con caja única y turnos (mañana y tarde).
- Precio de helado compuesto: precio base + bolas adicionales + costo del sabor especial.
- Descuentos por fidelidad: regular 0%, frecuente 5%, VIP 10%.
- ITBIS 18% aplicado sobre el subtotal con descuento.
- Comisión bancaria del 2% cuando el pago es con tarjeta.

## 2. Objetivo general

Desarrollar un sistema distribuido, en capas, con base de datos relacional, que registre las
ventas de una heladería, controle el inventario de sabores y productos, y entregue reportes
diarios confiables.

## 3. Objetivos específicos

1. Registrar sabores con su existencia en bolas y su costo extra.
2. Registrar productos vendibles: helados (sabor, bolas, presentación) y bebidas.
3. Cobrar una venta con uno o varios productos, en efectivo o con tarjeta.
4. Aplicar descuento automático por nivel de cliente.
5. Calcular ITBIS, total, pago y cambio.
6. Descontar inventario al confirmar el cobro.
7. Consultar ventas por fecha y ver el tablero del día.
8. Avisar cuando un producto o sabor está por debajo del umbral.

## 4. Alcance

Incluido:

- Gestión de sabores y productos.
- Gestión de clientes y empleados.
- Caja: una venta a la vez, con múltiples líneas.
- Reportes del día y por fecha.
- Autenticación de empleados por usuario y contraseña.

Fuera de alcance (declarado, no se implementa):

- Facturación electrónica con comprobante fiscal.
- Devoluciones parciales y notas de credito.
- Compras a proveedores y cuentas por pagar.
- Aplicación móvil o web para el cliente final.
- Múltiples sucursales en la misma base.

## 5. Actores

| Actor | Descripción | Uso del sistema |
|---|---|---|
| Cajero | Empleado de mostrador | Inicia sesión, cobra ventas, consulta catálogo y stock |
| Supervisor | Empleado con más permisos | Todo lo del cajero y además crea productos, cambia precios |
| Gerente | Dueño o encargado | Todo lo anterior y además revisa el reporte del día |
| Cliente | Persona que compra | No usa el sistema; recibe el tiquete |

## 6. Requerimientos funcionales

### RF-01 Autenticación

- RF-01.1 El sistema debe pedir usuario y contraseña al iniciar.
- RF-01.2 Las contraseñas se guardan con hash PBKDF2, nunca en texto plano.
- RF-01.3 Si las credenciales son invalidas, se muestra el mismo mensaje sin revelar cual fallo.
- RF-01.4 La sesión debe expirar a las 4 horas.

### RF-02 Sabores

- RF-02.1 Registrar sabor con nombre, categoría (Crema, Fruta, Especial), existencia en bolas y costo extra.
- RF-02.2 Reponer bolas de un sabor existente.
- RF-02.3 Activar o desactivar un sabor para la venta.
- RF-02.4 Un sabor sin existencia no puede venderse.

### RF-03 Productos

- RF-03.1 Registrar helado con código, nombre, precio base, existencia, sabor, cantidad de bolas y presentación.
- RF-03.2 Registrar bebida con código, nombre, precio, existencia, marca y volumen.
- RF-03.3 El sistema calcula el precio final: precio base + bolas extra + costo del sabor.
- RF-03.4 Reponer existencia, cambiar precio y activar o desactivar un producto.
- RF-03.5 Un producto inactivo no puede venderse.
- RF-03.6 Eliminar un producto del catalogo solo si nunca se ha vendido; si tiene ventas, el sistema pide desactivarlo.

### RF-04 Clientes

- RF-04.1 Registrar cliente con nombre, apellido, teléfono y correo. El código del cliente
  lo asigna el sistema: no se piden cédulas ni documentos, porque el negocio no los necesita.
- RF-04.2 Editar datos de contacto.
- RF-04.3 Cambiar nivel de fidelidad a Frecuente (5%) o VIP (10%). No se permite bajar de nivel.
- RF-04.4 Acumular puntos de fidelidad: un punto por cada RD$ 100 consumidos.

### RF-05 Ventas

- RF-05.1 Iniciar una venta con o sin cliente identificado.
- RF-05.2 Agregar productos indicando código y cantidad.
- RF-05.3 Validar existencia antes de agregar el producto.
- RF-05.4 Aplicar descuento automático según el nivel del cliente.
- RF-05.5 Calcular subtotal, descuento, ITBIS y total en el servidor.
- RF-05.6 Cobrar en efectivo validando que lo recibido cubra el total, y calcular el cambio.
- RF-05.7 Cobrar con tarjeta registrando los últimos cuatro dígitos y aplicando la comisión del 2%.
- RF-05.8 Al cobrar, descontar existencia de productos y bolas de sabores.
- RF-05.9 Emitir un tiquete con número, líneas, descuento, impuesto, total y cambio.
- RF-05.10 Una venta cobrada no se puede modificar.
- RF-05.11 Consultar el detalle de un tiquete ya emitido, con sus productos, cantidades, precios y totales.

### RF-06 Consultas y reportes

- RF-06.1 Consultar ventas por fecha.
- RF-06.2 Ver tablero del día: total vendido, cantidad de tiquetes, promedio por tiquete,
  productos activos, alertas de stock y producto más vendido.
- RF-06.3 Buscar productos por nombre o código.
- RF-06.4 Buscar clientes por nombre, código o teléfono.
- RF-06.5 Listar solo sabores disponibles cuando se está vendiendo.

## 7. Requerimientos no funcionales

### RNF-01 Base de datos

- Los datos viven en SQL Server (LocalDB en desarrollo) con integridad referencial.
- Las relaciones usan claves primarias y foráneas.
- No se permite borrar en cascada el historial de ventas.

### RNF-02 Arquitectura

- Código separado en cuatro capas: Domain, Application, Infrastructure y Api.
- La aplicación solo depende de los DTO: no conoce la base ni EF Core.
- La comunicación cliente-servidor es HTTP con JSON y token de sesión.

### RNF-03 Rendimiento

- Consultas de lectura sin seguimiento de cambios (`AsNoTracking`).
- Pool de contextos de EF Core.
- Índices en fecha de venta, líneas y códigos únicos.
- Reporte diario resuelto con `SUM` en SQL, sin cargar el detalle de todas las ventas.

### RNF-04 Seguridad

- Las contraseñas se guardan con hash y sal por usuario.
- El token se valida en cada petición a la API.
- El error de negocio viaja como mensaje claro; los errores técnicos no exponen el stack al cliente.

### RNF-05 Usabilidad

- Menús numerados, sin comandos que memorizar.
- Mensajes de error en rojo y confirmaciones en verde.
- Toda pantalla regresa al menú anterior con la opción 0.
- El programa se ejecuta en bucle y solo termina cuando el usuario confirma que quiere salir.

### RNF-06 Portabilidad

- El cliente toma la URL del servidor de una variable de entorno.
- La cadena de conexión está en un solo archivo de configuración.

## 8. Reglas de negocio

| Código | Regla |
|---|---|
| RN-01 | Un helado tiene entre 1 y 4 bolas. |
| RN-02 | Cada bola adicional a la primera cuesta RD$ 25. |
| RN-03 | El sabor puede sumar un costo extra al precio. |
| RN-04 | Descuento por nivel: Regular 0%, Frecuente 5%, VIP 10%. |
| RN-05 | ITBIS del 18% sobre el subtotal con descuento. |
| RN-06 | La comisión de tarjeta la paga el comercio: 2% del monto. |
| RN-07 | No se vende un producto inactivo ni sin existencia. |
| RN-08 | El pago debe cubrir el total; si es efectivo, se calcula el cambio. |
| RN-09 | Una venta pagada no se edita ni se anula desde la caja. |
| RN-10 | Al vender un helado se descuentan también las bolas del sabor. |
| RN-11 | El cliente sube de nivel, nunca baja. |

## 9. Casos de uso principales

CU-01 Registrar venta en efectivo

1. El cajero inicia sesión.
2. Selecciona "New sale".
3. Indica el cliente o deja la venta como cliente de paso.
4. Agrega productos por código con su cantidad.
5. Elige efectivo e indica el monto recibido.
6. El sistema valida, calcula, descuenta inventario y muestra el tiquete.

CU-02 Registrar venta con tarjeta

Igual que CU-01, pero el pago es con tarjeta: se piden los últimos cuatro dígitos y se registra
la comisión del 2% sobre el monto cobrado.

CU-03 Reponer un sabor

1. El supervisor entra a "Flavors".
2. Selecciona el sabor y la cantidad de bolas.
3. El sistema suma la existencia y vuelve a marcar el sabor como disponible.

CU-04 Revisar el día

1. El gerente inicia sesión.
2. Abre "Dashboard".
3. Lee total vendido, tiquetes, promedio, alertas de stock y producto más vendido.

## 10. Criterios de aceptación

El proyecto se considera terminado cuando:

1. La base se crea sola en la primera corrida y contiene datos de demostración.
2. El login rechaza credenciales malas y acepta las de prueba.
3. Una venta con cliente VIP aplica 10% de descuento y 18% de ITBIS, y la suma cuadra.
4. Vender un helado baja el stock del producto y las bolas del sabor.
5. Intentar vender sin existencia muestra un error de negocio, no un fallo técnico.
6. El tablero del día refleja las ventas registradas.
7. La aplicación no puede hacer nada sin token.
8. El sistema solo termina cuando el usuario decide salir.
