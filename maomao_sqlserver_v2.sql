-- ============================================================================
-- PROYECTO INTEGRADOR: MAOMAO PLAY - GAMING CENTER & ESPORTS LOUNGE
-- SGBD: Microsoft SQL Server (Transact-SQL) - Versión 3.0
-- NORMATIVA: Tecnológico Nacional de México (TecNM) - AEF-1031 / IFE-1005 / IFR-1024
-- TOTAL DE TABLAS: 22 (11 Estudiante A / 11 Estudiante B) - 0% Tablas Huérfanas
-- ARQUITECTURA DE AUDITORÍA: 7 Columnas de Auditoría e Inmutabilidad en las 22 Tablas
-- LLAVES FORÁNEAS DE AUDITORÍA: 66 FKs declaradas al final vía ALTER TABLE (Cero ciclos DDL)
-- ============================================================================

CREATE DATABASE MaomaoPlayDB;
GO

USE MaomaoPlayDB;
GO

-- ============================================================================
-- SECCIÓN 1: DDL - TABLAS BASE Y CATÁLOGOS PARAMÉTRICOS (Con Auditoría)
-- ============================================================================

-- [ESTUDIANTE A - TABLA 1] Catálogo de tipos de equipo (Catálogo simple)
CREATE TABLE dbo.tbl_cat_tipos_equipo (
    id_tipo_equipo INT IDENTITY(1,1) NOT NULL,
    nombre_tipo NVARCHAR(50) NOT NULL,
    descripcion NVARCHAR(150) NULL,
    CONSTRAINT PK_cat_tipos_equipo PRIMARY KEY (id_tipo_equipo),
    CONSTRAINT UQ_cat_tipos_equipo_nombre UNIQUE (nombre_tipo),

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

-- [ESTUDIANTE A - TABLA 2] Catálogo de estatus de equipos (Catálogo simple)
CREATE TABLE dbo.tbl_cat_estatus_equipo (
    id_estatus_equipo INT IDENTITY(1,1) NOT NULL,
    nombre_estatus NVARCHAR(30) NOT NULL,
    permite_renta BIT NOT NULL DEFAULT 1,
    CONSTRAINT PK_cat_estatus_equipo PRIMARY KEY (id_estatus_equipo),
    CONSTRAINT UQ_cat_estatus_equipo_nombre UNIQUE (nombre_estatus),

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

-- [ESTUDIANTE A - TABLA 3] Catálogo de categorías de juego (Catálogo simple)
CREATE TABLE dbo.tbl_cat_categorias_juego (
    id_categoria_juego INT IDENTITY(1,1) NOT NULL,
    nombre_categoria NVARCHAR(50) NOT NULL,
    descripcion NVARCHAR(150) NULL,
    CONSTRAINT PK_cat_categorias_juego PRIMARY KEY (id_categoria_juego),
    CONSTRAINT UQ_cat_categorias_juego_nombre UNIQUE (nombre_categoria),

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

-- [ESTUDIANTE A - TABLA 4] Catálogo de estatus de rentas (Catálogo simple)
CREATE TABLE dbo.tbl_cat_estatus_renta (
    id_estatus_renta INT IDENTITY(1,1) NOT NULL,
    nombre_estatus NVARCHAR(30) NOT NULL,
    CONSTRAINT PK_cat_estatus_renta PRIMARY KEY (id_estatus_renta),
    CONSTRAINT UQ_cat_estatus_renta_nombre UNIQUE (nombre_estatus),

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

-- [ESTUDIANTE B - TABLA 1] Catálogo de métodos de pago (Catálogo simple)
CREATE TABLE dbo.tbl_cat_metodos_pago (
    id_metodo_pago INT IDENTITY(1,1) NOT NULL,
    nombre_metodo NVARCHAR(50) NOT NULL,
    requiere_referencia BIT NOT NULL DEFAULT 0,
    CONSTRAINT PK_cat_metodos_pago PRIMARY KEY (id_metodo_pago),
    CONSTRAINT UQ_cat_metodos_pago_nombre UNIQUE (nombre_metodo),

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

-- ============================================================================
-- SECCIÓN 2: DDL - ENTIDADES MAESTRAS Y SEGURIDAD RBAC (Con Auditoría)
-- ============================================================================

-- [ESTUDIANTE A - TABLA 5] Tarifas de tiempo de renta (Entidad maestra)
CREATE TABLE dbo.tbl_tarifas_tiempo (
    id_tarifa INT IDENTITY(1,1) NOT NULL,
    nombre_tarifa NVARCHAR(50) NOT NULL,
    minutos_duracion INT NOT NULL,
    precio NUMERIC(10,2) NOT NULL,
    es_activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT PK_tarifas_tiempo PRIMARY KEY (id_tarifa),
    CONSTRAINT UQ_tarifas_tiempo_nombre UNIQUE (nombre_tarifa),
    CONSTRAINT CK_tarifas_tiempo_minutos CHECK (minutos_duracion > 0),
    CONSTRAINT CK_tarifas_tiempo_precio CHECK (precio > 0.00),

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

-- [ESTUDIANTE A - TABLA 6] Equipos físicos de juego: 12 PCs Gamer y 4 Consolas (Entidad maestra)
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
    CONSTRAINT FK_equipos_tipo FOREIGN KEY (id_tipo_equipo) REFERENCES dbo.tbl_cat_tipos_equipo(id_tipo_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_equipos_estatus FOREIGN KEY (id_estatus_equipo) REFERENCES dbo.tbl_cat_estatus_equipo(id_estatus_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,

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

-- [ESTUDIANTE A - TABLA 7] Catálogo maestro de videojuegos disponibles (Entidad maestra)
CREATE TABLE dbo.tbl_juegos (
    id_juego INT IDENTITY(1,1) NOT NULL,
    titulo NVARCHAR(100) NOT NULL,
    id_categoria_juego INT NOT NULL,
    clasificacion_edad NVARCHAR(10) NOT NULL DEFAULT 'T',
    max_jugadores INT NOT NULL DEFAULT 1,
    desarrollador NVARCHAR(80) NULL,
    es_activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT PK_juegos PRIMARY KEY (id_juego),
    CONSTRAINT UQ_juegos_titulo UNIQUE (titulo),
    CONSTRAINT FK_juegos_categoria FOREIGN KEY (id_categoria_juego) REFERENCES dbo.tbl_cat_categorias_juego(id_categoria_juego) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT CK_juegos_jugadores CHECK (max_jugadores >= 1),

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

-- [ESTUDIANTE B - TABLA 2] Clientes del Gaming Center (Entidad maestra / LFPDPPP)
CREATE TABLE dbo.tbl_clientes (
    id_cliente INT IDENTITY(1,1) NOT NULL,
    gamertag NVARCHAR(30) NOT NULL,
    nombre_completo NVARCHAR(100) NOT NULL,
    telefono NVARCHAR(15) NOT NULL,
    correo_electronico NVARCHAR(100) NULL,
    fecha_registro DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    horas_totales_jugadas NUMERIC(7,2) NOT NULL DEFAULT 0.00,
    puntos_lealtad INT NOT NULL DEFAULT 0,
    acepto_aviso_privacidad BIT NOT NULL DEFAULT 1,
    fecha_aceptacion_privacidad DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_clientes PRIMARY KEY (id_cliente),
    CONSTRAINT UQ_clientes_gamertag UNIQUE (gamertag),
    CONSTRAINT CK_clientes_horas CHECK (horas_totales_jugadas >= 0.00),
    CONSTRAINT CK_clientes_puntos CHECK (puntos_lealtad >= 0),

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

-- [ESTUDIANTE B - TABLA 3] Productos de dulcería / cafetería (Entidad maestra)
CREATE TABLE dbo.tbl_productos (
    id_producto INT IDENTITY(1,1) NOT NULL,
    codigo_barras NVARCHAR(30) NOT NULL,
    nombre_producto NVARCHAR(80) NOT NULL,
    precio_venta NUMERIC(10,2) NOT NULL,
    costo_unitario NUMERIC(10,2) NOT NULL,
    stock_actual INT NOT NULL DEFAULT 0,
    stock_minimo INT NOT NULL DEFAULT 5,
    es_activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT PK_productos PRIMARY KEY (id_producto),
    CONSTRAINT UQ_productos_codigo_barras UNIQUE (codigo_barras),
    CONSTRAINT CK_productos_precio CHECK (precio_venta > 0.00),
    CONSTRAINT CK_productos_costo CHECK (costo_unitario > 0.00),
    CONSTRAINT CK_productos_stock CHECK (stock_actual >= 0),
    CONSTRAINT CK_productos_stock_min CHECK (stock_minimo >= 0),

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

-- [ESTUDIANTE B - TABLA 4] Roles de empleados para control de accesos RBAC (Seguridad)
CREATE TABLE dbo.tbl_roles (
    id_rol INT IDENTITY(1,1) NOT NULL,
    nombre_rol NVARCHAR(40) NOT NULL,
    descripcion NVARCHAR(150) NULL,
    CONSTRAINT PK_roles PRIMARY KEY (id_rol),
    CONSTRAINT UQ_roles_nombre UNIQUE (nombre_rol),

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

-- [ESTUDIANTE B - TABLA 5] Permisos del sistema (Seguridad)
CREATE TABLE dbo.tbl_permisos (
    id_permiso INT IDENTITY(1,1) NOT NULL,
    clave_permiso NVARCHAR(40) NOT NULL,
    modulo NVARCHAR(40) NOT NULL,
    descripcion NVARCHAR(150) NULL,
    CONSTRAINT PK_permisos PRIMARY KEY (id_permiso),
    CONSTRAINT UQ_permisos_clave UNIQUE (clave_permiso),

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

-- [ESTUDIANTE B - TABLA 6] Asignación N:M de permisos a roles (Seguridad / Intermedia)
CREATE TABLE dbo.tbl_rol_permisos (
    id_rol INT NOT NULL,
    id_permiso INT NOT NULL,
    fecha_asignacion DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_rol_permisos PRIMARY KEY (id_rol, id_permiso),
    CONSTRAINT FK_rol_permisos_rol FOREIGN KEY (id_rol) REFERENCES dbo.tbl_roles(id_rol) ON UPDATE NO ACTION ON DELETE CASCADE,
    CONSTRAINT FK_rol_permisos_permiso FOREIGN KEY (id_permiso) REFERENCES dbo.tbl_permisos(id_permiso) ON UPDATE NO ACTION ON DELETE CASCADE,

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

-- [ESTUDIANTE B - TABLA 7] Cuentas de empleados con contraseñas seguras hasheadas (Seguridad)
CREATE TABLE dbo.tbl_usuarios_empleados (
    id_usuario INT IDENTITY(1,1) NOT NULL,
    id_rol INT NOT NULL,
    nombre_usuario NVARCHAR(30) NOT NULL,
    nombre_completo NVARCHAR(100) NOT NULL,
    correo_institucional NVARCHAR(100) NOT NULL,
    password_hash NVARCHAR(255) NOT NULL,
    password_salt NVARCHAR(255) NOT NULL,
    es_activo BIT NOT NULL DEFAULT 1,
    ultimo_login DATETIME2(0) NULL,
    CONSTRAINT PK_usuarios_empleados PRIMARY KEY (id_usuario),
    CONSTRAINT UQ_usuarios_nombre UNIQUE (nombre_usuario),
    CONSTRAINT UQ_usuarios_correo UNIQUE (correo_institucional),
    CONSTRAINT FK_usuarios_rol FOREIGN KEY (id_rol) REFERENCES dbo.tbl_roles(id_rol) ON UPDATE NO ACTION ON DELETE NO ACTION,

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

-- ============================================================================
-- SECCIÓN 3: DDL - RELACIONES DE MUCHOS A MUCHOS (N:M) Y TRANSACCIONES OPERATIVAS
-- ============================================================================

-- [ESTUDIANTE A - TABLA 8] Videojuegos instalados en cada equipo (Intermedia N:M)
CREATE TABLE dbo.tbl_equipo_juegos (
    id_equipo INT NOT NULL,
    id_juego INT NOT NULL,
    fecha_instalacion DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    version_instalada NVARCHAR(20) NULL,
    CONSTRAINT PK_equipo_juegos PRIMARY KEY (id_equipo, id_juego),
    CONSTRAINT FK_equipo_juegos_equipo FOREIGN KEY (id_equipo) REFERENCES dbo.tbl_equipos(id_equipo) ON UPDATE NO ACTION ON DELETE CASCADE,
    CONSTRAINT FK_equipo_juegos_juego FOREIGN KEY (id_juego) REFERENCES dbo.tbl_juegos(id_juego) ON UPDATE NO ACTION ON DELETE CASCADE,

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

-- [ESTUDIANTE A - TABLA 9] Rentas de tiempo y sesiones de juego (Entidad transaccional)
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

-- [ESTUDIANTE A - TABLA 10] Bitácora de mantenimiento a equipos y controles (Transaccional)
CREATE TABLE dbo.tbl_mantenimiento (
    id_mantenimiento INT IDENTITY(1,1) NOT NULL,
    id_equipo INT NOT NULL,
    id_usuario_tecnico INT NOT NULL,
    tipo_mantenimiento NVARCHAR(20) NOT NULL DEFAULT 'Preventivo',
    descripcion_problema NVARCHAR(250) NOT NULL,
    acciones_realizadas NVARCHAR(250) NULL,
    costo_reparacion NUMERIC(10,2) NOT NULL DEFAULT 0.00,
    fecha_ingreso DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    fecha_entrega DATETIME2(0) NULL,
    CONSTRAINT PK_mantenimiento PRIMARY KEY (id_mantenimiento),
    CONSTRAINT FK_mantenimiento_equipo FOREIGN KEY (id_equipo) REFERENCES dbo.tbl_equipos(id_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_mantenimiento_tecnico FOREIGN KEY (id_usuario_tecnico) REFERENCES dbo.tbl_usuarios_empleados(id_usuario) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT CK_mantenimiento_tipo CHECK (tipo_mantenimiento IN ('Preventivo', 'Correctivo')),
    CONSTRAINT CK_mantenimiento_costo CHECK (costo_reparacion >= 0.00),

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

-- [ESTUDIANTE A - TABLA 11] Reportes de daños causados a periféricos (Transaccional)
CREATE TABLE dbo.tbl_reportes_danos (
    id_reporte_dano INT IDENTITY(1,1) NOT NULL,
    id_equipo INT NOT NULL,
    id_cliente INT NOT NULL,
    id_usuario_reporta INT NOT NULL,
    periferico_afectado NVARCHAR(50) NOT NULL,
    descripcion_dano NVARCHAR(250) NOT NULL,
    monto_cobrado NUMERIC(10,2) NOT NULL DEFAULT 0.00,
    fecha_reporte DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    es_pagado BIT NOT NULL DEFAULT 0,
    CONSTRAINT PK_reportes_danos PRIMARY KEY (id_reporte_dano),
    CONSTRAINT FK_danos_equipo FOREIGN KEY (id_equipo) REFERENCES dbo.tbl_equipos(id_equipo) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_danos_cliente FOREIGN KEY (id_cliente) REFERENCES dbo.tbl_clientes(id_cliente) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_danos_usuario FOREIGN KEY (id_usuario_reporta) REFERENCES dbo.tbl_usuarios_empleados(id_usuario) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT CK_danos_monto CHECK (monto_cobrado >= 0.00),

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

-- [ESTUDIANTE B - TABLA 8] Ventas de mostrador que unifican tiempo y cafetería (Transaccional)
CREATE TABLE dbo.tbl_ventas (
    id_venta INT IDENTITY(1,1) NOT NULL,
    folio_venta NVARCHAR(20) NOT NULL,
    id_cliente INT NOT NULL,
    id_usuario_cajero INT NOT NULL,
    id_renta INT NULL,
    subtotal NUMERIC(10,2) NOT NULL DEFAULT 0.00,
    total_descuento NUMERIC(10,2) NOT NULL DEFAULT 0.00,
    total_neto NUMERIC(10,2) NOT NULL,
    fecha_venta DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_ventas PRIMARY KEY (id_venta),
    CONSTRAINT UQ_ventas_folio UNIQUE (folio_venta),
    CONSTRAINT FK_ventas_cliente FOREIGN KEY (id_cliente) REFERENCES dbo.tbl_clientes(id_cliente) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_ventas_usuario FOREIGN KEY (id_usuario_cajero) REFERENCES dbo.tbl_usuarios_empleados(id_usuario) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT FK_ventas_renta FOREIGN KEY (id_renta) REFERENCES dbo.tbl_rentas_tiempo(id_renta) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT CK_ventas_subtotal CHECK (subtotal >= 0.00),
    CONSTRAINT CK_ventas_descuento CHECK (total_descuento >= 0.00),
    CONSTRAINT CK_ventas_total CHECK (total_neto >= 0.00),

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

-- [ESTUDIANTE B - TABLA 9] Detalle de productos de dulcería vendidos (Intermedia N:M)
CREATE TABLE dbo.tbl_detalle_venta (
    id_detalle_venta INT IDENTITY(1,1) NOT NULL,
    id_venta INT NOT NULL,
    id_producto INT NOT NULL,
    cantidad INT NOT NULL,
    precio_unitario NUMERIC(10,2) NOT NULL,
    subtotal_linea NUMERIC(10,2) NOT NULL,
    CONSTRAINT PK_detalle_venta PRIMARY KEY (id_detalle_venta),
    CONSTRAINT FK_detalle_venta_venta FOREIGN KEY (id_venta) REFERENCES dbo.tbl_ventas(id_venta) ON UPDATE NO ACTION ON DELETE CASCADE,
    CONSTRAINT FK_detalle_venta_producto FOREIGN KEY (id_producto) REFERENCES dbo.tbl_productos(id_producto) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT CK_detalle_cantidad CHECK (cantidad > 0),
    CONSTRAINT CK_detalle_precio CHECK (precio_unitario > 0.00),
    CONSTRAINT CK_detalle_subtotal CHECK (subtotal_linea > 0.00),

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

-- [ESTUDIANTE B - TABLA 10] Pagos y liquidaciones de cuentas multi-método / mixtos (Transaccional)
CREATE TABLE dbo.tbl_pagos (
    id_pago INT IDENTITY(1,1) NOT NULL,
    id_venta INT NOT NULL,
    id_metodo_pago INT NOT NULL,
    monto_pagado NUMERIC(10,2) NOT NULL,
    cambio_entregado NUMERIC(10,2) NOT NULL DEFAULT 0.00,
    numero_operacion_voucher NVARCHAR(50) NULL,
    fecha_pago DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_pagos PRIMARY KEY (id_pago),
    CONSTRAINT FK_pagos_venta FOREIGN KEY (id_venta) REFERENCES dbo.tbl_ventas(id_venta) ON UPDATE NO ACTION ON DELETE CASCADE,
    CONSTRAINT FK_pagos_metodo FOREIGN KEY (id_metodo_pago) REFERENCES dbo.tbl_cat_metodos_pago(id_metodo_pago) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT CK_pagos_monto CHECK (monto_pagado > 0.00),
    CONSTRAINT CK_pagos_cambio CHECK (cambio_entregado >= 0.00),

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

-- [ESTUDIANTE B - TABLA 11] Bitácora de accesos y auditoría de seguridad (Auditoría de eventos)
CREATE TABLE dbo.tbl_bitacora_accesos (
    id_bitacora INT IDENTITY(1,1) NOT NULL,
    id_usuario INT NOT NULL,
    direccion_ip NVARCHAR(45) NOT NULL,
    tipo_evento NVARCHAR(50) NOT NULL,
    fecha_hora DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    detalles NVARCHAR(250) NULL,
    CONSTRAINT PK_bitacora_accesos PRIMARY KEY (id_bitacora),
    CONSTRAINT FK_bitacora_usuario FOREIGN KEY (id_usuario) REFERENCES dbo.tbl_usuarios_empleados(id_usuario) ON UPDATE NO ACTION ON DELETE NO ACTION,
    CONSTRAINT CK_bitacora_tipo_evento CHECK (tipo_evento IN ('LOGIN_EXITOSO', 'LOGIN_FALLIDO', 'LOGOUT', 'CUENTA_BLOQUEADA', 'ACCESO_PAUSADO', 'ACCESO_DENEGADO', 'CIERRE_CAJA', 'PASSWORD_CAMBIADA')),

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

-- ============================================================================
-- ÍNDICES DE RENDIMIENTO Y FILTRADO POR BORRADO LÓGICO
-- ============================================================================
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

-- ============================================================================
-- SECCIÓN 4: DML - SEMBRADO DE DATOS (Orden Estricto de Integridad)
-- ============================================================================

-- 1. Roles de Empleados (5 registros)
INSERT INTO dbo.tbl_roles (nombre_rol, descripcion, id_usuario_crea) VALUES
('Administrador General', 'Acceso total y configuración integral del negocio', 1),
('Cajero de Mostrador', 'Apertura de sesiones, cobros unificados y ventas de cafetería', 1),
('Técnico de Soporte', 'Mantenimiento preventivo, correctivo y reportes de hardware', 1),
('Supervisor de Torneos', 'Organización de retas y torneos comunitarios de eSports', 1),
('Auditor Contable', 'Acceso de solo lectura para cortes de caja y bitácoras', 1);

-- 2. Permisos del Sistema (6 registros)
INSERT INTO dbo.tbl_permisos (clave_permiso, modulo, descripcion, id_usuario_crea) VALUES
('RENT_OPEN', 'Rentas', 'Iniciar una nueva renta de equipo', 1),
('RENT_CLOSE', 'Rentas', 'Finalizar y calcular cobro de renta', 1),
('POS_SALE', 'Ventas', 'Registrar venta de productos de dulcería y cobros', 1),
('PRICE_UPDATE', 'Administración', 'Modificar precios de tarifas o productos', 1),
('AUDIT_VIEW', 'Seguridad', 'Consultar bitácora de eventos y accesos', 1),
('MAINT_MANAGE', 'Soporte', 'Registrar mantenimiento y reportes de daños a periféricos', 1);

-- 3. Asignación Rol - Permisos (12 registros)
INSERT INTO dbo.tbl_rol_permisos (id_rol, id_permiso, fecha_asignacion, id_usuario_crea) VALUES
(1, 1, '2026-01-01 08:00:00', 1),
(1, 2, '2026-01-01 08:00:00', 1),
(1, 3, '2026-01-01 08:00:00', 1),
(1, 4, '2026-01-01 08:00:00', 1),
(1, 5, '2026-01-01 08:00:00', 1),
(1, 6, '2026-01-01 08:00:00', 1),
(2, 1, '2026-01-01 08:00:00', 1),
(2, 2, '2026-01-01 08:00:00', 1),
(2, 3, '2026-01-01 08:00:00', 1),
(3, 6, '2026-01-01 08:00:00', 1),
(4, 1, '2026-01-01 08:00:00', 1),
(5, 5, '2026-01-01 08:00:00', 1);

-- 4. Cuentas de Empleados (5 registros - Hashes PBKDF2-SHA512 reales + Salt CSPRNG)
-- Contraseñas:
--   1) admin_lore          -> ADMINMAOMAO
--   2) cajera_jimena       -> CAJAMAOMAO
--   3) tecnico_sergio      -> TECNICOMAOMAO
--   4) supervisor_carolina -> SUPERVISORMAOMAO
--   5) auditor_marco       -> AUDITORMAOMAO
INSERT INTO dbo.tbl_usuarios_empleados (id_rol, nombre_usuario, nombre_completo, correo_institucional, password_hash, password_salt, es_activo, ultimo_login, fecha_creacion, id_usuario_crea) VALUES
(1, 'admin_lore', 'Lorena Cervantes', 'lorena.cervantes@maomaoplay.mx', '99f3f8dedfbe714c5edcb27ffd3ce587a0d4daac3a202d9ad4514abdf786c1f03824a050a12709a31e7c03a5c65a039bfe0f731103af321586bf1f4b74fa4b4f', '0141544755ea7809ff92cb41d1d70ed71bfe3204fc5bb78776f2931be85102a7', 1, NULL, '2026-01-01 08:00:00', 1),
(2, 'cajera_jimena', 'Jimena Sánchez', 'jimena.sanchez@maomaoplay.mx', '68e311911ef1e1645dd7b7f8f48c0809420f8fe8717c3765a5fc281347f44c353c740442780145ec0fd51cd79f0cea38352dcca20ed43cb774b70c71b4b09c19', '0fed970ad0b7a48d1b754877dc1e88352e5cc8d930f6be8ae11107ddbab3bf90', 1, NULL, '2026-01-05 09:00:00', 1),
(3, 'tecnico_sergio', 'Sergio Flores', 'sergio.flores@maomaoplay.mx', '83af06e8d03c413cd4c7087cb680e491a68e8ccf87ea772afa93600afb3fcb389cec4d9d2e4e246e7d5d3ea13956d8294ad5904b0ad73f4ac749be145a23aaaf', 'df7581b921648a7b070254d85b9bde56086ff5e0f681b2deded85b7e5af2ca9b', 1, NULL, '2026-01-10 10:00:00', 1),
(4, 'supervisor_carolina', 'Carolina Sustaita', 'carolina.sustaita@maomaoplay.mx', 'c1e77963aab87eb7feceb909d50476633a3f71caa68d6a9ce3807efd6dc5d01a69f33651cf461bc83447a0240c4ee6c9156aeb4fc118b629eaf24954e3f8f9a4', '21dc70a726ca71c53d5315ff8f2866c74467c94a9748a4e515f7f4dbc8b81d12', 1, NULL, '2026-01-12 11:00:00', 1),
(5, 'auditor_marco', 'Marco Antonio Vega', 'marco.vega@maomaoplay.mx', '7b4e1910e8fbeda27daca2b64bc42d019bb3501cf7097d24326594dfdfe413f2340d3a768da83382e40776e5650e33e3fd20085e3feac1e6ae555ba2e8d4f142', '7f79ea450e351ac77f97ae422e6e5298074dadc5d518f4e2cdef84dcc5e9fc7d', 1, NULL, '2026-01-15 12:00:00', 1);

-- 5. Catálogo de Tipos de Equipo (5 registros)
INSERT INTO dbo.tbl_cat_tipos_equipo (nombre_tipo, descripcion, id_usuario_crea) VALUES
('PC Gamer Elite', 'Computadora de escritorio con pantalla de 240Hz y GPU RTX 4070', 1),
('PC Gamer Standard', 'Computadora para eSports competitivos (Valorant, LoL, Fortnite) con RTX 3060', 1),
('Consola Xbox Series X', 'Consola 4K para 2 a 4 jugadores con pantalla UHD de 55 pulgadas', 1),
('Consola PlayStation 5', 'Consola 4K con mandos DualSense y pantalla UHD de 55 pulgadas', 1),
('Simulador de Carreras', 'Cabina con volante Force Feedback y pedales metálicos', 1);

-- 6. Catálogo de Estatus de Equipo (5 registros)
INSERT INTO dbo.tbl_cat_estatus_equipo (nombre_estatus, permite_renta, id_usuario_crea) VALUES
('Disponible', 1, 1),
('Ocupado', 0, 1),
('En Limpieza', 0, 1),
('En Mantenimiento', 0, 1),
('Fuera de Servicio', 0, 1);

-- 7. Catálogo de Categorías de Videojuego (5 registros)
INSERT INTO dbo.tbl_cat_categorias_juego (nombre_categoria, descripcion, id_usuario_crea) VALUES
('Shooter / Disparos', 'Juegos de disparos tácticos en primera y tercera persona', 1),
('Deportes y Carreras', 'Fútbol, básquetbol y simuladores de automovilismo', 1),
('Battle Royale', 'Juegos de supervivencia competitiva masiva en línea', 1),
('MOBA / Estrategia', 'Estrategia multijugador en arena de combate 5v5', 1),
('Aventura y Peleas', 'Juegos cooperativos o de combate 1 contra 1', 1);

-- 8. Catálogo de Estatus de Renta (5 registros)
INSERT INTO dbo.tbl_cat_estatus_renta (nombre_estatus, id_usuario_crea) VALUES
('Activa (Jugando)', 1),
('Pausada', 1),
('Finalizada con Éxito', 1),
('Cancelada por Cliente', 1),
('Suspendida por Infracción', 1);

-- 9. Catálogo de Métodos de Pago (5 registros)
INSERT INTO dbo.tbl_cat_metodos_pago (nombre_metodo, requiere_referencia, id_usuario_crea) VALUES
('Efectivo en Mostrador', 0, 1),
('Tarjeta de Débito', 1, 1),
('Tarjeta de Crédito', 1, 1),
('Transferencia SPEI', 1, 1),
('Puntos Maomao Play', 0, 1);

-- 10. Tarifas de Tiempo (5 registros)
INSERT INTO dbo.tbl_tarifas_tiempo (nombre_tarifa, minutos_duracion, precio, es_activo, id_usuario_crea) VALUES
('Pase Rápido 30 Minutos', 30, 20.00, 1, 1),
('Hora Standard 60 Minutos', 60, 35.00, 1, 1),
('Combo Gamer 120 Minutos', 120, 60.00, 1, 1),
('Pase Tarde 180 Minutos', 180, 85.00, 1, 1),
('Amanecida Nocturna 360 Min', 360, 150.00, 1, 1);

-- 11. Equipos Físicos (16 registros)
INSERT INTO dbo.tbl_equipos (codigo_equipo, nombre_equipo, id_tipo_equipo, id_estatus_equipo, direccion_ip, direccion_mac, especificaciones, fecha_adquisicion, id_usuario_crea) VALUES
('PC-01', 'Estación Dragón 01', 1, 1, '192.168.10.11', '00:1A:2B:3C:4D:01', 'Intel Core i7 13700K, RTX 4070 12GB, 32GB RAM DDR5, Monitor 240Hz', '2026-01-15', 1),
('PC-02', 'Estación Dragón 02', 1, 1, '192.168.10.12', '00:1A:2B:3C:4D:02', 'Intel Core i7 13700K, RTX 4070 12GB, 32GB RAM DDR5, Monitor 240Hz', '2026-01-15', 1),
('PC-03', 'Estación Dragón 03', 1, 1, '192.168.10.13', '00:1A:2B:3C:4D:03', 'Intel Core i7 13700K, RTX 4070 12GB, 32GB RAM DDR5, Monitor 240Hz', '2026-01-15', 1),
('PC-04', 'Estación Dragón 04', 1, 1, '192.168.10.14', '00:1A:2B:3C:4D:04', 'Intel Core i7 13700K, RTX 4070 12GB, 32GB RAM DDR5, Monitor 240Hz', '2026-01-15', 1),
('PC-05', 'Estación Dragón 05', 1, 1, '192.168.10.15', '00:1A:2B:3C:4D:05', 'Intel Core i7 13700K, RTX 4070 12GB, 32GB RAM DDR5, Monitor 240Hz', '2026-01-15', 1),
('PC-06', 'Estación Dragón 06', 1, 1, '192.168.10.16', '00:1A:2B:3C:4D:06', 'Intel Core i7 13700K, RTX 4070 12GB, 32GB RAM DDR5, Monitor 240Hz', '2026-01-15', 1),
('PC-07', 'Estación Fénix 07', 2, 1, '192.168.10.17', '00:1A:2B:3C:4D:07', 'AMD Ryzen 5 5600X, RTX 3060 12GB, 16GB RAM DDR4, Monitor 165Hz', '2026-02-10', 1),
('PC-08', 'Estación Fénix 08', 2, 1, '192.168.10.18', '00:1A:2B:3C:4D:08', 'AMD Ryzen 5 5600X, RTX 3060 12GB, 16GB RAM DDR4, Monitor 165Hz', '2026-02-10', 1),
('PC-09', 'Estación Fénix 09', 2, 1, '192.168.10.19', '00:1A:2B:3C:4D:09', 'AMD Ryzen 5 5600X, RTX 3060 12GB, 16GB RAM DDR4, Monitor 165Hz', '2026-02-10', 1),
('PC-10', 'Estación Fénix 10', 2, 1, '192.168.10.20', '00:1A:2B:3C:4D:0A', 'AMD Ryzen 5 5600X, RTX 3060 12GB, 16GB RAM DDR4, Monitor 165Hz', '2026-02-10', 1),
('PC-11', 'Estación Fénix 11', 2, 1, '192.168.10.21', '00:1A:2B:3C:4D:0B', 'AMD Ryzen 5 5600X, RTX 3060 12GB, 16GB RAM DDR4, Monitor 165Hz', '2026-02-10', 1),
('PC-12', 'Estación Fénix 12', 2, 1, '192.168.10.22', '00:1A:2B:3C:4D:0C', 'AMD Ryzen 5 5600X, RTX 3060 12GB, 16GB RAM DDR4, Monitor 165Hz', '2026-02-10', 1),
('XBOX-01', 'Sala Xbox Verde 01', 3, 1, '192.168.10.31', '00:1A:2B:3C:4D:21', 'Xbox Series X 1TB + 4 Controles Inalámbricos + TV 55" 4K', '2026-03-01', 1),
('XBOX-02', 'Sala Xbox Verde 02', 3, 1, '192.168.10.32', '00:1A:2B:3C:4D:22', 'Xbox Series X 1TB + 4 Controles Inalámbricos + TV 55" 4K', '2026-03-01', 1),
('PS5-01', 'Sala PlayStation Azul 01', 4, 1, '192.168.10.41', '00:1A:2B:3C:4D:31', 'PlayStation 5 1TB + 4 Mandos DualSense + TV 55" 4K', '2026-03-01', 1),
('PS5-02', 'Sala PlayStation Azul 02', 4, 1, '192.168.10.42', '00:1A:2B:3C:4D:32', 'PlayStation 5 1TB + 4 Mandos DualSense + TV 55" 4K', '2026-03-01', 1);

-- 12. Videojuegos (6 registros)
INSERT INTO dbo.tbl_juegos (titulo, id_categoria_juego, clasificacion_edad, max_jugadores, desarrollador, es_activo, id_usuario_crea) VALUES
('Valorant', 1, 'T', 5, 'Riot Games', 1, 1),
('EA Sports FC 24', 2, 'E', 4, 'Electronic Arts', 1, 1),
('Fortnite', 3, 'T', 4, 'Epic Games', 1, 1),
('League of Legends', 4, 'T', 5, 'Riot Games', 1, 1),
('Tekken 8', 5, 'T', 2, 'Bandai Namco', 1, 1),
('Halo Infinite', 1, 'T', 4, 'Xbox Game Studios', 1, 1);

-- 13. Clientes (6 registros)
INSERT INTO dbo.tbl_clientes (gamertag, nombre_completo, telefono, correo_electronico, fecha_registro, horas_totales_jugadas, puntos_lealtad, acepto_aviso_privacidad, fecha_aceptacion_privacidad, id_usuario_crea) VALUES
('PUBLICO_GENERAL', 'Público en General (Venta Rápida Mostrador)', '0000000000', 'mostrador@maomaoplay.mx', '2026-01-01 09:00:00', 0.00, 0, 1, '2026-01-01 09:00:00', 1),
('ShadowKiller', 'Carlos Eduardo Mendoza Cruz', '5512345678', 'carlos.mendoza@email.com', '2026-02-15 14:20:00', 14.50, 140, 1, '2026-02-15 14:20:00', 1),
('PixelQueen', 'Ana Sofía Garza Morales', '5587654321', 'ana.garza@email.com', '2026-03-10 16:45:00', 22.00, 220, 1, '2026-03-10 16:45:00', 1),
('TurboGamer', 'Jorge Luis Vargas Rivas', '5523456789', 'jorge.vargas@email.com', '2026-04-05 11:30:00', 6.00, 60, 1, '2026-04-05 11:30:00', 1),
('LunaNova', 'Mariana Torres Peña', '5598765432', 'mariana.torres@email.com', '2026-05-12 18:10:00', 18.00, 180, 1, '2026-05-12 18:10:00', 1),
('AlexPro99', 'Alejandro Morales Nieto', '5543219876', 'alex.morales@email.com', '2026-06-20 13:00:00', 3.50, 35, 1, '2026-06-20 13:00:00', 1);

-- 14. Productos Snacks / Cafetería (15 registros)
INSERT INTO dbo.tbl_productos (codigo_barras, nombre_producto, precio_venta, costo_unitario, stock_actual, stock_minimo, es_activo, id_usuario_crea) VALUES
('75010001', 'Bebida Energética Monster 473ml', 45.00, 28.00, 36, 10, 1, 1),
('75010002', 'Papas Sabritas Clásicas 45g', 22.00, 14.50, 50, 12, 1, 1),
('75010003', 'Refresco Coca-Cola 600ml', 20.00, 13.00, 48, 15, 1, 1),
('75010004', 'Nachos con Queso Cheddar 150g', 25.00, 12.00, 30, 8, 1, 1),
('75010005', 'Agua Embotellada Ciel 600ml', 15.00, 7.50, 60, 15, 1, 1),
('75010006', 'Galletas Emperador Chocolate 109g', 24.00, 14.00, 40, 10, 1, 1),
('75010007', 'Café Americano Caliente 355ml', 28.00, 11.00, 40, 10, 1, 1),
('75010008', 'Frappé Moka Gamer 480ml', 48.00, 22.00, 25, 6, 1, 1),
('75010009', 'Té Helado Arizona Verde 680ml', 25.00, 14.00, 35, 10, 1, 1),
('75010010', 'Bebida Energética Red Bull 250ml', 42.00, 26.00, 30, 8, 1, 1),
('75010011', 'Pizza Personal Pepperoni 18cm', 55.00, 28.00, 20, 5, 1, 1),
('75010012', 'Baguette Jamón de Pavo y Queso', 45.00, 22.00, 18, 5, 1, 1),
('75010013', 'Hot Dog Jumbo con Tocino', 35.00, 16.00, 25, 6, 1, 1),
('75010014', 'Chocolate Snickers Regular 48g', 20.00, 11.50, 45, 12, 1, 1),
('75010015', 'Gomitas Panditas Ricolino 65g', 18.00, 9.50, 40, 10, 1, 1);

-- 15. Videojuegos Instalados por Equipo (10 registros)
INSERT INTO dbo.tbl_equipo_juegos (id_equipo, id_juego, fecha_instalacion, version_instalada, id_usuario_crea) VALUES
(1, 1, '2026-01-20', 'v8.04', 1),
(1, 3, '2026-01-20', 'v29.10', 1),
(2, 1, '2026-01-20', 'v8.04', 1),
(2, 4, '2026-01-20', 'v14.08', 1),
(3, 1, '2026-01-20', 'v8.04', 1),
(7, 4, '2026-02-15', 'v14.08', 1),
(13, 2, '2026-03-05', '2024.1.2', 1),
(14, 6, '2026-03-05', 'v1.5200', 1),
(15, 2, '2026-03-05', '2024.1.2', 1),
(16, 5, '2026-03-05', 'v1.03.01', 1);

-- 16. Rentas de Tiempo (5 registros)
INSERT INTO dbo.tbl_rentas_tiempo (folio_renta, id_equipo, id_cliente, id_tarifa, id_usuario_cajero, id_estatus_renta, fecha_hora_inicio, fecha_hora_fin, minutos_contratados, minutos_consumidos, monto_tiempo, id_usuario_crea) VALUES
('REN-2026-0001', 1, 2, 2, 2, 3, '2026-11-14 15:00:00', '2026-11-14 16:00:00', 60, 60, 35.00, 2),
('REN-2026-0002', 2, 3, 3, 2, 3, '2026-11-14 15:30:00', '2026-11-14 17:30:00', 120, 120, 60.00, 2),
('REN-2026-0003', 13, 4, 2, 2, 3, '2026-11-14 16:00:00', '2026-11-14 17:00:00', 60, 60, 35.00, 2),
('REN-2026-0004', 15, 5, 1, 2, 3, '2026-11-14 17:00:00', '2026-11-14 17:30:00', 30, 30, 20.00, 2),
('REN-2026-0005', 3, 6, 2, 1, 1, '2026-11-14 18:00:00', NULL, 60, 25, 35.00, 1);

-- 17. Mantenimiento a Equipos (5 registros)
INSERT INTO dbo.tbl_mantenimiento (id_equipo, id_usuario_tecnico, tipo_mantenimiento, descripcion_problema, acciones_realizadas, costo_reparacion, fecha_ingreso, fecha_entrega, id_usuario_crea) VALUES
(1, 3, 'Preventivo', 'Mantenimiento mensual rutinario PC-01', 'Limpieza profunda de ventiladores y cambio de pasta térmica Arctic MX-6', 150.00, '2026-11-01 09:00:00', '2026-11-01 11:30:00', 3),
(2, 3, 'Preventivo', 'Mantenimiento mensual rutinario PC-02', 'Sopleteado de fuente de poder y actualización de drivers NVIDIA RTX 4070', 100.00, '2026-11-02 09:00:00', '2026-11-02 11:00:00', 3),
(13, 3, 'Correctivo', 'Control Xbox 2 con drift en joystick izquierdo', 'Reemplazo de potenciómetro analógico ALPS en mando inalámbrico', 280.00, '2026-11-05 14:00:00', '2026-11-06 10:00:00', 3),
(7, 3, 'Preventivo', 'Revisión periódica de red y temperaturas PC-07', 'Diagnóstico SMART de unidad NVMe y verificación de enlace Gigabit', 50.00, '2026-11-08 10:00:00', '2026-11-08 11:00:00', 3),
(15, 3, 'Preventivo', 'Actualización de firmware de consola PS5-01', 'Instalación de parche de sistema y limpieza de puertos USB-C frontales', 80.00, '2026-11-10 12:00:00', '2026-11-10 13:00:00', 3);

-- 18. Reportes de Daños a Periféricos (5 registros)
INSERT INTO dbo.tbl_reportes_danos (id_equipo, id_cliente, id_usuario_reporta, periferico_afectado, descripcion_dano, monto_cobrado, fecha_reporte, es_pagado, id_usuario_crea) VALUES
(1, 2, 2, 'Cable Diadema HyperX', 'Tirón accidental del conector TRRS de 3.5mm', 120.00, '2026-11-11 17:00:00', 1, 2),
(13, 4, 2, 'Goma de palanca Control Xbox', 'Desprendimiento de cubierta de hule por uso rudo', 80.00, '2026-11-12 18:20:00', 1, 2),
(2, 3, 3, 'Tecla Barra Espaciadora', 'Switch mecánico trabado por caída de residuos de botana', 50.00, '2026-11-13 16:10:00', 1, 3),
(15, 5, 2, 'Carcasa Mando DualSense PS5', 'Rayón superficial en carcasa plástica sin daño funcional', 0.00, '2026-11-14 17:30:00', 1, 2),
(3, 6, 3, 'Cable USB Mouse Logitech', 'Atoramiento leve con base del monitor sin daño eléctrico', 0.00, '2026-11-14 18:15:00', 1, 3);

-- 19. Ventas de Mostrador (5 registros)
INSERT INTO dbo.tbl_ventas (folio_venta, id_cliente, id_usuario_cajero, id_renta, subtotal, total_descuento, total_neto, fecha_venta, id_usuario_crea) VALUES
('VTA-2026-0001', 2, 2, 1, 80.00, 0.00, 80.00, '2026-11-14 16:05:00', 2),
('VTA-2026-0002', 3, 2, 2, 106.00, 6.00, 100.00, '2026-11-14 17:35:00', 2),
('VTA-2026-0003', 4, 2, 3, 55.00, 0.00, 55.00, '2026-11-14 17:05:00', 2),
('VTA-2026-0004', 5, 2, 4, 45.00, 0.00, 45.00, '2026-11-14 17:35:00', 2),
('VTA-2026-0005', 1, 1, NULL, 60.00, 0.00, 60.00, '2026-11-14 18:05:00', 1);

-- 20. Detalle de Productos Vendidos (7 registros)
INSERT INTO dbo.tbl_detalle_venta (id_venta, id_producto, cantidad, precio_unitario, subtotal_linea, id_usuario_crea) VALUES
(1, 1, 1, 45.00, 45.00, 2),
(2, 2, 1, 22.00, 22.00, 2),
(2, 6, 1, 24.00, 24.00, 2),
(3, 3, 1, 20.00, 20.00, 2),
(4, 4, 1, 25.00, 25.00, 2),
(5, 1, 1, 45.00, 45.00, 1),
(5, 5, 1, 15.00, 15.00, 1);

-- 21. Pagos Realizados (6 registros)
INSERT INTO dbo.tbl_pagos (id_venta, id_metodo_pago, monto_pagado, cambio_entregado, numero_operacion_voucher, fecha_pago, id_usuario_crea) VALUES
(1, 1, 100.00, 20.00, NULL, '2026-11-14 16:05:30', 2),
(2, 1, 50.00, 0.00, NULL, '2026-11-14 17:35:15', 2),
(2, 2, 50.00, 0.00, 'AUTH-892147', '2026-11-14 17:35:45', 2),
(3, 1, 60.00, 5.00, NULL, '2026-11-14 17:05:20', 2),
(4, 3, 45.00, 0.00, 'AUTH-332158', '2026-11-14 17:35:30', 2),
(5, 4, 60.00, 0.00, 'SPEI-7712903', '2026-11-14 18:05:30', 1);

-- 22. Bitácora de Accesos y Seguridad (6 registros)
INSERT INTO dbo.tbl_bitacora_accesos (id_usuario, direccion_ip, tipo_evento, fecha_hora, detalles, id_usuario_crea) VALUES
(1, '127.0.0.1', 'LOGIN_EXITOSO', '2026-11-14 14:55:00', 'Autenticación PBKDF2-SHA512 exitosa de admin_lore (Lorena Cervantes)', 1),
(2, '127.0.0.1', 'LOGIN_FALLIDO', '2026-11-14 14:58:10', 'Intento fallido de contraseña (1/5) de cajera_jimena en mostrador', 1),
(2, '127.0.0.1', 'LOGIN_EXITOSO', '2026-11-14 14:58:45', 'Apertura de turno vespertino por cajera_jimena (Jimena Sánchez)', 1),
(3, '127.0.0.1', 'LOGIN_EXITOSO', '2026-11-14 15:00:12', 'Acceso de soporte técnico por tecnico_sergio (Sergio Flores)', 1),
(2, '127.0.0.1', 'CIERRE_CAJA', '2026-11-14 18:30:00', 'Corte de turno vespertino conciliado sin diferencias por cajera_jimena', 1),
(2, '127.0.0.1', 'LOGOUT', '2026-11-14 18:31:00', 'Cierre formal de sesión de usuario cajera_jimena', 1);
GO

-- ============================================================================
-- SECCIÓN 5: INTEGRIDAD REFERENCIAL DE AUDITORÍA (66 LLAVES FORÁNEAS - 3 POR TABLA)
-- ============================================================================

-- 1. tbl_cat_tipos_equipo
ALTER TABLE dbo.tbl_cat_tipos_equipo
    ADD CONSTRAINT FK_cat_tipos_eq_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_tipos_eq_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_tipos_eq_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 2. tbl_cat_estatus_equipo
ALTER TABLE dbo.tbl_cat_estatus_equipo
    ADD CONSTRAINT FK_cat_estatus_eq_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_estatus_eq_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_estatus_eq_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 3. tbl_cat_categorias_juego
ALTER TABLE dbo.tbl_cat_categorias_juego
    ADD CONSTRAINT FK_cat_cat_juego_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_cat_juego_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_cat_juego_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 4. tbl_cat_estatus_renta
ALTER TABLE dbo.tbl_cat_estatus_renta
    ADD CONSTRAINT FK_cat_estatus_renta_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_estatus_renta_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_estatus_renta_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 5. tbl_cat_metodos_pago
ALTER TABLE dbo.tbl_cat_metodos_pago
    ADD CONSTRAINT FK_cat_metodos_pago_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_metodos_pago_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_cat_metodos_pago_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 6. tbl_tarifas_tiempo
ALTER TABLE dbo.tbl_tarifas_tiempo
    ADD CONSTRAINT FK_tarifas_tiempo_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_tarifas_tiempo_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_tarifas_tiempo_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 7. tbl_equipos
ALTER TABLE dbo.tbl_equipos
    ADD CONSTRAINT FK_equipos_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_equipos_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_equipos_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 8. tbl_juegos
ALTER TABLE dbo.tbl_juegos
    ADD CONSTRAINT FK_juegos_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_juegos_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_juegos_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 9. tbl_clientes
ALTER TABLE dbo.tbl_clientes
    ADD CONSTRAINT FK_clientes_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_clientes_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_clientes_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 10. tbl_productos
ALTER TABLE dbo.tbl_productos
    ADD CONSTRAINT FK_productos_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_productos_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_productos_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 11. tbl_roles
ALTER TABLE dbo.tbl_roles
    ADD CONSTRAINT FK_roles_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_roles_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_roles_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 12. tbl_permisos
ALTER TABLE dbo.tbl_permisos
    ADD CONSTRAINT FK_permisos_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_permisos_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_permisos_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 13. tbl_rol_permisos
ALTER TABLE dbo.tbl_rol_permisos
    ADD CONSTRAINT FK_rol_permisos_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_rol_permisos_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_rol_permisos_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 14. tbl_usuarios_empleados
ALTER TABLE dbo.tbl_usuarios_empleados
    ADD CONSTRAINT FK_usuarios_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_usuarios_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_usuarios_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 15. tbl_equipo_juegos
ALTER TABLE dbo.tbl_equipo_juegos
    ADD CONSTRAINT FK_equipo_juegos_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_equipo_juegos_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_equipo_juegos_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 16. tbl_rentas_tiempo
ALTER TABLE dbo.tbl_rentas_tiempo
    ADD CONSTRAINT FK_rentas_tiempo_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_rentas_tiempo_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_rentas_tiempo_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 17. tbl_mantenimiento
ALTER TABLE dbo.tbl_mantenimiento
    ADD CONSTRAINT FK_mantenimiento_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_mantenimiento_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_mantenimiento_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 18. tbl_reportes_danos
ALTER TABLE dbo.tbl_reportes_danos
    ADD CONSTRAINT FK_reportes_danos_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_reportes_danos_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_reportes_danos_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 19. tbl_ventas
ALTER TABLE dbo.tbl_ventas
    ADD CONSTRAINT FK_ventas_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_ventas_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_ventas_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 20. tbl_detalle_venta
ALTER TABLE dbo.tbl_detalle_venta
    ADD CONSTRAINT FK_detalle_venta_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_detalle_venta_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_detalle_venta_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 21. tbl_pagos
ALTER TABLE dbo.tbl_pagos
    ADD CONSTRAINT FK_pagos_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_pagos_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_pagos_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- 22. tbl_bitacora_accesos
ALTER TABLE dbo.tbl_bitacora_accesos
    ADD CONSTRAINT FK_bitacora_crea FOREIGN KEY (id_usuario_crea) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_bitacora_modifica FOREIGN KEY (id_usuario_modifica) REFERENCES dbo.tbl_usuarios_empleados(id_usuario),
        CONSTRAINT FK_bitacora_elimina FOREIGN KEY (id_usuario_elimina) REFERENCES dbo.tbl_usuarios_empleados(id_usuario);
GO

-- ============================================================================
-- VERIFICACIÓN FINAL: CONTEO DE REGISTROS POR TABLA (22 TABLAS AUDITADAS)
-- ============================================================================
SELECT 'tbl_cat_tipos_equipo' AS tabla, COUNT(*) AS total_registros FROM dbo.tbl_cat_tipos_equipo UNION ALL
SELECT 'tbl_cat_estatus_equipo', COUNT(*) FROM dbo.tbl_cat_estatus_equipo UNION ALL
SELECT 'tbl_cat_categorias_juego', COUNT(*) FROM dbo.tbl_cat_categorias_juego UNION ALL
SELECT 'tbl_cat_estatus_renta', COUNT(*) FROM dbo.tbl_cat_estatus_renta UNION ALL
SELECT 'tbl_cat_metodos_pago', COUNT(*) FROM dbo.tbl_cat_metodos_pago UNION ALL
SELECT 'tbl_tarifas_tiempo', COUNT(*) FROM dbo.tbl_tarifas_tiempo UNION ALL
SELECT 'tbl_equipos', COUNT(*) FROM dbo.tbl_equipos UNION ALL
SELECT 'tbl_juegos', COUNT(*) FROM dbo.tbl_juegos UNION ALL
SELECT 'tbl_clientes', COUNT(*) FROM dbo.tbl_clientes UNION ALL
SELECT 'tbl_productos', COUNT(*) FROM dbo.tbl_productos UNION ALL
SELECT 'tbl_roles', COUNT(*) FROM dbo.tbl_roles UNION ALL
SELECT 'tbl_permisos', COUNT(*) FROM dbo.tbl_permisos UNION ALL
SELECT 'tbl_rol_permisos', COUNT(*) FROM dbo.tbl_rol_permisos UNION ALL
SELECT 'tbl_usuarios_empleados', COUNT(*) FROM dbo.tbl_usuarios_empleados UNION ALL
SELECT 'tbl_equipo_juegos', COUNT(*) FROM dbo.tbl_equipo_juegos UNION ALL
SELECT 'tbl_rentas_tiempo', COUNT(*) FROM dbo.tbl_rentas_tiempo UNION ALL
SELECT 'tbl_mantenimiento', COUNT(*) FROM dbo.tbl_mantenimiento UNION ALL
SELECT 'tbl_reportes_danos', COUNT(*) FROM dbo.tbl_reportes_danos UNION ALL
SELECT 'tbl_ventas', COUNT(*) FROM dbo.tbl_ventas UNION ALL
SELECT 'tbl_detalle_venta', COUNT(*) FROM dbo.tbl_detalle_venta UNION ALL
SELECT 'tbl_pagos', COUNT(*) FROM dbo.tbl_pagos UNION ALL
SELECT 'tbl_bitacora_accesos', COUNT(*) FROM dbo.tbl_bitacora_accesos;
GO
