# PolarScoop - Control de Ventas de Helados

Proyecto final de Programacion I (ITLA). Sistema de control de ventas para una heladeria:
sabores, productos, clientes, caja y reportes.

Autor: Luis Felipe Del Rosario Casilla
Asignatura: Programacion I - 2026-C-3

---

## 1. Que resuelve

Una heladeria vende helados por bolas y bebidas. Hoy el control se lleva en papel, lo que
provoca tres problemas: no se sabe cuanto quedo de cada sabor, no hay historial confiable de
ventas y las multas o descuentos se aplican de memoria.

Este sistema resuelve eso con una aplicacion de escritorio (ventanas, tablas y botones) y un
cliente de consola, ambos hablando con el mismo servidor por HTTP. El servidor es el unico que
toca la base de datos, aplica las reglas y calcula los precios.

## 2. Arquitectura

Arquitectura distribuida en capas. Cada capa solo conoce la de abajo.

```
+----------------------+   +----------------------+        HTTP/JSON
| IceCreamShop.Desktop |   | ConsoleClient        |  -------------------->  +---------------------------+
| (WinForms, ventanas) |   | (consola, menus)     |  <--------------------  |    IceCreamShop.Api       |
+----------+-----------+   +----------+-----------+     token de sesion     |  (servidor REST, Kestrel) |
           |                          |                                    +-------------+-------------+
           `----------> IceCreamShop.Client <---------------------------------------------+
                        (ApiClient + Settings, codigo HTTP compartido)                   |
                                                                              +------------v-------------+
                                                                              | IceCreamShop.Application  |
                                                                              |  reglas de negocio, DTOs  |
                                                                              +------------+-------------+
                                                                                           |
                                                                              +------------v-------------+
                                                                              |  IceCreamShop.Domain      |
                                                                              |  entidades, POO pura      |
                                                                              +------------+-------------+
                                                                                           |
                                                                              +------------v-------------+
                                                                              | IceCreamShop.Infrastructure|
                                                                              | EF Core + repositorios    |
                                                                              +------------+-------------+
                                                                                           |
                                                                              +------------v-------------+
                                                                              | SQL Server LocalDB        |
                                                                              | base IceCreamShopDb       |
                                                                              +---------------------------+
```

| Proyecto | Responsabilidad | Depende de |
|---|---|---|
| `IceCreamShop.Domain` | Entidades, herencia, reglas propias del objeto | nada |
| `IceCreamShop.Application` | Servicios, validaciones de negocio, DTOs, sesiones | Domain |
| `IceCreamShop.Infrastructure` | EF Core, repositorios, siembra de datos | Domain, Application |
| `IceCreamShop.Api` | Endpoints REST, autenticacion por token, manejo de errores | Application, Infrastructure |
| `IceCreamShop.Client` | Cliente HTTP reutilizable: sesion, errores, todos los endpoints | Application (solo DTOs) |
| `IceCreamShop.Desktop` | Aplicacion de escritorio WinForms: acceso, tablero, catalogos, caja | Client, Application (solo DTOs) |
| `IceCreamShop.ConsoleClient` | Interfaz de consola: login, menus, venta, reportes | Client, Application (solo DTOs) |

Las dos interfaces usan el mismo `ApiClient`, asi que un endpoint nuevo se agrega una sola vez.

## 3. Requisitos

- Windows con .NET SDK 10 instalado (`dotnet --version`).
- SQL Server LocalDB (viene con Visual Studio o con SQL Server Express).
- No hace falta instalar MySQL, ni XAMPP, ni Workbench.

Verificar LocalDB:

```
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

## 4. Como se ejecuta

Doble clic en **`Abrir Heladeria.bat`**. Ese archivo compila el proyecto y abre la aplicacion de
escritorio; la aplicacion levanta el servidor sola si no esta corriendo.

Tambien se puede abrir a mano:

```
dotnet build
src\IceCreamShop.Desktop\bin\Debug\net10.0-windows\IceCreamShop.Desktop.exe
```

La primera corrida crea la base `IceCreamShopDb` y carga 8 sabores, 7 productos, 2 empleados,
4 clientes y 3 ventas de ejemplo.

Credenciales de demostracion:

| Usuario | Contrasena | Rol |
|---|---|---|
| `admin` | `admin123` | Manager |
| `cajero` | `cajero123` | Cashier |

### Que trae la ventana principal

| Pestana | Contenido |
|---|---|
| Tablero | Ventas del dia, tiquetes, promedio, productos activos, stock bajo y sabor mas vendido |
| Sabores | Listar, crear, reponer bolas, activar o desactivar |
| Productos | Buscar, crear helado, crear bebida, reponer, cambiar precio, activar o desactivar |
| Ventas | Ventas de una fecha con total del dia |
| Clientes | Buscar, crear y subir de nivel |

El alta de cliente pide solo nombre, apellido, telefono y correo. La heladeria no necesita
cedulas ni documentos, asi que el sistema no los pide: el codigo del cliente (`CLI-0001`,
`CLI-0002`...) lo asigna el servidor. Los empleados usan `EMP-001`, `EMP-002`.

El boton **+ Nueva venta** abre la caja: catalogo a la izquierda, carrito y cobro a la derecha.
La venta se confirma contra el servidor y muestra el tiquete.

### Version de consola

`Abrir Consola.bat` hace lo mismo que la de escritorio, pero en modo texto. Es la version que
se puede correr por SSH o en una maquina sin entorno grafico.

Terminal 1 - servidor:

```
dotnet run --project src\IceCreamShop.Api
```

Queda escuchando en `http://localhost:5199`.

Terminal 2 - cliente de consola:

```
dotnet run --project src\IceCreamShop.ConsoleClient
```

Tambien hay accesos directos: `run-api.bat` y `run-client.bat`.

### Cambiar de servidor

El cliente toma la URL de la variable de entorno `ICE_CREAM_API_URL`:

```
set ICE_CREAM_API_URL=http://192.168.1.50:5199
dotnet run --project src\IceCreamShop.ConsoleClient
```

Eso permite que dos cajas en maquinas distintas usen el mismo servidor y la misma base:
es la parte distribuida del proyecto. La aplicacion de escritorio respeta la misma variable.

### Cambiar de base de datos

La cadena de conexion vive en `src/IceCreamShop.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "Default": "Server=(localdb)\\MSSQLLocalDB;Database=IceCreamShopDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Cambiando esa cadena por una instancia `.\SQLEXPRESS` o por una base en red, el resto del
sistema no cambia: solo la infraestructura conoce el motor.

## 5. Endpoints

Todos exigen `Authorization: Bearer <token>`, menos el login.

| Metodo | Ruta | Uso |
|---|---|---|
| POST | `/api/auth/login` | Iniciar sesion, devuelve token |
| POST | `/api/auth/logout` | Cerrar sesion |
| GET | `/api/flavors?onlyAvailable=` | Listar sabores |
| POST | `/api/flavors` | Crear sabor |
| POST | `/api/flavors/{id}/restock` | Reponer bolas |
| PATCH | `/api/flavors/{id}/availability?available=` | Activar o apagar sabor |
| GET | `/api/products?term=&kind=` | Buscar productos |
| GET | `/api/products/{id}` | Ver producto |
| POST | `/api/products/icecreams` | Crear helado |
| POST | `/api/products/beverages` | Crear bebida |
| POST | `/api/products/{id}/restock` | Reponer unidades |
| PUT | `/api/products/{id}/price` | Cambiar precio |
| PATCH | `/api/products/{id}/active?active=` | Activar o desactivar |
| GET | `/api/customers?term=` | Listar o buscar clientes |
| POST | `/api/customers` | Crear cliente |
| PATCH | `/api/customers/{id}/level?level=` | Subir de nivel |
| POST | `/api/sales` | Registrar venta y cobrar |
| GET | `/api/sales?date=` | Ventas de una fecha |
| GET | `/api/sales/{id}` | Ver una venta |
| GET | `/api/reports/dashboard` | Tablero del dia |
| GET | `/api/reports/sales?date=` | Reporte de ventas |

Ejemplo de venta:

```json
POST /api/sales
{
  "employeeId": 5,
  "customerId": 3,
  "paymentMethod": "Cash",
  "amountReceived": 500,
  "cardLast4": "",
  "manualDiscountRate": 0,
  "lines": [
    { "productId": 4, "quantity": 2 },
    { "productId": 2, "quantity": 1 }
  ]
}
```

El cliente no manda precios ni totales: el servidor los calcula.

## 6. Modelo de clases

```
Person (abstracta)
  - Customer        -> descuento por nivel
  - Employee        -> usuario, hash de contrasena, puesto

Product (abstracta)
  - IceCreamProduct -> sabor, bolas, presentacion
  - Beverage        -> marca, volumen

Payment (abstracta)
  - CashPayment     -> efectivo recibido y cambio
  - CardPayment     -> comision del 2%

Sale -> SaleItem (lineas)
Flavor
```

Detalle completo con diagramas en `docs/02-diseno.md`.

## 7. Conceptos de POO aplicados

| Concepto | Donde |
|---|---|
| Clases y objetos | `Domain/Entities/*` |
| Encapsulamiento | setters privados y validaciones dentro de la entidad |
| Herencia | `Person -> Customer/Employee`, `Product -> IceCreamProduct/Beverage` |
| Clases abstractas | `Person`, `Product`, `Payment` |
| Metodos abstractos | `Person.Role`, `Product.UnitPrice`, `Payment.Fee` |
| Polimorfismo | `product.UnitPrice` devuelve precios distintos segun el producto |
| Interfaz | `IDiscountable` en `Customer` y `Employee` |
| Sobrecarga de constructores | `Customer`, `Employee`, `Flavor`, `IceCreamProduct`, `Beverage`, `CardPayment`, `Sale` |
| Sobrecarga de metodos | `Sale.AddItem`, `Sale.ApplyDiscount`, `Sale.CalculateSubtotal`, `Product.CalculateLineTotal`, `Person.UpdateContact` |
| Separacion en capas | Domain / Application / Infrastructure / Api / Client / Desktop / Console |
| Conexion a base de datos | EF Core + SQL Server LocalDB |
| Arquitectura distribuida | clientes HTTP (escritorio y consola) + API REST + token de sesion |
| Presentacion grafica | WinForms con tablero, tablas y formularios de caja |

## 8. Optimizacion aplicada

1. `AsNoTracking()` en todas las consultas de lectura: menos memoria y menos trabajo del contexto.
2. `AddDbContextPool`: el modelo y el contexto se reutilizan entre peticiones.
3. Totales de venta congelados en columnas (`Subtotal`, `DiscountAmount`, `Tax`, `Total`):
   el reporte diario hace un `SUM` en SQL, sin traer las lineas.
4. Un solo `SaveChanges` por venta: EF abre la transaccion y confirma todo o nada.
5. Indices: `SaleDate` para reportes, `SaleId` en lineas, `Code` en productos, `Username` y
   `Code` unicos en personas.
6. Carga de lineas, cliente, empleado y pago con `Include` en una sola consulta, en vez de
   lanzar una consulta por cada venta.
7. Stock y bolas se descuentan en la misma operacion que el cobro, para no vender dos veces
   lo mismo.
8. Devoluciones y pagos usan `decimal` (nunca `double`) y `Math.Round` con dos decimales.

## 9. Estructura del repositorio

```
Proyecto final programacion 1/
|-- IceCreamShop.slnx
|-- README.md
|-- Abrir Heladeria.bat
|-- Abrir Consola.bat
|-- run-api.bat
|-- run-client.bat
|-- docs/
|   |-- 01-requisitos.md
|   |-- 02-diseno.md
|   `-- presentacion.html
`-- src/
    |-- IceCreamShop.Domain/
    |-- IceCreamShop.Application/
    |-- IceCreamShop.Infrastructure/
    |-- IceCreamShop.Api/
    |-- IceCreamShop.Client/
    |-- IceCreamShop.Desktop/
    `-- IceCreamShop.ConsoleClient/
```

## 10. Datos de prueba

| Elemento | Detalle |
|---|---|
| Sabores | Vanilla, Chocolate, Strawberry, Mango, Passion Fruit, Cookies & Cream, Pistachio, Salted Caramel |
| Productos | 4 helados y 3 bebidas |
| Clientes | 1 regular, 1 frecuente, 1 VIP, 1 regular |
| Empleados | admin (Manager), cajero (Cashier) |
| Ventas | 3 ventas del dia con descuento, efectivo y tarjeta |

El sabor Salted Caramel arranca con 8 bolas a proposito: sirve para mostrar la alerta de
existencia baja en el tablero y la validacion de stock al vender.
