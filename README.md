# Sistema Farmacorp POS Express

Implementación de la práctica *06.Test.Farmacorp.SistemaERP*: módulos Express y ERP con las
reglas del negocio **Base** y de la estrategia **GanaMax**, siguiendo el *Estándar de Codificación
.NET de Farmacorp* (02).

## Arquitectura N-Capas

| Proyecto | Capa | Contenido |
|---|---|---|
| `FarmacorpTest` | Presentación (consola) | Menú, opciones por transacción, textos en `Recursos/Textos.resx`, raíz de composición IoC |
| `FarmacorpTest.Negocio` | Negocio | Servicios, reglas Base/GanaMax (patrón Strategy), modelos, mensajes en `Recursos/Mensajes.resx` |
| `FarmacorpTest.Datos` | Acceso a datos | `FarmacorpContexto` (Entity Framework 6 Code First), configuraciones Fluent API, `Repositorio<T>`, `UnidadDeTrabajo`, migraciones y `DatosIniciales` |
| `FarmacorpTest.Entidades` | Entidades | Clases del modelo (diagrama Express / ERP) |
| `FarmacorpTest.Pruebas` | Pruebas | Pruebas unitarias xUnit de reglas y servicios, sobre una base en memoria (Effort) |

Dependencias: Presentación → Negocio → Datos → Entidades. Cada capa registra sus dependencias
con un método de extensión (`AgregarCapaDatos`, `AgregarCapaNegocio`, `AgregarCapaPresentacion`).

## Ejecución

Plataforma: **.NET Framework 4.8** (proyectos estilo SDK, C# moderno con `LangVersion latest` + PolySharp).

Requisitos (Windows): .NET Framework 4.8 Developer Pack o Visual Studio 2022+, un .NET SDK para usar `dotnet`
y SQL Server Express LocalDB (`(localdb)\MSSQLLocalDB`).

```powershell
dotnet build FarmacorpTest.slnx
FarmacorpTest\bin\Debug\net48\FarmacorpTest.exe
```

Al iniciar, la aplicación aplica las migraciones de Entity Framework 6 y crea la base `FarmacorpTestNetFx`
con tipos de producto y categorías iniciales. Pruebas: `dotnet test`.

Para agregar una migración se usa `ef6.exe` (incluido en el paquete `EntityFramework`) sobre la salida compilada
de la consola, por ejemplo:

```powershell
$ef6 = "$env:USERPROFILE\.nuget\packages\entityframework\6.5.2\tools\net45\any\ef6.exe"
$bin = "FarmacorpTest\bin\Debug\net48"
& $ef6 migrations add <Nombre> --assembly "$bin\FarmacorpTest.Datos.dll" --config "$bin\FarmacorpTest.exe.config" `
    --migrations-config ConfiguracionMigraciones --project-dir "FarmacorpTest.Datos\" --root-namespace FarmacorpTest.Datos
```

## Transacciones y reglas

| Transacción | Regla | Base | GanaMax |
|---|---|---|---|
| 1. Registro de producto ERP | `UniqueCodigo` automático | GUID v7 | igual |
| | RN1: precio | costo + 50 % | costo + 80 % |
| 2. Código de barras | `UniqueCodigo` automático | GUID v7 | igual |
| 3. Asignación de categorías | — | sin duplicados, solo categorías activas | igual |
| 4. Venta (un producto) | RN2: guarda `UniqueCodigo` en `VentaExpress.UniqueProducto` | sí | igual |
| | RN3: descuento si tiene **una única** categoría | 30 % | 10 % |
| | RN4: stock | cantidad ≤ stock | además, el stock restante debe ser > 10 |
| | RN5: descuenta el stock en `ErpProductos` | sí | igual |

**Cambio de estrategia:** el valor inicial se toma de `appsettings.json` (`ReglasNegocio:Estrategia`:
`Base` o `GanaMax`) y puede cambiarse en cualquier momento desde la opción 7 del menú.
`ReglasNegocioGanaMax` hereda de `ReglasNegocioBase` y solo redefine las reglas 1, 3 y 4.

## Decisiones de diseño

- **Margen:** se interpreta como recargo sobre el costo (`precio = costo × (1 + margen)`), redondeado a 2 decimales.
- **Descuento:** se aplica sobre el subtotal (`precio × cantidad`).
- **RN1** se evalúa al registrar el producto: un producto registrado en Base conserva su precio aunque luego se active GanaMax.
- **Concurrencia:** `ErpProductos.Stock` es token de concurrencia, de modo que dos ventas simultáneas no descuentan el mismo stock.
- **.NET Framework 4.8 y Entity Framework 6:** la versión original (.NET 10 + EF Core 10) sigue en la rama `main`.
  En .NET Framework la fecha de vencimiento es `DateTime` mapeado a `date` (no existe `DateOnly`), el GUID v7 se arma
  en `GeneradorCodigoUnico` (no existe `Guid.CreateVersion7`) y los datos iniciales se cargan desde `DatosIniciales`
  en la semilla de las migraciones (EF6 no tiene `HasData`). `VentaExpress` tiene la navegación `ExpProducto`
  porque EF6 la necesita para declarar la llave foránea.
- **Estándar de codificación:** las columnas del diagrama se conservan en la base (`IdProducto`, `Activo`, `IdCategoriaPadre`…),
  pero las propiedades siguen el estándar (`Id`, `EsActivo`, `IdPadre`) y se mapean con `HasColumnName`.
