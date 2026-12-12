# Diseno del Sistema
## PolarScoop - Control de Ventas de Helados

Este documento explica como esta construido el sistema: capas, clases, base de datos y
secuencia de una venta.

---

## 1. Vista de capas

```mermaid
flowchart TD
    W[Desktop<br/>WinForms: tablero, catalogos, caja] --> CL
    C[ConsoleClient<br/>menus y tiquete] --> CL
    CL[Client<br/>ApiClient compartido] -->|HTTP + JSON + token| A[Api<br/>endpoints REST]
    A --> AP[Application<br/>servicios y reglas]
    AP --> D[Domain<br/>entidades y POO]
    AP --> I[Infrastructure<br/>EF Core y repositorios]
    I --> D
    I --> DB[(SQL Server LocalDB)]
```

Regla de dependencia: las flechas van siempre hacia abajo. El dominio no conoce a nadie.
Ningun cliente conoce la base de datos; los dos comparten el mismo `ApiClient`, asi que la
logica de red y de errores vive en un solo lugar.

Las dos interfaces son intercambiables porque hablan el mismo contrato REST: la de escritorio
es la presentacion del sistema, la de consola queda como respaldo para maquinas sin entorno
grafico.

## 2. Diagrama de clases

```mermaid
classDiagram
    class Entity {
        <<abstract>>
        +int Id
        +DateTime CreatedAt
    }

    class Person {
        <<abstract>>
        +string FirstName
        +string LastName
        +string Code
        +string Phone
        +string Email
        +string FullName
        +string Role
        +UpdateContact(phone)
        +UpdateContact(phone, email)
    }

    class Customer {
        +CustomerType CustomerType
        +int LoyaltyPoints
        +decimal DiscountRate
        +AccumulatePoints(amount)
        +UpgradeTo(type)
    }

    class Employee {
        +string Username
        +string PasswordHash
        +EmployeePosition Position
        +string Shift
        +decimal DiscountRate
        +SetPasswordHash(hash)
    }

    class IDiscountable {
        <<interface>>
        +decimal DiscountRate
    }

    class Flavor {
        +string Name
        +FlavorCategory Category
        +int StockInScoops
        +decimal ExtraCost
        +bool IsAvailable
        +Consume(scoops)
        +Restock(scoops)
        +ToggleAvailability(available)
    }

    class Product {
        <<abstract>>
        +string Code
        +string Name
        +decimal BasePrice
        +int Stock
        +bool IsActive
        +string ProductKind
        +decimal UnitPrice
        +CalculateLineTotal(qty)
        +CalculateLineTotal(qty, discount)
        +DecreaseStock(qty)
        +Restock(qty)
    }

    class IceCreamProduct {
        +int FlavorId
        +int Scoops
        +Presentation Presentation
        +decimal UnitPrice
        +DecreaseStock(qty)
    }

    class Beverage {
        +string Brand
        +int VolumeMl
        +decimal UnitPrice
    }

    class Sale {
        +string Number
        +DateTime SaleDate
        +SaleStatus Status
        +decimal Subtotal
        +decimal DiscountAmount
        +decimal Tax
        +decimal Total
        +AddItem(product, qty)
        +AddItem(product, qty, unitPrice)
        +ApplyDiscount(profile)
        +ApplyDiscount(rate)
        +CalculateSubtotal()
        +CalculateSubtotal(afterDiscount)
        +QuoteTotal()
        +Pay(payment)
    }

    class SaleItem {
        +int ProductId
        +string ProductName
        +int Quantity
        +decimal UnitPrice
        +decimal LineTotal
    }

    class Payment {
        <<abstract>>
        +decimal Amount
        +string Method
        +decimal Fee
        +decimal NetAmount
    }

    class CashPayment {
        +decimal ReceivedAmount
        +decimal Change
    }

    class CardPayment {
        +string Last4
        +string AuthorizationCode
        +decimal Fee
    }

    Entity <|-- Person
    Entity <|-- Flavor
    Entity <|-- Product
    Entity <|-- Sale
    Entity <|-- SaleItem
    Entity <|-- Payment

    Person <|-- Customer
    Person <|-- Employee
    Customer ..|> IDiscountable
    Employee ..|> IDiscountable

    Product <|-- IceCreamProduct
    Product <|-- Beverage
    IceCreamProduct --> Flavor

    Payment <|-- CashPayment
    Payment <|-- CardPayment

    Sale "1" *-- "many" SaleItem
    SaleItem --> Product
    Sale --> Customer
    Sale --> Employee
    Sale "1" -- "1" Payment
```

### Por que estas clases

- `Person` es abstracta porque una persona generica no opera el sistema: o es cliente o es
  empleado, y cada una responde distinto.
- `Product` es abstracta porque solo se vende un helado o una bebida; el precio final se
  calcula distinto en cada una.
- `Payment` es abstracta porque el efectivo y la tarjeta no cobran igual: uno da cambio, la
  otra retiene comision.
- `IDiscountable` separa "quien tiene descuento" de "que descuento tiene", sin importar si es
  cliente o empleado.

## 3. Diagrama de base de datos

```mermaid
erDiagram
    PEOPLE {
        int Id PK
        string PersonType
        string FirstName
        string LastName
        string Code
        string Phone
        string Email
        string CustomerType
        int LoyaltyPoints
        string Username
        string PasswordHash
        string Position
    }

    FLAVORS {
        int Id PK
        string Name
        string Category
        int StockInScoops
        decimal ExtraCost
        bool IsAvailable
    }

    PRODUCTS {
        int Id PK
        string ProductType
        string Code
        string Name
        decimal BasePrice
        int Stock
        bool IsActive
        int FlavorId FK
        int Scoops
        string Presentation
        string Brand
        int VolumeMl
    }

    SALES {
        int Id PK
        string Number
        datetime SaleDate
        string Status
        decimal DiscountRate
        decimal Subtotal
        decimal DiscountAmount
        decimal Tax
        decimal Total
        int CustomerId FK
        int EmployeeId FK
    }

    SALEITEMS {
        int Id PK
        int SaleId FK
        int ProductId FK
        string ProductName
        int Quantity
        decimal UnitPrice
    }

    PAYMENTS {
        int Id PK
        string PaymentType
        decimal Amount
        int SaleId FK
        decimal ReceivedAmount
        string Last4
        string AuthorizationCode
    }

    FLAVORS ||--o{ PRODUCTS : "da sabor a"
    PEOPLE ||--o{ SALES : "cliente compra"
    PEOPLE ||--o{ SALES : "empleado cobra"
    SALES ||--|{ SALEITEMS : "tiene"
    PRODUCTS ||--o{ SALEITEMS : "se vende en"
    SALES ||--|| PAYMENTS : "se cobra con"
```

Herencia TPH (tabla por jerarquia): `People` guarda clientes y empleados con la columna
`PersonType`; `Products` guarda helados y bebidas con `ProductType`; `Payments` guarda efectivo
y tarjeta con `PaymentType`. Una sola tabla por jerarquia, sin duplicar columnas.

### Indices

| Tabla | Indice | Motivo |
|---|---|---|
| `Sales` | `SaleDate` | reportes del dia |
| `SaleItems` | `SaleId` | traer lineas de una venta |
| `Products` | `Code` unico | buscar por codigo en caja |
| `Flavors` | `Name` unico | evitar sabores repetidos |
| `People` | `Code` unico | identificador interno unico de personas |
| `People` | `Username` unico | login sin ambiguedad |

## 4. Secuencia: registrar una venta

```mermaid
sequenceDiagram
    actor Cajero
    participant Cliente as ConsoleClient
    participant Api as Api REST
    participant Servicio as SaleService
    participant Dominio as Sale + Product
    participant Repo as Repositorios
    participant Db as SQL Server

    Cajero->>Cliente: codigo y cantidad
    Cliente->>Api: GET /api/products?term=HEL-001 (token)
    Api->>Repo: ProductRepository.SearchAsync
    Repo->>Db: SELECT ... FROM Products
    Db-->>Cliente: datos del producto

    Cajero->>Cliente: efectivo recibido
    Cliente->>Api: POST /api/sales
    Api->>Servicio: RegisterSaleAsync
    Servicio->>Repo: cargar cliente, empleado y productos
    Servicio->>Dominio: AddItem, ApplyDiscount, Pay
    Dominio-->>Servicio: subtotal, descuento, ITBIS, total
    Servicio->>Repo: DecreaseStock, SaveAsync
    Repo->>Db: UPDATE stock + INSERT venta, lineas y pago (una transaccion)
    Db-->>Servicio: OK
    Servicio-->>Api: SaleDto
    Api-->>Cliente: 201 Created + tiquete
    Cliente-->>Cajero: tiquete impreso en pantalla
```

## 5. Secuencia: login y llamada autenticada

```mermaid
sequenceDiagram
    participant Cliente
    participant Api
    participant Auth as AuthService
    participant Sesiones as SessionStore
    participant Db

    Cliente->>Api: POST /api/auth/login
    Api->>Auth: LoginAsync(user, pass)
    Auth->>Db: buscar empleado por usuario o codigo
    Auth->>Auth: PBKDF2.Verify(pass, hash)
    Auth->>Sesiones: Create(nombre, rol, id)
    Sesiones-->>Auth: token GUID (4 h)
    Auth-->>Cliente: token

    Cliente->>Api: GET /api/reports/dashboard (Bearer token)
    Api->>Sesiones: Find(token)
    Sesiones-->>Api: sesion valida
    Api-->>Cliente: datos del tablero
```

## 6. Estructura de paquetes

```
IceCreamShop.Domain
|-- Common/Entity.cs
|-- Abstractions/IDiscountable.cs
|-- Enums/ (FlavorCategory, Presentation, CustomerType, EmployeePosition, SaleStatus, PaymentMethodType)
|-- Exceptions/ (ShopException, BusinessRuleException, NotFoundException, ValidationException)
`-- Entities/ (Person, Customer, Employee, Flavor, Product, IceCreamProduct, Beverage, Sale, SaleItem, Payment, CashPayment, CardPayment)

IceCreamShop.Application
|-- Abstractions/ (5 interfaces de repositorio)
|-- Dtos/ (records de entrada y salida)
|-- Mapping/DtoMapper.cs
|-- Security/ (PasswordHasher, SessionStore)
`-- Services/ (AuthService, FlavorService, ProductService, CustomerService, SaleService, ReportService)

IceCreamShop.Infrastructure
|-- Persistence/IceCreamDbContext.cs
|-- Persistence/DatabaseInitializer.cs
|-- Repositories/ (5 implementaciones)
`-- DependencyInjection.cs

IceCreamShop.Api
|-- Controllers/ (Auth, Flavors, Products, Customers, Sales, Reports)
`-- Program.cs (DI, base de datos, manejo de errores, middleware de token)

IceCreamShop.Client
|-- ApiClient.cs (login, catalogos, ventas, reportes y manejo de errores)
`-- Settings.cs (URL del servidor, configurable por ICE_CREAM_API_URL)

IceCreamShop.Desktop
|-- Program.cs (top-level statements, hilo STA, arranque y cierre del servidor)
|-- BackendLauncher.cs (levanta la API solo si el puerto 5199 esta cerrado)
|-- LoginForm.cs
|-- MainForm.cs (pestanas: Tablero, Sabores, Productos, Ventas, Clientes)
`-- Ui/ (Theme, InputDialog, SaleForm)

IceCreamShop.ConsoleClient
|-- Program.cs (top-level statements)
`-- Ui/ (ConsoleHelper, ShopConsoleApp, Settings)
```

## 7. Decisiones tecnicas y su motivo

| Decision | Motivo | Alternativa descartada |
|---|---|---|
| Aplicacion de escritorio WinForms como presentacion | El sistema es de mostrador: tablero, tablas y botones se explican solos | Solo consola: menos legible para el usuario final |
| Cliente de consola conservado | Sirve como respaldo y demuestra que la API es independiente de la interfaz | Eliminarlo: se pierde la prueba de que las capas estan desacopladas |
| `IceCreamShop.Client` compartido | Un solo lugar para rutas, token y manejo de errores HTTP | Copiar el cliente en cada interfaz: se desincronizan |
| La app de escritorio levanta la API sola | Doble clic y listo, sin abrir terminales | Pedirle al usuario que arranque el servidor a mano |
| API REST intermedia | Separa el cliente de la base; permite dos cajas en la misma base | Cliente que habla directo con SQL: no es distribuido |
| EF Core con SQL Server LocalDB | Base real, sin instalar servidor aparte | MySQL: no estaba instalado en el equipo |
| Herencia TPH | Una tabla por jerarquia, simple de leer y consultar | TPT: mas tablas, mas joins |
| Totales persistidos en `Sales` | El reporte diario no tiene que recalcular lineas | Calcular en memoria: mas lento con muchos datos |
| Token en memoria | Simple y suficiente para una demo distribuida | JWT firmado: mas codigo, mismo resultado en el aula |
| `decimal` para dinero | Evita errores de redondeo de `double` | `double`: no se usa nunca para dinero |
| Calculo de totales en el servidor | El cliente no puede inventar precios | Calcular en el cliente: riesgo de manipulacion |

## 8. Como se manejan los errores

1. El dominio lanza `ValidationException`, `BusinessRuleException` o `NotFoundException`.
2. La API las traduce: 400, 409 y 404 respectivamente, con `{ "error": "mensaje" }`.
3. El cliente muestra ese mensaje en rojo y vuelve al menu. El programa nunca se cierra por un
   error de negocio.

## 9. Optimizacion medida

- Reporte diario: `SELECT SUM(Total) FROM Sales WHERE SaleDate ...` en vez de cargar todas las
  lineas. Una sola consulta agregada.
- Listado de ventas: `Include` de lineas, cliente, empleado y pago en una consulta.
- Lecturas con `AsNoTracking` y contexto en pool.
- Venta: un `SaveChanges` para venta, lineas, pago y descuento de stock.
