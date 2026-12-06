# Modelo Entidad-Relación Extendido (E-R) - Maomao Play

**Asignatura:** Fundamentos de Base de Datos (AEF-1031)  
**Notación:** Modelo E-R Extendido de Peter Chen (Normativa Académica Oficial TecNM)  
**Estrategia de Auditoría:** Propuesta 1 — 22 Tablas Físicas Exactas con Atributos FK Explícitos y Convención de Integridad Transversal (66 Llaves Foráneas)  
**Fuente de Verdad Única:** [`maomao_postgresql_v2.sql`](file:///c:/Users/jimes/Downloads/proyecto_01/maomao_postgresql_v2.sql) y [`maomao_sqlserver_v2.sql`](file:///c:/Users/jimes/Downloads/proyecto_01/maomao_sqlserver_v2.sql)  
**Archivos del Diagrama:** [`diagrama_er.png`](file:///c:/Users/jimes/Downloads/proyecto_01/diagrama_er.png) | [`diagrama_er.svg`](file:///c:/Users/jimes/Downloads/proyecto_01/diagrama_er.svg)

![Diagrama Entidad-Relación Extendido - Maomao Play](diagrama_er.png)

---

## 1. Simbología Aplicada (Notación Peter Chen Extendida / TecNM)

| Símbolo Gráfico | Elemento Conceptual | Aplicación Exacta en Maomao Play (22 Tablas Físicas) |
|:---|:---|:---|
| **Rectángulo simple** | Entidad Fuerte (Maestra, Catálogo o Transaccional independiente) | `tbl_cat_tipos_equipo`, `tbl_cat_estatus_equipo`, `tbl_cat_categorias_juego`, `tbl_cat_estatus_renta`, `tbl_cat_metodos_pago`, `tbl_tarifas_tiempo`, `tbl_equipos`, `tbl_juegos`, `tbl_clientes`, `tbl_productos`, `tbl_roles`, `tbl_permisos`, `tbl_usuarios_empleados`, `tbl_rentas_tiempo`, `tbl_mantenimiento`, `tbl_ventas` (16 entidades fuertes) |
| **Rectángulo doble** | Entidad Débil (dependencia existencial, `ON DELETE CASCADE` o clave compuesta) | `tbl_equipo_juegos`, `tbl_reportes_danos`, `tbl_rol_permisos`, `tbl_detalle_venta`, `tbl_pagos`, `tbl_bitacora_accesos` (6 entidades débiles) |
| **Rombo simple** | Relación regular de negocio | *Clasifica*, *Estado_Eq*, *Categoriza*, *Asigna*, *Contrata*, *Aplica*, *Abre_Sesion*, *Estado_Ren*, *Recibe*, *Ejecuta*, *Causa*, *Reporta*, *Solicita*, *Cobra*, *Consolida* (opcional `(0,1)`), *Suministra*, *Usa_Metodo*, *Asigna_Rol* (18 relaciones simples) |
| **Rombo doble** | Relación identificadora (hacia entidad débil) | *Instala_Eq*, *Instala_Jg*, *Sufre*, *Contiene*, *Liquida*, *Otorga_Rol*, *Incluye_Perm*, *Registra* (8 relaciones identificadoras) |
| **Óvalo amarillo subrayado continuo** | Llave Primaria (PK) | Identificador único de cada una de las 16 entidades fuertes |
| **Óvalo celeste subrayado discontinuo** | Discriminador / Llave Parcial | Identificadores de las 6 entidades débiles (`id_reporte_dano`, `id_detalle_venta`, `id_pago`, `id_bitacora`, y llaves compuestas `(PK, FK)`) |
| **Óvalo azul con borde punteado `(FK)`** | Llave Foránea Operativa (FK de Negocio) | Todas las columnas `FK` operativas reflejadas explícitamente en su entidad |
| **Óvalo verde esmeralda punteado `(FK)`** | Llave Foránea de Auditoría (3 por Tabla = 66 FKs) | `id_usuario_crea (FK)`, `id_usuario_modifica (FK)`, `id_usuario_elimina (FK)` presentes en cada una de las 22 entidades |
| **Óvalo menta suave** | Atributo de Control de Auditoría (4 por Tabla) | `eliminado`, `fecha_creacion`, `fecha_modificacion`, `fecha_eliminacion` presentes en cada una de las 22 entidades |
| **Óvalo blanco** | Atributo Simple | Atributos descriptivos y transaccionales del dominio |
| **Óvalo verde** | Atributo Compuesto | `nombre_completo` en `tbl_clientes` (`nombre`, `apellido_paterno`, `apellido_materno`) |
| **Óvalo con borde discontinuo** | Atributo Derivado | `horas_totales_jugadas`, `minutos_consumidos`, `total_neto`, `subtotal_linea` |
| **Triángulo invertido (`ES`)** | Especialización / Generalización (`IS-A`) | Jerarquía de hardware `tbl_equipos` $\rightarrow$ (`PC_GAMER`, `CONSOLA`) |

---

## 2. Convención Formal de Integridad Referencial Transversal de Auditoría (66 Llaves Foráneas)

En apego estricto a los scripts de base de datos, **existen únicamente las 22 tablas físicas reales** (sin entidades abstractas adicionales). Cada una de las 22 entidades incorpora su bloque de **7 atributos de auditoría e inmutabilidad**:

1. **`id_usuario_crea (FK)`** (`INT NOT NULL`): Referencia obligatoria `(1,1)` a `(0,N)` hacia `tbl_usuarios_empleados(id_usuario)` mediante la relación conceptual **Crea**.
2. **`id_usuario_modifica (FK)`** (`INT NULL`): Referencia opcional `(0,1)` a `(0,N)` hacia `tbl_usuarios_empleados(id_usuario)` mediante la relación conceptual **Modifica**.
3. **`id_usuario_elimina (FK)`** (`INT NULL`): Referencia opcional `(0,1)` a `(0,N)` hacia `tbl_usuarios_empleados(id_usuario)` mediante la relación conceptual **Elimina** (baja lógica).
4. **`eliminado`** (`BOOLEAN` / `BIT NOT NULL DEFAULT FALSE/0`): Bandera de borrado lógico (*Soft Delete*).
5. **`fecha_creacion`** (`TIMESTAMP(0)` / `DATETIME2(0) NOT NULL DEFAULT NOW()`).
6. **`fecha_modificacion`** (`TIMESTAMP(0)` / `DATETIME2(0) NULL`).
7. **`fecha_eliminacion`** (`TIMESTAMP(0)` / `DATETIME2(0) NULL`).

### Matriz Completa de las 66 Restricciones `FOREIGN KEY` de Auditoría

| # | Tabla Física (Origen) | Autor | Constraint FK Creación `(1,1)` | Constraint FK Modificación `(0,1)` | Constraint FK Eliminación `(0,1)` | Tabla Destino |
|:---:|:---|:---:|:---|:---|:---|:---|
| **01** | `tbl_cat_tipos_equipo` | Est. A | `FK_cat_tipos_eq_crea` | `FK_cat_tipos_eq_modifica` | `FK_cat_tipos_eq_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **02** | `tbl_cat_estatus_equipo` | Est. A | `FK_cat_estatus_eq_crea` | `FK_cat_estatus_eq_modifica` | `FK_cat_estatus_eq_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **03** | `tbl_cat_categorias_juego` | Est. A | `FK_cat_cat_juego_crea` | `FK_cat_cat_juego_modifica` | `FK_cat_cat_juego_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **04** | `tbl_cat_estatus_renta` | Est. A | `FK_cat_estatus_renta_crea` | `FK_cat_estatus_renta_modifica` | `FK_cat_estatus_renta_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **05** | `tbl_tarifas_tiempo` | Est. A | `FK_tarifas_tiempo_crea` | `FK_tarifas_tiempo_modifica` | `FK_tarifas_tiempo_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **06** | `tbl_equipos` | Est. A | `FK_equipos_crea` | `FK_equipos_modifica` | `FK_equipos_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **07** | `tbl_juegos` | Est. A | `FK_juegos_crea` | `FK_juegos_modifica` | `FK_juegos_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **08** | `tbl_equipo_juegos` | Est. A | `FK_equipo_juegos_crea` | `FK_equipo_juegos_modifica` | `FK_equipo_juegos_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **09** | `tbl_rentas_tiempo` | Est. A | `FK_rentas_tiempo_crea` | `FK_rentas_tiempo_modifica` | `FK_rentas_tiempo_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **10** | `tbl_mantenimiento` | Est. A | `FK_mantenimiento_crea` | `FK_mantenimiento_modifica` | `FK_mantenimiento_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **11** | `tbl_reportes_danos` | Est. A | `FK_reportes_danos_crea` | `FK_reportes_danos_modifica` | `FK_reportes_danos_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **12** | `tbl_cat_metodos_pago` | Est. B | `FK_cat_metodos_pago_crea` | `FK_cat_metodos_pago_modifica` | `FK_cat_metodos_pago_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **13** | `tbl_clientes` | Est. B | `FK_clientes_crea` | `FK_clientes_modifica` | `FK_clientes_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **14** | `tbl_productos` | Est. B | `FK_productos_crea` | `FK_productos_modifica` | `FK_productos_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **15** | `tbl_roles` | Est. B | `FK_roles_crea` | `FK_roles_modifica` | `FK_roles_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **16** | `tbl_permisos` | Est. B | `FK_permisos_crea` | `FK_permisos_modifica` | `FK_permisos_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **17** | `tbl_rol_permisos` | Est. B | `FK_rol_permisos_crea` | `FK_rol_permisos_modifica` | `FK_rol_permisos_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **18** | `tbl_usuarios_empleados` | Est. B | `FK_usuarios_crea` | `FK_usuarios_modifica` | `FK_usuarios_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **19** | `tbl_ventas` | Est. B | `FK_ventas_crea` | `FK_ventas_modifica` | `FK_ventas_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **20** | `tbl_detalle_venta` | Est. B | `FK_detalle_venta_crea` | `FK_detalle_venta_modifica` | `FK_detalle_venta_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **21** | `tbl_pagos` | Est. B | `FK_pagos_crea` | `FK_pagos_modifica` | `FK_pagos_elimina` | `tbl_usuarios_empleados(id_usuario)` |
| **22** | `tbl_bitacora_accesos` | Est. B | `FK_bitacora_crea` | `FK_bitacora_modifica` | `FK_bitacora_elimina` | `tbl_usuarios_empleados(id_usuario)` |

---

## 3. Matriz de las 26 Relaciones Operativas de Negocio

| # | Entidad Padre / Origen | Card. Origen | Rombo (Relación) | Tipo Rombo | Card. Destino | Entidad Destino / Hija | Restricción SQL (FK Operativa) |
|:---:|:---|:---:|:---:|:---:|:---:|:---|:---|
| **01** | `tbl_cat_tipos_equipo` | `(0,N)` | *Clasifica* | Simple | `(1,1)` | `tbl_equipos` | `FK_equipos_tipo` (`NOT NULL`) |
| **02** | `tbl_cat_estatus_equipo` | `(0,N)` | *Estado_Eq* | Simple | `(1,1)` | `tbl_equipos` | `FK_equipos_estatus` (`NOT NULL`) |
| **03** | `tbl_cat_categorias_juego` | `(0,N)` | *Categoriza* | Simple | `(1,1)` | `tbl_juegos` | `FK_juegos_categoria` (`NOT NULL`) |
| **04** | `tbl_equipos` | `(0,N)` | *Instala_Eq* | Doble (Id.) | `(1,1)` | `tbl_equipo_juegos` | `FK_equipo_juegos_equipo` (`NOT NULL`, `CASCADE`) |
| **05** | `tbl_juegos` | `(0,N)` | *Instala_Jg* | Doble (Id.) | `(1,1)` | `tbl_equipo_juegos` | `FK_equipo_juegos_juego` (`NOT NULL`, `CASCADE`) |
| **06** | `tbl_equipos` | `(0,N)` | *Asigna* | Simple | `(1,1)` | `tbl_rentas_tiempo` | `FK_rentas_equipo` (`NOT NULL`) |
| **07** | `tbl_clientes` | `(0,N)` | *Contrata* | Simple | `(1,1)` | `tbl_rentas_tiempo` | `FK_rentas_cliente` (`NOT NULL`) |
| **08** | `tbl_tarifas_tiempo` | `(0,N)` | *Aplica* | Simple | `(1,1)` | `tbl_rentas_tiempo` | `FK_rentas_tarifa` (`NOT NULL`) |
| **09** | `tbl_usuarios_empleados` | `(0,N)` | *Abre_Sesion* | Simple | `(1,1)` | `tbl_rentas_tiempo` | `FK_rentas_usuario` (`NOT NULL`) |
| **10** | `tbl_cat_estatus_renta` | `(0,N)` | *Estado_Ren* | Simple | `(1,1)` | `tbl_rentas_tiempo` | `FK_rentas_estatus` (`NOT NULL`) |
| **11** | `tbl_equipos` | `(0,N)` | *Recibe* | Simple | `(1,1)` | `tbl_mantenimiento` | `FK_mantenimiento_equipo` (`NOT NULL`) |
| **12** | `tbl_usuarios_empleados` | `(0,N)` | *Ejecuta* | Simple | `(1,1)` | `tbl_mantenimiento` | `FK_mantenimiento_tecnico` (`NOT NULL`) |
| **13** | `tbl_equipos` | `(0,N)` | *Sufre* | Doble (Id.) | `(1,1)` | `tbl_reportes_danos` | `FK_danos_equipo` (`NOT NULL`) |
| **14** | `tbl_clientes` | `(0,N)` | *Causa* | Simple | `(1,1)` | `tbl_reportes_danos` | `FK_danos_cliente` (`NOT NULL`) |
| **15** | `tbl_usuarios_empleados` | `(0,N)` | *Reporta* | Simple | `(1,1)` | `tbl_reportes_danos` | `FK_danos_usuario` (`NOT NULL`) |
| **16** | `tbl_clientes` | `(0,N)` | *Solicita* | Simple | `(1,1)` | `tbl_ventas` | `FK_ventas_cliente` (`NOT NULL`) |
| **17** | `tbl_usuarios_empleados` | `(0,N)` | *Cobra* | Simple | `(1,1)` | `tbl_ventas` | `FK_ventas_usuario` (`NOT NULL`) |
| **18** | `tbl_rentas_tiempo` | `(0,1)` | *Consolida* | Simple | `(0,1)` | `tbl_ventas` | `FK_ventas_renta` (`id_renta NULL` opcional) |
| **19** | `tbl_ventas` | `(0,N)` | *Contiene* | Doble (Id.) | `(1,1)` | `tbl_detalle_venta` | `FK_detalle_venta_venta` (`NOT NULL`, `CASCADE`) |
| **20** | `tbl_productos` | `(0,N)` | *Suministra* | Simple | `(1,1)` | `tbl_detalle_venta` | `FK_detalle_venta_producto` (`NOT NULL`) |
| **21** | `tbl_ventas` | `(1,N)` | *Liquida* | Doble (Id.) | `(1,1)` | `tbl_pagos` | `FK_pagos_venta` (`NOT NULL`, `CASCADE`) |
| **22** | `tbl_cat_metodos_pago` | `(0,N)` | *Usa_Metodo* | Simple | `(1,1)` | `tbl_pagos` | `FK_pagos_metodo` (`NOT NULL`) |
| **23** | `tbl_roles` | `(0,N)` | *Asigna_Rol* | Simple | `(1,1)` | `tbl_usuarios_empleados` | `FK_usuarios_rol` (`NOT NULL`) |
| **24** | `tbl_roles` | `(1,N)` | *Otorga_Rol* | Doble (Id.) | `(1,1)` | `tbl_rol_permisos` | `FK_rol_permisos_rol` (`NOT NULL`, `CASCADE`) |
| **25** | `tbl_permisos` | `(0,N)` | *Incluye_Perm* | Doble (Id.) | `(1,1)` | `tbl_rol_permisos` | `FK_rol_permisos_permiso` (`NOT NULL`, `CASCADE`) |
| **26** | `tbl_usuarios_empleados` | `(0,N)` | *Registra* | Doble (Id.) | `(1,1)` | `tbl_bitacora_accesos` | `FK_bitacora_usuario` (`NOT NULL`) |
