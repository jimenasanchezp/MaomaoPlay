# Capítulo V: Implementación Multi-SGBD y Comparativa Técnica (FBD)

El presente capítulo documenta la materialización física y operativa de la base de datos relacional `MaomaoPlayDB` en dos sistemas gestores heterogéneos: **Microsoft SQL Server 2022** (entorno empresarial propietario) y **PostgreSQL 16+** (entorno de software libre, compatible con despliegue en PostgreSQL 18). En continuidad con el modelo lógico normalizado en BCNF del Capítulo III y la segmentación de servidores definida en el Capítulo IV (Subred 5, `192.168.10.176/28`, VLAN 40), se detallan la codificación DDL y DML de las 22 entidades, la estrategia de indexación con borrado lógico, el dictamen comparativo de portabilidad SQL, el mecanismo de conmutación en caliente (*Hot Swap*) implementado en `MaomaoPlay.Web` (.NET 8 / Entity Framework Core 8.0.10) y las pruebas funcionales de persistencia y verificación criptográfica de credenciales.

De acuerdo con la matriz de deslinde del proyecto, la implementación física conserva el reparto equitativo de **11 tablas del Submódulo A** (Carolina Sustaita: infraestructura, videojuegos, rentas y soporte) y **11 tablas del Submódulo B** (Jimena Sanchez: clientes, punto de venta, finanzas, seguridad RBAC y bitácora), con **26 llaves foráneas operativas** y **66 llaves foráneas de auditoría** enlazadas a `tbl_usuarios_empleados(id_usuario)`.

---

## 5.1 Implementación en Microsoft SQL Server (DDL, tipos de datos, índices y DML)

La implementación para el motor empresarial se consolidó en el script ejecutable `maomao_sqlserver_v2.sql` (985 líneas en dialecto Transact-SQL), estructurado en cinco secciones secuenciales delimitadas por lotes `GO` bajo el esquema predeterminado `dbo.`.

### 5.1.1 Estructura del Script DDL, Tipos de Datos y Cardinalidades

El script inicia con la creación explícita de la base de datos (`CREATE DATABASE MaomaoPlayDB;`) y la selección de contexto (`USE MaomaoPlayDB;`). Para garantizar la portabilidad de caracteres Unicode (títulos de videojuegos, nombres completos, descripciones en español) y la precisión temporal y monetaria, se adoptaron los siguientes tipos de datos nativos de SQL Server:

* **Identificadores autoincrementales:** `INT IDENTITY(1,1) NOT NULL` en las 20 tablas con llave primaria simple; las 2 tablas asociativas N:M (`tbl_equipo_juegos` y `tbl_rol_permisos`) utilizan llave primaria compuesta `(PK, FK)`.
* **Cadenas de texto Unicode:** `NVARCHAR(n)` (longitudes de 15 a 255 caracteres según dominio).
* **Banderas lógicas:** `BIT NOT NULL` con valores por defecto `0` (falso) o `1` (verdadero).
* **Marcas de tiempo UTC:** `DATETIME2(0)` con valor predeterminado `SYSUTCDATETIME()`, evitando imprecisiones de `DATETIME` tradicional.
* **Valores monetarios y métricas exactas:** `NUMERIC(10,2)` para precios, montos y costos, y `NUMERIC(7,2)` para `horas_totales_jugadas` en `tbl_clientes`.

El siguiente fragmento de `maomao_sqlserver_v2.sql` ejemplifica la definición de la entidad maestra `tbl_equipos` y la entidad transaccional `tbl_rentas_tiempo`, mostrando restricciones nombradas (`PK_`, `UQ_`, `FK_`, `CK_`) y el bloque transversal de 7 columnas de auditoría:

```sql
-- [ESTUDIANTE A - TABLA 6] Equipos físicos de juego: 12 PCs Gamer y 4 Consolas
CREATE TABLE dbo.tbl_equipos (
    id_equipo INT IDENTITY(1,1) NOT NULL,
    codigo_equipo NVARCHAR(20) NOT NULL,
    nombre_equipo NVARCHAR(50) NOT NULL,
    id_tipo_equipo INT NOT NULL,
    id_estatus_equipo INT NOT NULL,
    direccion_ip NVARCHAR(15) NOT NULL,
    direccion_mac NVARCHAR(17) NOT NULL,
    especificaciones NVARCHAR(250) NULL,
    fecha_adquisicion DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT PK_equipos PRIMARY KEY (id_equipo),
    CONSTRAINT UQ_equipos_codigo UNIQUE (codigo_equipo),
    CONSTRAINT UQ_equipos_ip UNIQUE (direccion_ip),
    CONSTRAINT UQ_equipos_mac UNIQUE (direccion_mac),
    CONSTRAINT FK_equipos_tipo FOREIGN KEY (id_tipo_equipo)
        REFERENCES dbo.tbl_cat_tipos_equipo(id_tipo_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_equipos_estatus FOREIGN KEY (id_estatus_equipo)
        REFERENCES dbo.tbl_cat_estatus_equipo(id_estatus_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,

    -- Columnas estándar de Auditoría e Inmutabilidad
    eliminado BIT NOT NULL DEFAULT 0,
    fecha_creacion DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    fecha_modificacion DATETIME2(0) NULL,
    fecha_eliminacion DATETIME2(0) NULL,
    id_usuario_crea INT NOT NULL,
    id_usuario_modifica INT NULL,
    id_usuario_elimina INT NULL
);
GO

-- [ESTUDIANTE A - TABLA 9] Rentas de tiempo de juego (Entidad transaccional)
CREATE TABLE dbo.tbl_rentas_tiempo (
    id_renta INT IDENTITY(1,1) NOT NULL,
    folio_renta NVARCHAR(20) NOT NULL,
    id_equipo INT NOT NULL,
    id_cliente INT NOT NULL,
    id_tarifa INT NOT NULL,
    id_usuario_cajero INT NOT NULL,
    id_estatus_renta INT NOT NULL,
    fecha_hora_inicio DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    fecha_hora_fin DATETIME2(0) NULL,
    minutos_contratados INT NOT NULL,
    minutos_consumidos INT NOT NULL DEFAULT 0,
    monto_tiempo NUMERIC(10,2) NOT NULL,
    CONSTRAINT PK_rentas_tiempo PRIMARY KEY (id_renta),
    CONSTRAINT UQ_rentas_tiempo_folio UNIQUE (folio_renta),
    CONSTRAINT FK_rentas_equipo FOREIGN KEY (id_equipo) REFERENCES dbo.tbl_equipos(id_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_rentas_cliente FOREIGN KEY (id_cliente) REFERENCES dbo.tbl_clientes(id_cliente) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_rentas_tarifa FOREIGN KEY (id_tarifa) REFERENCES dbo.tbl_tarifas_tiempo(id_tarifa) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_rentas_usuario FOREIGN KEY (id_usuario_cajero) REFERENCES dbo.tbl_usuarios_empleados(id_usuario) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_rentas_estatus FOREIGN KEY (id_estatus_renta) REFERENCES dbo.tbl_cat_estatus_renta(id_estatus_renta) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT CK_rentas_minutos_contratados CHECK (minutos_contratados > 0),
    CONSTRAINT CK_rentas_minutos_consumidos CHECK (minutos_consumidos >= 0),
    CONSTRAINT CK_rentas_monto CHECK (monto_tiempo >= 0.00),

    eliminado BIT NOT NULL DEFAULT 0,
    fecha_creacion DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    fecha_modificacion DATETIME2(0) NULL,
    fecha_eliminacion DATETIME2(0) NULL,
    id_usuario_crea INT NOT NULL,
    id_usuario_modifica INT NULL,
    id_usuario_elimina INT NULL
);
GO
```

Para evitar dependencias circulares durante la creación de tablas (*ciclos DDL*), dado que `tbl_usuarios_empleados` es referenciada por las 3 columnas de auditoría de todas las tablas (incluyéndose a sí misma), las **66 llaves foráneas de auditoría** se declaran en la **Sección 5** mediante `ALTER TABLE ... ADD CONSTRAINT` una vez insertados los registros semilla:

```sql
-- Sección 5: Declaración diferida de auditoría (ejemplo en tbl_usuarios_empleados)
ALTER TABLE dbo.tbl_usuarios_empleados
    ADD CONSTRAINT FK_usuarios_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_usuarios_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_usuarios_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO
```

### 5.1.2 Flujo de Datos Operativo y Cardinalidades Implementadas

La Tabla 5.1 resume el flujo relacional desde la captura de catálogos y seguridad hasta el cierre financiero en caja, conectando las cardinalidades del modelo lógico con sus restricciones físicas en DDL.

**Tabla 5.1**  
*Flujo de Datos Transaccional y Cardinalidades Físicas en `MaomaoPlayDB`*

| Etapa del Flujo | Entidad Padre (1) | Entidad Hija (N) | Cardinalidad | Acción `ON DELETE` | Propósito Operativo |
| :--- | :--- | :--- | :---: | :---: | :--- |
| 1. Seguridad RBAC | `tbl_roles` | `tbl_usuarios_empleados` | `1 : N` | `NO ACTION` | Asigna un rol único por empleado. |
| 1. Seguridad RBAC | `tbl_roles` / `tbl_permisos` | `tbl_rol_permisos` | `N : M` | `CASCADE` | Matriz de permisos granulares por rol. |
| 2. Inventario HW | `tbl_cat_tipos_equipo` | `tbl_equipos` | `1 : N` | `NO ACTION` | Especializa las 12 PCs y 4 consolas. |
| 2. Catálogo Juegos | `tbl_equipos` / `tbl_juegos` | `tbl_equipo_juegos` | `N : M` | `CASCADE` | Controla qué títulos están en cada estación. |
| 3. Renta de Tiempo | `tbl_equipos`, `tbl_clientes`, `tbl_tarifas_tiempo` | `tbl_rentas_tiempo` | `1 : N` | `NO ACTION` | Abre sesión cronometrada con folio único. |
| 4. Punto de Venta | `tbl_rentas_tiempo` | `tbl_ventas` | `0..1 : N` | `NO ACTION` | `id_renta` es `NULL` en ventas de solo cafetería. |
| 4. Detalle Ticket | `tbl_ventas`, `tbl_productos` | `tbl_detalle_venta` | `1 : N` | `CASCADE` / `NO ACTION` | Desglosa botanas y bebidas vendidas. |
| 5. Liquidación | `tbl_ventas`, `tbl_cat_metodos_pago` | `tbl_pagos` | `1 : N` | `CASCADE` / `NO ACTION` | Permite pagos mixtos (efectivo/tarjeta/transferencia). |
| 6. Soporte y Audit. | `tbl_usuarios_empleados` | `tbl_bitacora_accesos` | `1 : N` | `NO ACTION` | Trazabilidad inmutable de accesos y cortes. |

### 5.1.3 Estrategia de Índices No Agrupados y Filtrados

Además de los índices agrupados (*Clustered*) generados automáticamente por cada `PRIMARY KEY` y los índices únicos de `UNIQUE`, `maomao_sqlserver_v2.sql` define **8 índices secundarios**: 3 índices compuestos para consultas de rango temporal y 5 **índices filtrados** (*Filtered Indexes*) que excluyen registros con borrado lógico (`WHERE eliminado = 0`), reduciendo el tamaño de página y acelerando el punto de venta:

```sql
-- Índices compuestos para reportes operativos y auditoría
CREATE NONCLUSTERED INDEX ix_rentas_equipo_fecha ON dbo.tbl_rentas_tiempo (id_equipo, fecha_hora_inicio);
CREATE NONCLUSTERED INDEX ix_ventas_cliente_fecha ON dbo.tbl_ventas (id_cliente, fecha_venta);
CREATE NONCLUSTERED INDEX ix_bitacora_usuario_fecha ON dbo.tbl_bitacora_accesos (id_usuario, fecha_hora);

-- Índices Filtrados (Filtered Indexes para Borrado Lógico)
CREATE NONCLUSTERED INDEX ix_equipos_activos ON dbo.tbl_equipos (id_equipo) WHERE eliminado = 0;
CREATE NONCLUSTERED INDEX ix_clientes_activos ON dbo.tbl_clientes (id_cliente) WHERE eliminado = 0;
CREATE NONCLUSTERED INDEX ix_productos_activos ON dbo.tbl_productos (id_producto) WHERE eliminado = 0;
CREATE NONCLUSTERED INDEX ix_rentas_activos ON dbo.tbl_rentas_tiempo (id_renta) WHERE eliminado = 0;
CREATE NONCLUSTERED INDEX ix_ventas_activos ON dbo.tbl_ventas (id_venta) WHERE eliminado = 0;
GO
```

### 5.1.4 Sembrado DML y Orden de Integridad

La **Sección 4** inserta los datos iniciales en orden estricto de dependencias (primero `tbl_roles`, `tbl_permisos`, `tbl_rol_permisos` y los 5 empleados en `tbl_usuarios_empleados`, seguidos por los 5 catálogos, tarifas, los 16 equipos físicos, videojuegos, clientes, productos y transacciones de prueba). Al finalizar el script, una consulta de verificación con `UNION ALL` audita el conteo exacto de registros en las 22 tablas.

---

## 5.2 Implementación en SGBD de Software Libre (PostgreSQL 16+)

Como motor de software libre se seleccionó **PostgreSQL 16+** (con soporte verificado también en PostgreSQL 18 mediante el script local `subir_postgresql.bat` y el proveedor `Npgsql.EntityFrameworkCore.PostgreSQL` 8.0.10), debido a su estricto apego al estándar SQL:2016, su licencia permisiva *PostgreSQL License* (analizada en el Capítulo VI) y su soporte nativo de índices parciales y columnas de identidad estándar.

### 5.2.1 Adaptación DDL y Tipos de Datos en `maomao_postgresql_v2.sql`

El script `maomao_postgresql_v2.sql` (932 líneas) replica exactamente la arquitectura de 5 secciones, las 22 tablas y las 92 llaves foráneas (26 operativas + 66 de auditoría). Las principales adaptaciones respecto a SQL Server son:

* **Identidad estándar SQL:** Sustitución de `IDENTITY(1,1)` por `INT GENERATED ALWAYS AS IDENTITY NOT NULL`.
* **Cadenas UTF-8:** `VARCHAR(n)` nativo (en PostgreSQL con codificación `UTF8`, `VARCHAR` almacena caracteres multibyte sin requerir el prefijo `N`).
* **Booleanos nativos:** `BOOLEAN NOT NULL` con literales `TRUE` y `FALSE` en lugar de `BIT` (`1` / `0`).
* **Marcas de tiempo:** `TIMESTAMP(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0)` y `DATE NOT NULL DEFAULT CURRENT_DATE`.

Fragmento equivalente de `tbl_equipos` y `tbl_rentas_tiempo` en `maomao_postgresql_v2.sql`:

```sql
-- [ESTUDIANTE A - TABLA 6] Equipos físicos de juego en PostgreSQL 16+
CREATE TABLE tbl_equipos (
    id_equipo INT GENERATED ALWAYS AS IDENTITY NOT NULL,
    codigo_equipo VARCHAR(20) NOT NULL,
    nombre_equipo VARCHAR(50) NOT NULL,
    id_tipo_equipo INT NOT NULL,
    id_estatus_equipo INT NOT NULL,
    direccion_ip VARCHAR(15) NOT NULL,
    direccion_mac VARCHAR(17) NOT NULL,
    especificaciones VARCHAR(250) NULL,
    fecha_adquisicion DATE NOT NULL DEFAULT CURRENT_DATE,
    CONSTRAINT PK_equipos PRIMARY KEY (id_equipo),
    CONSTRAINT UQ_equipos_codigo UNIQUE (codigo_equipo),
    CONSTRAINT UQ_equipos_ip UNIQUE (direccion_ip),
    CONSTRAINT UQ_equipos_mac UNIQUE (direccion_mac),
    CONSTRAINT FK_equipos_tipo FOREIGN KEY (id_tipo_equipo)
        REFERENCES tbl_cat_tipos_equipo(id_tipo_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_equipos_estatus FOREIGN KEY (id_estatus_equipo)
        REFERENCES tbl_cat_estatus_equipo(id_estatus_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,

    -- Columnas estándar de Auditoría e Inmutabilidad
    eliminado BOOLEAN NOT NULL DEFAULT FALSE,
    fecha_creacion TIMESTAMP(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),
    fecha_modificacion TIMESTAMP(0) NULL,
    fecha_eliminacion TIMESTAMP(0) NULL,
    id_usuario_crea INT NOT NULL,
    id_usuario_modifica INT NULL,
    id_usuario_elimina INT NULL
);
```

### 5.2.2 Índices Parciales y Despliegue Automatizado

PostgreSQL implementa índices *B-Tree* estándar y soporta cláusulas `WHERE` para **índices parciales** equivalentes a los índices filtrados de SQL Server:

```sql
CREATE INDEX ix_rentas_equipo_fecha ON tbl_rentas_tiempo (id_equipo, fecha_hora_inicio);
CREATE INDEX ix_ventas_cliente_fecha ON tbl_ventas (id_cliente, fecha_venta);
CREATE INDEX ix_bitacora_usuario_fecha ON tbl_bitacora_accesos (id_usuario, fecha_hora);

-- Índices Parciales (Soft Delete Filtering)
CREATE INDEX ix_equipos_activos ON tbl_equipos (id_equipo) WHERE eliminado = FALSE;
CREATE INDEX ix_clientes_activos ON tbl_clientes (id_cliente) WHERE eliminado = FALSE;
CREATE INDEX ix_productos_activos ON tbl_productos (id_producto) WHERE eliminado = FALSE;
CREATE INDEX ix_rentas_activos ON tbl_rentas_tiempo (id_renta) WHERE eliminado = FALSE;
CREATE INDEX ix_ventas_activos ON tbl_ventas (id_venta) WHERE eliminado = FALSE;
```

Asimismo, en la capa de aplicación (`Program.cs`), se habilitó el interruptor de compatibilidad para que `DateTime` UTC de .NET 8 se persista sin excepciones de zona horaria sobre columnas `TIMESTAMP(0)`:

```csharp
// Compatibilidad total de DateTime UTC con TIMESTAMP(0) en PostgreSQL 16+
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
```

Para automatizar la creación de la base `maomaoplaydb` y la carga del script con codificación `UTF8`, el proyecto incluye el asistente por lotes [subir_postgresql.bat](file:///c:/Users/jimes/Downloads/proyecto_01/subir_postgresql.bat), que ejecuta `psql.exe` en dos pasos (`CREATE DATABASE maomaoplaydb;` y `-f maomao_postgresql_v2.sql`).

---

## 5.3 Dictamen de compatibilidad y reporte comparativo de sintaxis SQL

### 5.3.1 Reporte Comparativo de Sintaxis SQL (T-SQL vs. PostgreSQL)

La Tabla 5.2 contrasta las diferencias sintácticas y semánticas resueltas entre ambos dialectos para garantizar una portabilidad íntegra del esquema de 22 tablas.

**Tabla 5.2**  
*Comparativa Técnica de Sintaxis SQL entre Microsoft SQL Server 2022 y PostgreSQL 16+*

| Elemento / Característica | Microsoft SQL Server (T-SQL) | PostgreSQL 16+ (Estándar SQL) | Impacto en Portabilidad |
| :--- | :--- | :--- | :--- |
| **Creación y contexto de BD** | `CREATE DATABASE MaomaoPlayDB; GO USE MaomaoPlayDB;` | `CREATE DATABASE maomaoplaydb;` y conexión directa vía `psql -d` | Alto: `GO` y `USE` son exclusivos de T-SQL. |
| **Esquema predeterminado** | Prefijo explícito `dbo.tbl_*` | Esquema `public` implícito (`tbl_*`) | Bajo: manejado por `MaomaoDbContext`. |
| **Llave autoincremental** | `INT IDENTITY(1,1) NOT NULL` | `INT GENERATED ALWAYS AS IDENTITY NOT NULL` | Medio: sintaxis distinta, mismo comportamiento en EF Core. |
| **Cadenas de texto Unicode** | `NVARCHAR(n)` (UTF-16) | `VARCHAR(n)` (UTF-8 en base de datos) | Bajo: longitud equivalente en caracteres. |
| **Tipo booleano** | `BIT NOT NULL DEFAULT 0` / `1` | `BOOLEAN NOT NULL DEFAULT FALSE` / `TRUE` | Medio: requiere ajuste en cláusulas `WHERE` de SQL puro. |
| **Fecha y hora UTC** | `DATETIME2(0) DEFAULT SYSUTCDATETIME()` | `TIMESTAMP(0) DEFAULT CURRENT_TIMESTAMP(0)` | Medio: en .NET 8 requiere `EnableLegacyTimestampBehavior`. |
| **Fecha de adquisición** | `DATE DEFAULT CAST(GETDATE() AS DATE)` | `DATE DEFAULT CURRENT_DATE` | Bajo: función nativa distinta. |
| **Índices con filtro lógico** | `CREATE NONCLUSTERED INDEX ... WHERE eliminado = 0;` | `CREATE INDEX ... WHERE eliminado = FALSE;` | Bajo: ambos soportan índices filtrados/parciales nativos. |
| **Restricciones `CHECK` y `FK`** | `CONSTRAINT CK_*`, `ON UPDATE NO ACTION ON DELETE NO ACTION` | Sintaxis idéntica al estándar SQL | Nulo: 100 % portable sin cambios. |

### 5.3.2 Arquitectura de Conmutación en Caliente (*Hot Swap* Multi-SGBD)

Además de la paridad a nivel de scripts SQL, `MaomaoPlay.Web` implementa un mecanismo real de **Hot Swap Multi-SGBD** que permite alternar en tiempo de ejecución entre SQL Server (puerto `1433`) y PostgreSQL (puerto `5432`) sin reiniciar el servidor web. El flujo opera en tres capas:

1. **Estado centralizado (`DatabaseProviderState.cs`):** Servicio registrado como `Singleton` que lee `ActiveDatabase` de `appsettings.json` y expone `SwitchProvider()` protegido con `lock` para concurrencia segura.
2. **Inyección dinámica de `DbContext` (`Program.cs`):** En cada petición HTTP, el alcance *Scoped* evalúa `providerState.IsPostgres` para seleccionar `options.UseNpgsql(pgConn)` o `options.UseSqlServer(sqlConn)` junto con `InterceptorAuditoria`.
3. **Validación previa a la conmutación (`SoporteAdminController.HotSwap`):** Antes de cambiar el proveedor activo (acción restringida con `[SoloAdministradorGeneral]`), el controlador abre una conexión directa al motor destino y ejecuta `SELECT COUNT(*) FROM ... tbl_usuarios_empleados;` para confirmar conectividad y existencia del esquema, capturando fallos específicos como `28P01` (contraseña incorrecta) o `3D000` (base de datos inexistente) sin interrumpir el servicio:

```csharp
// Fragmento de SoporteAdminController.cs: validación previa al Hot Swap
if (string.Equals(candidato, "PostgreSQL", StringComparison.OrdinalIgnoreCase))
{
    var pgConnStr = _configuration.GetConnectionString("PostgreSQL");
    await using var pgConn = new NpgsqlConnection(pgConnStr);
    await pgConn.OpenAsync();
    await using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM tbl_usuarios_empleados;", pgConn);
    await cmd.ExecuteScalarAsync();
}
else
{
    var sqlConnStr = _configuration.GetConnectionString("SqlServer");
    await using var sqlConn = new SqlConnection(sqlConnStr);
    await sqlConn.OpenAsync();
    await using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.tbl_usuarios_empleados;", sqlConn);
    await cmd.ExecuteScalarAsync();
}
var nuevoMotor = _providerState.SwitchProvider(candidato);
```

> **Alcance operativo del *Hot Swap*:** La conmutación en caliente cambia dinámicamente el motor activo en memoria para demostrar portabilidad e interoperabilidad Multi-SGBD sin reiniciar la aplicación web. **No realiza replicación ni sincronización automática en tiempo real** entre motores: ambas bases de datos comparten el mismo sembrado inicial (`maomao_sqlserver_v2.sql` y `maomao_postgresql_v2.sql`), pero las transacciones ejecutadas posteriormente permanecen aisladas en el SGBD que se encontraba activo al momento de la operación. La replicación o migración automatizada entre nodos queda fuera del alcance actual y se contempla como trabajo a futuro.

### 5.3.3 Dictamen Técnico de Compatibilidad

Se dictamina **compatibilidad funcional y estructural del 100 %** entre `maomao_sqlserver_v2.sql` y `maomao_postgresql_v2.sql`. Ambos motores mantienen idéntica estructura de 22 tablas en BCNF, idénticas cardinalidades (26 FKs operativas + 66 FKs de auditoría), idénticos índices de rendimiento y plena interoperabilidad con `MaomaoDbContext` mediante Entity Framework Core 8.0.10, permitiendo el cambio en caliente (*Hot Swap*) sin alteración de reglas de negocio ni pérdida de integridad referencial.

---

## 5.4 Pruebas funcionales de persistencia de credenciales criptográficas

En cumplimiento de los requerimientos de seguridad del proyecto (Sección 2.2 de especificaciones) y del Principio de Seguridad del Artículo 16 Constitucional, la tabla `tbl_usuarios_empleados` prohíbe el almacenamiento de contraseñas en texto plano, definiendo las columnas `password_hash` y `password_salt` (`NVARCHAR(255)` en SQL Server / `VARCHAR(255)` en PostgreSQL).

### 5.4.1 Esquema Criptográfico Dual y Flujo de Autenticación

El módulo de seguridad (`ServicioCriptografico.cs`, `AuthController.cs` y `UsuariosEmpleadosController.cs`) opera un esquema híbrido que unifica las cuentas semilla cargadas por SQL con las altas y actualizaciones realizadas desde la interfaz web:

1. **Cuentas semilla en DML (PBKDF2-SHA512 + Salt CSPRNG):** Los 5 usuarios iniciales (`admin_lore`, `cajera_jimena`, `tecnico_sergio`, `supervisor_carolina` y `auditor_marco`) se insertan en ambos scripts SQL con un *salt* hexadecimal de 32 bytes (64 caracteres) y un *hash* derivado de 64 bytes (128 caracteres hexadecimales) generado con **PBKDF2-HMAC-SHA512** a `100,000` iteraciones.
2. **Altas y cambios en tiempo de ejecución (BCrypt):** Al registrar o editar un empleado en `UsuariosEmpleadosController`, `GenerarHashBcrypt()` genera un *salt* y un *hash* mediante **BCrypt** con factor de costo `12` (`WorkFactorBcrypt = 12`, prefijo `$2a$/$2b$/$2y$`).
3. **Verificación unificada en tiempo constante:** `VerificarPassword()` detecta automáticamente el formato del hash almacenado y aplica `CryptographicOperations.FixedTimeEquals` para PBKDF2-SHA512 o `BCrypt.Net.BCrypt.Verify` para BCrypt. Además, `AuthController` verifica un `HashFalso` precomputado cuando el usuario no existe para evitar ataques de enumeración por medición de tiempo, y aplica límite de tasa (`10` intentos/minuto por IP) y pausa progresiva por usuario + IP (`5` fallos → `5` minutos, hasta un máximo de `60` minutos).

```csharp
// Fragmento de ServicioCriptografico.cs: verificación dual PBKDF2-SHA512 y BCrypt
public bool VerificarPassword(string passwordPlano, string hashAlmacenado, string? saltAlmacenado = null)
{
    if (string.IsNullOrEmpty(passwordPlano) || string.IsNullOrEmpty(hashAlmacenado))
        return false;

    // 1. Verificación primaria con BCrypt.Net-Next ($2a$/$2b$/$2y$, WorkFactor 12)
    if (hashAlmacenado.StartsWith("$2", StringComparison.Ordinal))
        return BCrypt.Net.BCrypt.Verify(passwordPlano, hashAlmacenado);

    // 2. Compatibilidad con cuentas semilla de los scripts SQL (PBKDF2-SHA512 + Salt Hex)
    if (!string.IsNullOrWhiteSpace(saltAlmacenado) && hashAlmacenado.Length == 128)
    {
        var saltBytes = Convert.FromHexString(saltAlmacenado.Trim());
        var expectedHashBytes = Convert.FromHexString(hashAlmacenado.Trim());
        var derivedBytes = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(passwordPlano),
            saltBytes,
            Pbkdf2Iterations, // 100,000 iteraciones
            HashAlgorithmName.SHA512,
            Pbkdf2HashByteSize); // 64 bytes

        return CryptographicOperations.FixedTimeEquals(derivedBytes, expectedHashBytes);
    }
    return false;
}
```

### 5.4.2 Matriz de Pruebas Funcionales de Persistencia y Verificación

La Tabla 5.3 documenta los escenarios de prueba funcional diseñados para validar la persistencia criptográfica en ambos SGBD.

**Tabla 5.3**  
*Matriz de Pruebas Funcionales de Persistencia Criptográfica Multi-SGBD*

| ID Prueba | Escenario Evaluado | Entrada / Acción | Comportamiento Esperado en BD y App | Estado / Mecanismo Verificador |
| :--- | :--- | :--- | :--- | :--- |
| **PF-01** | Persistencia de semilla PBKDF2-SHA512 en SQL Server y PostgreSQL | Consulta `SELECT nombre_usuario, LEN(password_hash), LEN(password_salt)` (o `LENGTH`) | Las 5 cuentas semilla muestran hash de 128 chars hex y salt de 64 chars hex; cero contraseñas legibles. | Verificado en `maomao_sqlserver_v2.sql` y `maomao_postgresql_v2.sql` |
| **PF-02** | Autenticación con cuenta semilla | Login con `admin_lore` y contraseña correspondiente | `VerificarPassword()` deriva PBKDF2-SHA512 (100,000 iteraciones) y valida con `FixedTimeEquals`; registra `LOGIN_EXITOSO` en `tbl_bitacora_accesos`. | Implementado en `AuthController.cs` y `ServicioCriptografico.cs` |
| **PF-03** | Alta de empleado con BCrypt | Crear usuario desde `UsuariosEmpleados/Create` | `GenerarHashBcrypt()` persiste hash `$2a$12$...` + salt en `tbl_usuarios_empleados`; nunca almacena `password_plano`. | Implementado en `UsuariosEmpleadosController.cs` |
| **PF-04** | Defensa contra enumeración y fuerza bruta | 5 intentos fallidos con usuario existente o inexistente | Evalúa `HashFalso` en tiempo constante, registra `LOGIN_FALLIDO` y activa pausa temporal progresiva (5 a 60 min) + *rate limiter* (10/min). | Implementado en `AuthController.cs` y `Program.cs` |
| **PF-05** | Persistencia tras *Hot Swap* Multi-SGBD | Conmutar de SQL Server a PostgreSQL desde `SoporteAdmin/HotSwap` y reautenticar | La validación previa de `tbl_usuarios_empleados` tiene éxito y el login funciona indistintamente en PostgreSQL 16+. | Implementado en `SoporteAdminController.cs` |

---

## Referencias

Microsoft. (2024). *Documentación técnica de Microsoft SQL Server 2022*. Microsoft Learn. https://learn.microsoft.com/es-es/sql/sql-server/

Microsoft. (2024). *Entity Framework Core 8 — Database providers*. Microsoft Learn. https://learn.microsoft.com/en-us/ef/core/providers/

National Institute of Standards and Technology [NIST]. (2010). *Recommendation for password-based key derivation (NIST Special Publication 800-132)*. U.S. Department of Commerce. https://doi.org/10.6028/NIST.SP.800-132

OWASP Foundation. (2024). *Password storage cheat sheet*. OWASP Cheat Sheet Series. https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html

PostgreSQL Global Development Group. (2024). *PostgreSQL 16 documentation*. https://www.postgresql.org/docs/16/

Silberschatz, A., Korth, H. F., & Sudarshan, S. (2020). *Database system concepts* (7th ed.). McGraw-Hill Education.
