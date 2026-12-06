# CAPÍTULO II: ANÁLISIS Y MODELADO DEL SISTEMA DE INFORMACIÓN (AMSI)
**Proyecto Integrador "Maomao Play" — Gaming Center & Esports Lounge**  
**Asignatura:** Análisis y Modelado de Sistemas de Información (IFE-1005) | **Notación:** UML 2.5

Este capítulo describe la estructura funcional y técnica del software proyectado para **Maomao Play**, caso de estudio conceptual de un centro de entretenimiento digital (*Gaming Center & Esports Lounge*). Aquí se definen las capacidades operativas del sistema (requerimientos funcionales), los estándares de seguridad, portabilidad y calidad implementados en **.NET 10 (ASP.NET Core MVC + Entity Framework Core)** (requerimientos no funcionales), así como los diagramas UML y especificaciones de casos de uso alineados con la arquitectura real del proyecto.

> **Alcance del modelo de datos (22 tablas del sistema):**  
> El sistema opera sobre 22 tablas interconectadas en BCNF: `tbl_cat_tipos_equipo`, `tbl_cat_estatus_equipo`, `tbl_cat_categorias_juego`, `tbl_cat_estatus_renta`, `tbl_tarifas_tiempo`, `tbl_equipos`, `tbl_juegos`, `tbl_equipo_juegos`, `tbl_rentas_tiempo`, `tbl_mantenimiento`, `tbl_reportes_danos`, `tbl_cat_metodos_pago`, `tbl_clientes`, `tbl_productos`, `tbl_roles`, `tbl_permisos`, `tbl_rol_permisos`, `tbl_usuarios_empleados`, `tbl_ventas`, `tbl_detalle_venta`, `tbl_pagos` y `tbl_bitacora_accesos`.

---

## 2.1 Catálogo formal de Requerimientos Funcionales y No Funcionales

Esta sección reúne la lista oficial de capacidades del sistema. Se divide en lo que la aplicación web realiza para la operación diaria del centro de videojuegos (requerimientos funcionales) y en los criterios técnicos de seguridad, rendimiento y portabilidad Multi-SGBD (requerimientos no funcionales).

### 2.1.1 Requerimientos Funcionales (RF)

| ID | Nombre del Requerimiento | Descripción Sencilla y Directa | Tablas Asociadas | Prioridad |
|:---:|:---|:---|:---|:---:|
| **RF-01** | Autenticación criptográfica dual | Valida usuario y contraseña mediante `ServicioCriptografico` en tiempo constante: **PBKDF2-HMAC-SHA512** (100,000 iteraciones + *salt* CSPRNG) para cuentas semilla SQL y **BCrypt** (costo 12) para altas y cambios en la aplicación web. Jamás guarda ni transmite contraseñas en texto claro. | `tbl_usuarios_empleados` | Crítica |
| **RF-02** | Registro de bitácora de accesos | Registra automáticamente cada evento de seguridad (`LOGIN_EXITOSO`, `LOGIN_FALLIDO`, `LOGOUT`, `CUENTA_BLOQUEADA`, `ACCESO_DENEGADO`, `CIERRE_CAJA`) indicando fecha, hora, usuario e IP. | `tbl_bitacora_accesos`, `tbl_usuarios_empleados` | Crítica |
| **RF-03** | Defensa contra fuerza bruta y enumeración | Evalúa un `HashFalso` precomputado cuando el usuario no existe (tiempo constante) y aplica una pausa temporal progresiva (HTTP 429, de 5 a 60 min) al alcanzar 5 intentos fallidos consecutivos, registrando `CUENTA_BLOQUEADA`. | `tbl_usuarios_empleados`, `tbl_bitacora_accesos` | Alta |
| **RF-04** | Control de sesión | Emite una cookie segura (`HttpOnly`, `SameSite=Strict`) con expiración deslizante de 15 minutos, actualiza `ultimo_login` y registra el cierre formal (`LOGOUT`) al salir. | `tbl_usuarios_empleados`, `tbl_bitacora_accesos` | Crítica |
| **RF-05** | Gestión de usuarios empleados | Permite al Administrador dar de alta, editar o desactivar (`es_activo`) cuentas de empleados, generando el hash BCrypt (`WorkFactor = 12`) y asignando su rol. | `tbl_usuarios_empleados`, `tbl_roles` | Crítica |
| **RF-06** | Gestión de roles | Permite administrar los puestos de trabajo del centro de videojuegos (Administrador General, Cajero de Mostrador, Técnico de Soporte, Supervisor de Torneos, Auditor Contable). | `tbl_roles` | Alta |
| **RF-07** | Gestión de permisos | Mantiene el catálogo de permisos atómicos del sistema (`RENT_OPEN`, `RENT_CLOSE`, `POS_SALE`, `PRICE_UPDATE`, `AUDIT_VIEW`, `MAINT_MANAGE`). | `tbl_permisos` | Alta |
| **RF-08** | Asignación de permisos a roles (RBAC) | Permite al Administrador vincular qué permisos exactos corresponden a cada rol mediante el modelo **RBAC**. | `tbl_rol_permisos`, `tbl_roles`, `tbl_permisos` | Crítica |
| **RF-09** | Autorización por permiso y rol | Antes de ejecutar rutas protegidas, los filtros `[RequierePermiso]` y `[SoloAdministradorGeneral]` validan los *claims* RBAC; si faltan, devuelven HTTP `403 Forbidden` y registran `ACCESO_DENEGADO` en bitácora. | `tbl_usuarios_empleados`, `tbl_rol_permisos`, `tbl_permisos`, `tbl_bitacora_accesos` | Crítica |
| **RF-10** | Gestión de catálogos paramétricos | Permite al Administrador actualizar las 5 listas paramétricas del negocio: tipos y estados de equipos, categorías de videojuegos, estados de renta y métodos de pago. | `tbl_cat_tipos_equipo`, `tbl_cat_estatus_equipo`, `tbl_cat_categorias_juego`, `tbl_cat_estatus_renta`, `tbl_cat_metodos_pago` | Media |
| **RF-11** | Inventario de PCs y consolas | Controla el registro de cada estación (12 PCs Gamer y 4 consolas) con código, especificaciones, **dirección IP fija** (plan VLSM) y **dirección MAC** (para *Port Security* en switch). | `tbl_equipos`, `tbl_cat_tipos_equipo`, `tbl_cat_estatus_equipo` | Alta |
| **RF-12** | Cambio de estatus de equipo | Actualiza si una estación está *Disponible*, *Ocupada*, *En Limpieza*, *En Mantenimiento* o *Fuera de Servicio* conforme a la operación. | `tbl_equipos`, `tbl_cat_estatus_equipo` | Alta |
| **RF-13** | Catálogo de videojuegos | Permite administrar los títulos disponibles, su categoría, clasificación por edad, número máximo de jugadores y desarrollador. | `tbl_juegos`, `tbl_cat_categorias_juego` | Media |
| **RF-14** | Juegos instalados por estación | Registra y muestra qué títulos específicos y versiones tiene instalados cada PC o consola. | `tbl_equipo_juegos`, `tbl_equipos`, `tbl_juegos` | Media |
| **RF-15** | Configuración de tarifas horarias | Permite al Administrador crear y ajustar paquetes de tiempo (`minutos_duracion` y `precio`), validando restricciones positivas. | `tbl_tarifas_tiempo` | Alta |
| **RF-16** | Registro de clientes con consentimiento legal | Da de alta clientes con gamertag único, nombre, teléfono y correo, exigiendo la aceptación del Aviso de Privacidad (`acepto_aviso_privacidad`) conforme a la *LFPDPPP*. | `tbl_clientes` | Crítica |
| **RF-17** | Consulta y actualización de clientes | Permite buscar a un jugador por gamertag o nombre para actualizar sus datos de contacto. | `tbl_clientes` | Media |
| **RF-18** | Inicio de renta de tiempo | Asigna una estación libre a un cliente con la tarifa elegida, genera un folio único, registra la hora de inicio y cambia el equipo a "Ocupado". | `tbl_rentas_tiempo`, `tbl_equipos`, `tbl_clientes`, `tbl_tarifas_tiempo`, `tbl_usuarios_empleados`, `tbl_cat_estatus_renta`, `tbl_cat_estatus_equipo` | Crítica |
| **RF-19** | Pausa y reanudación de renta | Permite pausar el reloj si el cliente se ausenta brevemente y reanudarlo sin descontar minutos no jugados. | `tbl_rentas_tiempo`, `tbl_cat_estatus_renta` | Media |
| **RF-20** | Extensión de tiempo | Permite añadir minutos adicionales sobre una sesión activa sin cerrarla. | `tbl_rentas_tiempo`, `tbl_tarifas_tiempo` | Alta |
| **RF-21** | Cierre de renta | Finaliza la sesión, calcula los minutos consumidos, libera la estación y prepara el importe para cobro. | `tbl_rentas_tiempo`, `tbl_equipos`, `tbl_cat_estatus_renta`, `tbl_cat_estatus_equipo` | Crítica |
| **RF-22** | Tablero de estaciones en tiempo real | Muestra en la vista principal el estado de las PCs y consolas junto con los últimos eventos de bitácora y el motor SGBD activo. | `tbl_equipos`, `tbl_cat_estatus_equipo`, `tbl_rentas_tiempo` | Alta |
| **RF-23** | Gestión de productos de cafetería | Controla el catálogo de botanas y bebidas con código de barras, precio de venta, costo unitario y existencias. | `tbl_productos` | Alta |
| **RF-24** | Control de existencias de inventario | Descuenta del stock cada producto vendido, impide ventas sin inventario y alerta cuando alcanza `stock_minimo`. | `tbl_productos`, `tbl_detalle_venta` | Alta |
| **RF-25** | Venta unificada (tiempo + cafetería) | Integra en un solo ticket (`folio_venta`) el tiempo de juego y los consumos de cafetería, calculando subtotal, descuento y total neto. | `tbl_ventas`, `tbl_rentas_tiempo`, `tbl_clientes`, `tbl_usuarios_empleados` | Crítica |
| **RF-26** | Detalle de productos vendidos | Registra cada artículo incluido en el ticket con cantidad, precio unitario y subtotal de línea. | `tbl_detalle_venta`, `tbl_ventas`, `tbl_productos` | Crítica |
| **RF-27** | Liquidación de pago multi-método | Cobra la cuenta admitiendo pagos mixtos (efectivo, tarjeta de débito/crédito, SPEI o puntos), calculando el cambio y guardando el voucher. | `tbl_pagos`, `tbl_ventas`, `tbl_cat_metodos_pago` | Crítica |
| **RF-28** | Corte de turno de caja | Calcula el total cobrado por el cajero desglosado por método de pago y registra `CIERRE_CAJA` en la bitácora. | `tbl_ventas`, `tbl_pagos`, `tbl_cat_metodos_pago`, `tbl_bitacora_accesos` | Alta |
| **RF-29** | Mantenimiento preventivo y correctivo | Registra servicios técnicos en PCs y consolas (tipo, problema, acciones, técnico y costo), cambiando el estatus del equipo a "En Mantenimiento". | `tbl_mantenimiento`, `tbl_equipos`, `tbl_usuarios_empleados`, `tbl_cat_estatus_equipo` | Alta |
| **RF-30** | Reporte de daños a periféricos | Documenta daños causados a controles, diademas o teclados, indicando el cliente responsable, monto cobrado y estado de pago. | `tbl_reportes_danos`, `tbl_equipos`, `tbl_clientes`, `tbl_usuarios_empleados` | Alta |
| **RF-31** | Acumulación de horas y puntos de lealtad | Suma automáticamente las horas jugadas y puntos de recompensa en `tbl_clientes` al finalizar una renta. | `tbl_clientes`, `tbl_rentas_tiempo` | Media |
| **RF-32** | Reportes gerenciales de operación | Genera resúmenes de ingresos, utilización de equipos, productos más vendidos y consulta de auditoría. | `tbl_ventas`, `tbl_rentas_tiempo`, `tbl_detalle_venta`, `tbl_productos`, `tbl_equipos`, `tbl_bitacora_accesos` | Media |
| **RF-33** | Conmutación en caliente Multi-SGBD (*Hot Swap*) | Permite al Administrador General alternar en tiempo de ejecución entre **Microsoft SQL Server 2022** y **PostgreSQL** desde `/SoporteAdmin/HotSwap`, validando conectividad previa sin reiniciar el servidor web. | `tbl_usuarios_empleados` (y esquema completo de 22 tablas) | Alta |

---

### 2.1.2 Requerimientos No Funcionales (RNF)

| ID | Categoría | Explicación Técnica y Criterio de Aceptación Práctico |
|:---:|:---|:---|
| **RNF-01** | Ciberseguridad y contraseñas | **Cero contraseñas en texto claro:** Las claves en `tbl_usuarios_empleados` se almacenan mediante **PBKDF2-HMAC-SHA512** (100,000 iteraciones + *salt* CSPRNG de 32 bytes en semilla SQL) y **BCrypt** con factor de costo `12` en tiempo de ejecución. La verificación se realiza en tiempo constante (`FixedTimeEquals` / `BCrypt.Verify`) con protección anti-enumeración (`HashFalso`). |
| **RNF-02** | Seguridad en la conexión y sesión | El intercambio entre navegador y servidor opera bajo **TLS 1.2 o superior**. Las cookies de autenticación (`MaomaoPlay.Auth`) usan `HttpOnly`, `SameSite=Strict` y expiración deslizante de **15 minutos** de inactividad. |
| **RNF-03** | Calidad e integridad de la base de datos | Las **22 tablas** del sistema están interconectadas mediante llaves primarias y foráneas con integridad referencial activa (**0 % tablas huérfanas**) y normalizadas hasta **BCNF**. |
| **RNF-04** | Velocidad de respuesta | Las operaciones frecuentes en mostrador (asignar equipo, agregar consumo o cobrar ticket) responden en **menos de 800 milisegundos** en el 95 % de las transacciones. |
| **RNF-05** | Capacidad multiusuario (Concurrencia) | El sistema soporta al menos **25 operaciones concurrentes** bajo propiedades ACID, evitando asignaciones duplicadas sobre una misma estación. |
| **RNF-06** | Disponibilidad del servicio | Disponibilidad proyectada del **99.5 %** en horario operativo (10:00 a 23:00 hrs), respaldada por UPS en el SITE y copias de seguridad diarias. |
| **RNF-07** | Compatibilidad y cambio en caliente (*Hot Swap*) | La aplicación web (`MaomaoPlay.Web` en **.NET 10** + **EF Core**) opera indistintamente sobre **Microsoft SQL Server 2022** y **PostgreSQL**, permitiendo alternar el motor en tiempo de ejecución vía `DatabaseProviderState` y `/SoporteAdmin/HotSwap` sin reiniciar el servicio. |
| **RNF-08** | Seguridad de la red física y lógica | La red LAN se segmenta con **VLSM** (juegos, mostrador, cámaras, servidores e invitados) y los switches de acceso aplican **Port Security** para bloquear dispositivos no autorizados. |
| **RNF-09** | Auditoría y control de movimientos | Cada evento crítico (`LOGIN_EXITOSO`, `LOGIN_FALLIDO`, `LOGOUT`, `CUENTA_BLOQUEADA`, `ACCESO_DENEGADO`, `CIERRE_CAJA`) se registra de forma inmutable en `tbl_bitacora_accesos`. |
| **RNF-10** | Privacidad de datos personales | Los datos en `tbl_clientes` cumplen la *LFPDPPP*: aceptación obligatoria del Aviso de Privacidad (`acepto_aviso_privacidad`) y principio de mínimo privilegio por rol. |
| **RNF-11** | Facilidad de uso (Usabilidad) | El cajero puede iniciar una renta en **4 clics o menos** desde el tablero principal con interfaz clara y responsiva. |
| **RNF-12** | Mantenibilidad y verificación automatizada | Arquitectura MVC por capas (Modelos, Datos, Servicios, Controladores y Vistas) verificada mediante pruebas automatizadas en **xUnit** (`MaomaoPlay.Tests`, escenarios `PF-01` a `PF-05`). |

---

## 2.2 Diagramas de casos de uso y especificaciones tabulares expandidas

Esta sección modela cómo interactúan los actores proyectados con el sistema `MaomaoPlay.Web` según su rol RBAC, incluyendo la actualización del diagrama general de casos de uso con el proceso de conmutación en caliente (*Hot Swap*).

### 2.2.1 Diagrama General de Casos de Uso

> **[ESPACIO RESERVADO PARA DIAGRAMA 2.1]**  
> *Insertar aquí la imagen del Diagrama General de Casos de Uso generada en PlantText/PlantUML.*

*Figura 2.1. Diagrama general de casos de uso del sistema integral Maomao Play actualizado con CU-14 (Hot Swap Multi-SGBD).*

#### Catálogo de casos de uso del sistema

| ID | Nombre del Caso de Uso | Puesto / Actor Principal | Tablas de la Base de Datos Utilizadas |
|:---:|:---|:---|:---|
| **CU-01** | Autenticación Criptográfica y Control de Sesión | Todos los empleados | `tbl_usuarios_empleados`, `tbl_roles`, `tbl_permisos`, `tbl_rol_permisos`, `tbl_bitacora_accesos` |
| **CU-02** | Administrar Usuarios, Roles y Permisos | Administrador General | `tbl_usuarios_empleados`, `tbl_roles`, `tbl_permisos`, `tbl_rol_permisos` |
| **CU-03** | Registrar y Gestionar Clientes (LFPDPPP) | Cajero de Mostrador | `tbl_clientes` |
| **CU-04** | Iniciar y Controlar Renta de Tiempo de Juego | Cajero de Mostrador | `tbl_rentas_tiempo`, `tbl_equipos`, `tbl_tarifas_tiempo`, `tbl_cat_estatus_renta`, `tbl_cat_estatus_equipo` |
| **CU-05** | Registrar Mantenimiento Técnico y Daños a Periféricos | Técnico de Soporte | `tbl_mantenimiento`, `tbl_reportes_danos`, `tbl_equipos` |
| **CU-06** | Administrar Equipos y Catálogo de Juegos | Administrador General | `tbl_equipos`, `tbl_cat_tipos_equipo`, `tbl_juegos`, `tbl_cat_categorias_juego`, `tbl_equipo_juegos` |
| **CU-07** | Realizar Cobro Unificado y Liquidación de Pago | Cajero de Mostrador | `tbl_ventas`, `tbl_detalle_venta`, `tbl_pagos`, `tbl_cat_metodos_pago` |
| **CU-08** | Agregar Consumo de Cafetería / Snack Bar | Cajero de Mostrador | `tbl_productos`, `tbl_detalle_venta` |
| **CU-09** | Administrar Tarifas y Catálogos | Administrador General | `tbl_tarifas_tiempo`, catálogos `tbl_cat_*` |
| **CU-10** | Administrar Productos de Cafetería | Administrador General | `tbl_productos` |
| **CU-11** | Consultar Bitácora de Accesos y Reportes | Administrador General / Auditor | `tbl_bitacora_accesos`, `tbl_ventas`, `tbl_rentas_tiempo` |
| **CU-12** | Realizar Corte de Turno | Cajero de Mostrador | `tbl_ventas`, `tbl_pagos`, `tbl_bitacora_accesos` |
| **CU-13** | Consolidar Renta de Tiempo en Cuenta de Cobro | Paso interno (incluido en CU-07) | `tbl_rentas_tiempo`, `tbl_ventas` |
| **CU-14** | Conmutar SGBD en Caliente (*Hot Swap*) | Administrador General | `tbl_usuarios_empleados` (validación previa en SQL Server / PostgreSQL) |

---

### 2.2.2 Especificaciones tabulares expandidas de casos de uso

#### CU-01: Autenticación Criptográfica y Control de Sesión

| Campo | Detalle Operativo y Técnico |
|:---|:---|
| **Identificador y Nombre** | **CU-01 — Autenticación Criptográfica y Control de Sesión** |
| **Actores que participan** | Administrador General, Cajero de Mostrador, Técnico de Soporte, Supervisor de Torneos, Auditor Contable |
| **Descripción sencilla** | Permite al empleado autenticarse mediante `AuthController.Login`. El sistema valida la contraseña con `ServicioCriptografico` (PBKDF2-SHA512 o BCrypt), carga los *claims* RBAC y registra el evento en `tbl_bitacora_accesos`. |
| **Precondiciones** | 1. Cuenta existente en `tbl_usuarios_empleados` con `es_activo = 1` y `eliminado = 0`.<br>2. Rol asignado en `tbl_roles` con permisos en `tbl_rol_permisos`.<br>3. Comunicación sobre HTTPS/TLS. |
| **Poscondición de Éxito** | Se emite cookie `MaomaoPlay.Auth` (`HttpOnly`, `SameSite=Strict`, expiración deslizante de 15 min), se actualiza `ultimo_login` y se inserta `LOGIN_EXITOSO` en `tbl_bitacora_accesos`. |
| **Poscondición de Fallo** | Se deniega el acceso con mensaje neutro *"Credenciales inválidas"*; si hay 5 errores seguidos, se activa pausa progresiva (HTTP 429) y se registra `CUENTA_BLOQUEADA`. |
| **Flujo Principal** | 1. El empleado ingresa `username` y `password` en `/Auth/Login`.<br>2. `AuthController` verifica que la IP/usuario no se encuentre en pausa temporal por fuerza bruta.<br>3. Consulta `tbl_usuarios_empleados` incluyendo `Rol` y `RolPermisos`.<br>4. `ServicioCriptografico.VerificarPassword()` detecta el formato: si inicia con `$2` valida con **BCrypt** (costo 12); si es hash semilla de 128 chars hex valida con **PBKDF2-HMAC-SHA512** (100,000 iteraciones) y `FixedTimeEquals`.<br>5. Al validar con éxito, limpia el contador de fallos, actualiza `ultimo_login` y registra `LOGIN_EXITOSO` en `tbl_bitacora_accesos`.<br>6. Genera la identidad con *claims* de rol y permisos RBAC y emite la cookie `MaomaoPlay.Auth`.<br>7. Redirige al tablero operativo (`Home/Index`). |
| **Flujos Alternos** | **FA-01 Usuario inexistente o inactivo:** Ejecuta `EvaluarHashFalsoAntiEnumeracion()` en tiempo constante, incrementa contador y muestra *"Credenciales inválidas"*.<br>**FA-02 Contraseña incorrecta (1 a 4 intentos):** Registra `LOGIN_FALLIDO` en `tbl_bitacora_accesos` y muestra *"Credenciales inválidas"*.<br>**FA-03 Bloqueo temporal (5.º intento fallido):** Registra `CUENTA_BLOQUEADA` en `tbl_bitacora_accesos` y responde HTTP `429 Too Many Requests` con pausa progresiva (5 a 60 min).<br>**FA-04 Cierre de sesión (`/Auth/Logout`):** Registra `LOGOUT` en `tbl_bitacora_accesos` y destruye la cookie de sesión. |

*(Los casos de uso operativos **CU-04**, **CU-05** y **CU-07** conservan exactamente el mismo flujo funcional sobre `tbl_rentas_tiempo`, `tbl_mantenimiento`, `tbl_reportes_danos`, `tbl_ventas`, `tbl_detalle_venta` y `tbl_pagos`.)*

---

## 2.3 Especificación del flujo de autenticación segura y arquitectura de componentes

### 2.3.1 Diagrama de Secuencia de Autenticación Criptográfica (Actualizado)

> **[ESPACIO RESERVADO PARA DIAGRAMA 2.2]**  
> *Insertar aquí la imagen del Diagrama de Secuencia de Autenticación Criptográfica (`AuthController` + `ServicioCriptografico` PBKDF2-SHA512 / BCrypt + `HashFalso` + `tbl_bitacora_accesos`).*

*Figura 2.2. Diagrama de secuencia de autenticación criptográfica dual (PBKDF2-SHA512 / BCrypt), defensa anti-enumeración y control de sesión.*

---

### 2.3.2 Diagrama de Clases y Componentes de Seguridad / Multi-SGBD (Actualizado)

> **[ESPACIO RESERVADO PARA DIAGRAMA 2.3]**  
> *Insertar aquí la imagen del Diagrama de Clases de Seguridad y Multi-SGBD (`Program`, `DatabaseProviderState`, `MaomaoDbContext`, `ServicioCriptografico`, controladores y atributos RBAC).*

*Figura 2.3. Diagrama de clases de la capa de seguridad, control RBAC y conmutación Multi-SGBD en `MaomaoPlay.Web`.*

---

### 2.3.3 Diagrama de Despliegue Físico y Lógico (Actualizado a .NET 10 y xUnit)

> **[ESPACIO RESERVADO PARA DIAGRAMA 2.4]**  
> *Insertar aquí la imagen del Diagrama de Despliegue (`SRV-WEB-01` con ASP.NET Core MVC .NET 10, `SRV-DB-MSSQL` SQL Server 2022, `SRV-DB-PGSQL` PostgreSQL y `MaomaoPlay.Tests` xUnit).*

*Figura 2.4. Diagrama de despliegue del sistema Maomao Play con nodos web (.NET 10), servidores Multi-SGBD y suite xUnit.*

---

### 2.3.4 Tabla de Políticas de Control y Manejo de Errores

| Escenario / Evento | Condición Detectada | Acción del Software | Evento en `tbl_bitacora_accesos` |
|:---|:---|:---|:---|
| **Contraseña Incorrecta (1–4)** | El hash calculado no coincide con `password_hash`. | Muestra *"Credenciales inválidas"* e incrementa contador de intentos fallidos. | `LOGIN_FALLIDO` |
| **Fuerza Bruta (5+ Intentos)** | El contador acumulado alcanza **5 errores** para usuario + IP. | Activa pausa temporal progresiva (5 a 60 min) y responde HTTP `429`. | `CUENTA_BLOQUEADA` |
| **Usuario Inexistente** | El `nombre_usuario` no existe en `tbl_usuarios_empleados`. | Ejecuta `EvaluarHashFalsoAntiEnumeracion()` en tiempo constante y muestra *"Credenciales inválidas"*. | Log interno del servidor (sin ID en BD) |
| **Cuenta Inactiva** | El usuario existe con `es_activo = 0`. | Niega el acceso en tiempo constante. | `LOGIN_FALLIDO` / `ACCESO_DENEGADO` |
| **Acceso sin Permiso RBAC** | El usuario intenta acceder a una ruta sin el *claim* requerido. | Filtro `[RequierePermiso]` o `[SoloAdministradorGeneral]` devuelve HTTP `403 Forbidden`. | `ACCESO_DENEGADO` |
| **Cierre Voluntario (`Logout`)** | El empleado presiona *"Cerrar Sesión"*. | Destruye la cookie `MaomaoPlay.Auth` y redirige a `/Auth/Login`. | `LOGOUT` |

---

### 2.3.5 Fundamentación Jurídica de la Seguridad en el Acceso

* **Artículo 16, párrafo segundo, de la CPEUM:** Garantiza la protección de los datos personales y obliga a contar con controles técnicos eficaces contra accesos no autorizados.
* **Artículo 19 de la LFPDPPP (Principio de Seguridad):** Exige medidas técnicas y administrativas que impidan el almacenamiento de contraseñas en texto plano.
* **Artículo 21 de la LFPDPPP (Deber de Confidencialidad):** Respaldado por el modelo RBAC y el registro en `tbl_bitacora_accesos` con trazabilidad por usuario e IP.

---

## Fuentes y referencias

1. **Object Management Group (OMG).** *OMG Unified Modeling Language (OMG UML), Version 2.5.1*. https://www.omg.org/spec/UML/2.5.1
2. **OWASP Foundation.** *Password Storage Cheat Sheet*. https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
3. **NIST.** *SP 800-132: Recommendation for Password-Based Key Derivation (PBKDF2)*. https://doi.org/10.6028/NIST.SP.800-132
4. **Microsoft.** *ASP.NET Core MVC, Cookie Authentication & Entity Framework Core (.NET 10)*. https://learn.microsoft.com/en-us/aspnet/core/
5. **Congreso de la Unión.** *Constitución Política de los Estados Unidos Mexicanos (Art. 16)* y *Ley Federal de Protección de Datos Personales en Posesión de los Particulares (LFPDPPP)*. https://www.diputados.gob.mx/LeyesBiblio/
