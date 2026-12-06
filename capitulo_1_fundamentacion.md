# CAPÍTULO I: FUNDAMENTACIÓN Y DESCRIPCIÓN DEL ENTORNO
**Proyecto Integrador "Maomao Play" — Gaming Center & Esports Lounge**  
**Marco Académico:** Tecnológico Nacional de México (TecNM)

Este capítulo presenta las bases del proyecto **Maomao Play**. Explica el giro comercial del negocio, las fallas operativas reales que enfrenta, los beneficios técnicos, operativos y económicos de implementar una solución web integral en **.NET 10 (ASP.NET Core MVC + Entity Framework Core)**, los objetivos de las cuatro asignaturas participantes y la distribución equitativa de trabajo entre los dos desarrolladores sobre una base de datos relacional de **22 tablas** con soporte **Multi-SGBD** y conmutación en caliente (*Hot Swap*).

---

## 1.1 Diagnóstico del caso de estudio y problemática del giro elegido

Este apartado presenta el caso de estudio conceptual denominado **Maomao Play**, nombre elegido para representar un centro de videojuegos (*Gaming Center & Esports Lounge*) diseñado como escenario de aplicación del proyecto integrador. Dado que no se trata de un establecimiento físico preexistente, el diagnóstico parte de la modelación realista de este tipo de negocio y de las seis problemáticas operativas habituales en los centros de videojuegos tradicionales (fugas de ingresos, descontrol de tiempos, daños no cobrados, inseguridad informática, red saturada y riesgos legales) que justifican desarrollar el sistema desde su concepción.

### 1.1.1 Contexto y Naturaleza del Caso de Estudio
**Maomao Play** se plantea como un centro de entretenimiento digital (*Gaming Center & Esports Lounge*) orientado a ofrecer videojuegos de última generación en un ambiente cómodo, seguro y accesible.

Para el escenario operativo del proyecto, se proyecta una infraestructura física compuesta por:
* **12 computadoras de alto rendimiento (*PCs Gamer*):** Destinadas a partidas individuales y torneos competitivos.
* **4 estaciones de consolas de sobremesa:** Equipadas con PlayStation 5 y Xbox Series X con pantallas de alta definición.
* **Cafetería y mostrador (*Snack Bar*):** Área proyectada para el cobro centralizado, atención al cliente y venta de alimentos y bebidas.
* **Cuarto de telecomunicaciones (*SITE*):** Espacio cerrado y climatizado donde se concentran los servidores del sistema, el cableado estructurado, los conmutadores (*switches*) y el respaldo de energía.

El modelo de ingresos planteado para este giro se basa en tres actividades principales:
1. **Renta de tiempo de juego:** Venta de sesiones por bloques (30 minutos, 1 hora, 2 horas o pases especiales).
2. **Venta en cafetería:** Venta directa de botanas, papas, galletas, sopas instantáneas, refrescos y bebidas energéticas.
3. **Control y fidelización de clientes:** Registro de cuentas para jugadores frecuentes (*Gamertags*) con acumulación de puntos de lealtad.

> **[ESPACIO RESERVADO PARA DIAGRAMA 1.1]**  
> *Insertar aquí el Diagrama de Contexto / Mapa General del Caso de Estudio Maomao Play (Áreas operativas proyectadas, flujo de clientes y módulos del sistema).*

---

### 1.1.2 Problemática del Giro Identificada
En los centros de videojuegos y cibercafés tradicionales que operan sin un sistema especializado, la gestión suele llevarse de forma manual en libretas de papel y con cronómetros comunes. Si **Maomao Play** iniciara operaciones bajo ese esquema tradicional, enfrentaría seis problemas críticos:

1. **Pérdidas de dinero por descontrol de tiempos:** Al anotar el tiempo en papel, es frecuente que los usuarios sigan jugando después de agotarse su saldo sin que el cajero lo note a tiempo, generando minutos no cobrados y fugas de ingresos.
2. **Desconexión entre el consumo de alimentos y el cobro de tiempo:** Cuando las botanas y bebidas se anotan por separado de la renta de la máquina, en horas pico el cajero puede omitir productos al cobrar, provocando faltantes de caja y mermas en el inventario.
3. **Daños en controles y audífonos sin responsable identificado:** Los controles, teclados y diademas sufren desgaste o maltrato constante. Sin un registro formal que vincule qué cliente utilizó cada equipo ni el estado en que lo recibió, el negocio termina absorbiendo el 100 % de los costos de reparación.
4. **Cuentas y contraseñas inseguras:** En operaciones informales, los empleados suelen compartir una misma cuenta con contraseñas débiles anotadas en papel, sin separación de permisos por puesto (RBAC) ni una bitácora que registre quién cobró, quién bloqueó una cuenta o a qué hora se abrió caja.
5. **Red lenta y sin protección:** Cuando las PCs de juego, las cámaras de seguridad y el equipo de cobro comparten un módem doméstico sin segmentación, se produce latencia (*lag*) en las partidas y queda abierta la posibilidad de que terceros conecten dispositivos ajenos a la red local.
6. **Incumplimiento legal de privacidad:** Recabar nombres, teléfonos y correos de clientes sin un Aviso de Privacidad formal ni consentimiento documentado incumple la ley mexicana de protección de datos (*LFPDPPP*), exponiendo al negocio a sanciones administrativas.

---

## 1.2 Justificación técnica, operativa y económica

En esta sección se expone por qué el proyecto es una solución viable, necesaria y rentable desde tres perspectivas: las tecnologías implementadas en la aplicación web, bases de datos y redes (técnica), las mejoras en la operación diaria (operativa) y el impacto financiero en el negocio (económica).

### 1.2.1 Justificación Técnica
Desde el ámbito de la ingeniería de software, bases de datos y redes:
* **Aplicación Web en .NET 10 y Pruebas Automatizadas:** Se implementa la plataforma web `MaomaoPlay.Web` sobre **ASP.NET Core MVC (.NET 10)** con vistas Razor y **Entity Framework Core**, acompañada de la suite de pruebas de integración y seguridad `MaomaoPlay.Tests` en **xUnit** (`WebApplicationFactory`), validando los escenarios críticos de persistencia y seguridad (`PF-01` a `PF-05`).
* **Base de Datos Multi-SGBD y *Hot Swap* en Tiempo de Ejecución:** Se construye un esquema relacional de **22 tablas** normalizadas hasta **BCNF**, con **0 % de tablas huérfanas**. El sistema es **Multi-SGBD**, operando indistintamente sobre **Microsoft SQL Server 2022** (`maomao_sqlserver_v2.sql`) y **PostgreSQL** (`maomao_postgresql_v2.sql`), e incorpora un mecanismo de conmutación en caliente (*Hot Swap*) en `SoporteAdmin/HotSwap` (`DatabaseProviderState`) que permite alternar entre ambos motores en tiempo de ejecución sin reiniciar el servidor web.
* **Seguridad Criptográfica, RBAC y Auditoría:** Cumpliendo con el Artículo 16 Constitucional, queda prohibido almacenar contraseñas en texto plano. `ServicioCriptografico` implementa un esquema dual en tiempo constante: **PBKDF2-HMAC-SHA512** (100,000 iteraciones + *salt* CSPRNG de 32 bytes) para las cuentas semilla en SQL y **BCrypt** (factor de costo `12`) para altas y cambios en la aplicación web. Se integra protección anti-enumeración (`HashFalso`), bloqueo progresivo ante fuerza bruta (5 intentos fallidos), cookies de sesión `HttpOnly; SameSite=Strict`, control de acceso basado en roles (**RBAC** mediante `tbl_roles`, `tbl_permisos` y `tbl_rol_permisos`) y registro inmutable en `tbl_bitacora_accesos`.
* **Red Jerárquica y Puertos Protegidos:** La red se diseña en tres capas (Núcleo, Distribución y Acceso) y se segmenta mediante **VLSM** para aislar el tráfico de juegos, mostrador, cámaras y servidores, aplicando **Port Security** en los conmutadores de acceso para bloquear dispositivos no autorizados.

> **[ESPACIO RESERVADO PARA DIAGRAMA 1.2]**  
> *Insertar aquí el Diagrama de Arquitectura General de la Solución (Capa Web ASP.NET Core MVC .NET 10, Seguridad/RBAC, Hot Swap Multi-SGBD SQL Server / PostgreSQL y Red LAN).*

---

### 1.2.2 Justificación Operativa
En las tareas diarias del personal dentro del local:
* **Punto de Venta Unificado:** El cajero visualiza en pantalla qué consolas y PCs están libres u ocupadas, inicia sesiones de juego y suma los productos de cafetería en un mismo ticket (`tbl_ventas`).
* **Cobros y Cortes de Caja Exactos:** El sistema calcula automáticamente los minutos contratados, los productos consumidos y los pagos mixtos (`tbl_pagos`), eliminando errores manuales en el cierre de turno.
* **Control de Mantenimiento y Reportes de Averías:** Cada servicio técnico (`tbl_mantenimiento`) o daño a periféricos (`tbl_reportes_danos`) queda trazado con fecha, equipo, técnico responsable y cliente involucrado.

---

### 1.2.3 Justificación Económica
En el impacto financiero del negocio:
* **Eliminación inmediata de fugas de dinero:** Se cobra con exactitud cada minuto de juego y el 100 % de los consumos de cafetería.
* **Ahorro en costos de licencias:** Gracias a la compatibilidad total con PostgreSQL y al intercambio mediante *Hot Swap*, el negocio puede operar sin costos de licenciamiento propietario de base de datos si así lo decide.
* **Protección contra multas y pérdidas de inventario:** Se cumple la *LFPDPPP* mediante consentimiento registrado en `tbl_clientes` y se recupera el costo de periféricos dañados imputándolos al responsable.

---

## 1.3 Objetivo general y objetivos específicos del proyecto

Aquí se define la meta principal del proyecto y los entregables técnicos concretos para cada una de las cuatro asignaturas del programa de estudios del TecNM.

### 1.3.1 Objetivo General
Diseñar e implementar una solución web integral en **ASP.NET Core MVC (.NET 10)**, respaldada por una base de datos relacional de **22 tablas** en BCNF con soporte **Multi-SGBD** (*Hot Swap* entre Microsoft SQL Server y PostgreSQL), seguridad criptográfica (**PBKDF2-SHA512 / BCrypt**) con control **RBAC**, pruebas automatizadas en **xUnit**, una red LAN jerárquica con seguridad en conmutadores y cumplimiento jurídico conforme a la legislación mexicana.

---

### 1.3.2 Objetivos Específicos por Asignatura

#### 1. Análisis y Modelado de Sistemas de Información (IFE-1005)
* Documentar formalmente el catálogo de Requerimientos Funcionales (RF) y No Funcionales (RNF) del sistema.
* Modelar el diagrama general de Casos de Uso y redactar las fichas detalladas de los procesos clave (autenticación criptográfica, renta de tiempo, punto de venta unificado y mantenimiento).
* Elaborar los diagramas UML estructurales y de comportamiento (secuencia, clases, componentes y despliegue físico).

#### 2. Fundamentos de Base de Datos (AEF-1031)
* Diseñar el Diagrama Entidad-Relación Extendido (E-R) formal y transformarlo al esquema relacional normalizado hasta **BCNF** (22 tablas).
* Elaborar el Diccionario de Datos y los scripts ejecutables DDL/DML para **Microsoft SQL Server 2022** y **PostgreSQL**, con cuentas semilla protegidas mediante **PBKDF2-SHA512**.
* Formular diez (10) consultas de negocio en álgebra relacional y SQL (`JOIN`, `GROUP BY`, `HAVING`, subconsultas).
* Implementar la capa de acceso con **Entity Framework Core** y validar la portabilidad mediante conmutación en caliente (*Hot Swap*) y pruebas automatizadas.

#### 3. Redes de Computadoras (IFD-1020)
* Diseñar la topología física y lógica de la red LAN bajo el modelo jerárquico de 3 capas (Núcleo, Distribución y Acceso).
* Elaborar el plan de direccionamiento IPv4 mediante **VLSM/CIDR** segmentando estaciones de juego, mostrador, servidores del SITE, cámaras e invitados.
* Especificar el cableado estructurado y distribución del *SITE* bajo estándares **ANSI/TIA/EIA-568** y **TIA-569**.
* Simular la red en Cisco Packet Tracer configurando seguridad administrativa y **Port Security** en switches de acceso.

#### 4. Taller de Legislación Informática (IFR-1024)
* Redactar el Aviso de Privacidad Integral conforme a la *LFPDPPP* y el Artículo 16 Constitucional, con inventario de datos personales en el esquema.
* Elaborar el Contrato de Desarrollo de Software a Medida con Acuerdos de Nivel de Servicio (*SLA*) y el contrato de licencia/uso (*EULA/SaaS*).
* Integrar el expediente técnico de registro ante **INDAUTOR** y el análisis comparativo de licenciamiento propietario frente a código abierto.
* Construir la matriz de prevención de delitos informáticos fundamentada en el Código Penal Federal.

---

## 1.4 Matriz de deslinde y distribución de módulos por integrante

Esta sección detalla la distribución equitativa del trabajo técnico entre los dos integrantes del equipo (50 % cada uno) sobre las **22 tablas** de la base de datos y su correspondencia con la aplicación web `MaomaoPlay.Web`.

El esquema completo consta de **22 tablas relacionales**: **11 tablas para el Estudiante A (50 %)** y **11 tablas para el Estudiante B (50 %)**. Cumple con la métrica académica de catálogos simples: únicamente 5 tablas son catálogos (**22.7 %**, por debajo del límite máximo de 25 %), mientras que el **77.3 %** restante corresponde a tablas maestras, transaccionales, intermedias y de auditoría, con **0 % de tablas huérfanas**.

```
┌──────────────────────────────────────────────────────────────────────────────────┐
│                   DISTRIBUCIÓN GENERAL DE AUTORÍA TÉCNICA                        │
├────────────────────────────────────────┬─────────────────────────────────────────┤
│ 👤 ESTUDIANTE A (11 Tablas - 50%)      │ 👤 ESTUDIANTE B (11 Tablas - 50%)       │
│ Módulo: Hardware, Juegos y Tiempos     │ Módulo: Clientes, Ventas y Seguridad    │
├────────────────────────────────────────┼─────────────────────────────────────────┤
│ • 4 Catálogos simples                  │ • 1 Catálogo simple                     │
│ • 3 Entidades maestras de hardware     │ • 4 Entidades maestras de usuarios/RBAC │
│ • 1 Entidad intermedia asociativa (N:M)│ • 2 Entidades intermedias (N:M)         │
│ • 3 Entidades transaccionales          │ • 3 Entidades transaccionales y pagos   │
│                                        │ • 1 Entidad de auditoría de accesos     │
└────────────────────────────────────────┴─────────────────────────────────────────┘
```

> **[ESPACIO RESERVADO PARA DIAGRAMA 1.3]**  
> *Insertar aquí el Diagrama de Distribución de Módulos y Entidades (Submódulo Estudiante A vs. Submódulo Estudiante B y su relación con los controladores de `MaomaoPlay.Web`).*

---

### 1.4.1 Submódulo Estudiante A: Hardware, Videojuegos, Rentas y Soporte
* **Desarrollador Responsable:** Estudiante A
* **Carga de Trabajo:** 11 Tablas (50 % del total)
* **Objetivo:** Administrar las PCs Gamer, consolas, videojuegos instalados, el cronómetro de rentas y el mantenimiento técnico con reportes de averías.

| # | Nombre de la Tabla | Tipo de Entidad | ¿Qué hace en el negocio? (Propósito Claro) |
|:---:|:---|:---|:---|
| **01** | `tbl_cat_tipos_equipo` | Catálogo simple | Clasifica los equipos del local (PC Gamer Elite, PC Estándar, PlayStation 5, Xbox Series X, Simulador). |
| **02** | `tbl_cat_estatus_equipo` | Catálogo simple | Indica en qué estado está la máquina (Disponible, Ocupada, En Limpieza, En Mantenimiento o Fuera de Servicio). |
| **03** | `tbl_cat_categorias_juego` | Catálogo simple | Agrupa los títulos por género (Shooter, Deportes y Carreras, Battle Royale, MOBA, Aventura y Peleas). |
| **04** | `tbl_cat_estatus_renta` | Catálogo simple | Señala la condición de la sesión de juego (Activa, Pausada, Finalizada, Cancelada o Suspendida). |
| **05** | `tbl_tarifas_tiempo` | Entidad Maestra | Registra los paquetes de tiempo a la venta (minutos contratados y precio en pesos). |
| **06** | `tbl_equipos` | Entidad Maestra | Inventario de consolas y PCs con código físico, especificaciones, IP fija y dirección MAC. |
| **07** | `tbl_juegos` | Entidad Maestra | Catálogo de títulos disponibles (nombre del juego, edad recomendada y desarrollador). |
| **08** | `tbl_equipo_juegos` | Intermedia (N:M) | Vincula qué títulos y versiones concretas están instalados en cada PC o consola. |
| **09** | `tbl_rentas_tiempo` | Entidad Transaccional | Controla la sesión de juego activa (folio, cliente asignado, equipo, hora de inicio y fin). |
| **10** | `tbl_mantenimiento` | Entidad Transaccional | Registra limpiezas y reparaciones de equipos (problema detectado, técnico a cargo y costo). |
| **11** | `tbl_reportes_danos` | Entidad Transaccional | Documenta mandos, audífonos o teclados dañados por clientes, indicando el cobro por reparación. |

---

### 1.4.2 Submódulo Estudiante B: Clientes, Ventas, Finanzas y Seguridad RBAC
* **Desarrollador Responsable:** Estudiante B
* **Carga de Trabajo:** 11 Tablas (50 % del total)
* **Objetivo:** Gestionar cuentas de clientes bajo la ley de datos, la venta de alimentos en cafetería, los pagos en caja, los permisos por rol de empleados y la bitácora de seguridad.

| # | Nombre de la Tabla | Tipo de Entidad | ¿Qué hace en el negocio? (Propósito Claro) |
|:---:|:---|:---|:---|
| **12** | `tbl_cat_metodos_pago` | Catálogo simple | Lista las formas de cobro aceptadas en caja (Efectivo, Tarjeta de Débito, Tarjeta de Crédito, SPEI, Puntos). |
| **13** | `tbl_clientes` | Entidad Maestra (LFPDPPP) | Expediente del jugador (Gamertag, nombre, teléfono, correo y confirmación de aceptación del Aviso de Privacidad). |
| **14** | `tbl_productos` | Entidad Maestra | Catálogo de botanas y bebidas (código de barras, precio de venta, costo unitario y existencias). |
| **15** | `tbl_roles` | Seguridad / Maestra | Puestos del personal en el sistema (Administrador General, Cajero de Mostrador, Técnico de Soporte, Supervisor, Auditor). |
| **16** | `tbl_permisos` | Seguridad / Maestra | Acciones individuales autorizadas en el software (`RENT_OPEN`, `RENT_CLOSE`, `POS_SALE`, `PRICE_UPDATE`, `AUDIT_VIEW`, `MAINT_MANAGE`). |
| **17** | `tbl_rol_permisos` | Seguridad / Intermedia (N:M) | Define qué permisos exactos tiene concedido cada puesto laboral mediante el modelo RBAC. |
| **18** | `tbl_usuarios_empleados` | Seguridad / Maestra | Cuentas de los empleados con credenciales protegidas mediante hash criptográfico irreversible (`PBKDF2-SHA512` / `BCrypt`) y *salt*. |
| **19** | `tbl_ventas` | Entidad Transaccional | Ticket de cobro unificado que suma el tiempo jugado y los alimentos consumidos en una sola cuenta. |
| **20** | `tbl_detalle_venta` | Intermedia (N:M / Débil) | Desglose de cada refresco o botana vendida en el ticket (piezas, precio unitario y subtotal). |
| **21** | `tbl_pagos` | Entidad Transaccional | Registra el dinero cobrado por ticket (importe pagado, cambio devuelto y número de operación/voucher). |
| **22** | `tbl_bitacora_accesos` | Auditoría de Eventos | Historial automático e inmutable de `LOGIN_EXITOSO`, `LOGIN_FALLIDO`, `LOGOUT`, `CUENTA_BLOQUEADA`, `ACCESO_DENEGADO` y `CIERRE_CAJA`. |

---

### 1.4.3 Indicadores de Cumplimiento de la Métrica de Diseño y Arquitectura
* **Total de tablas de la base de datos:** **22 tablas** (verificadas en SQL Server, PostgreSQL y EF Core).
* **Distribución de autoría por integrante:**
  * **Estudiante A:** 11 tablas (50.0 %).
  * **Estudiante B:** 11 tablas (50.0 %).
* **Tablas de catálogo simple:** **5 tablas** (`tbl_cat_tipos_equipo`, `tbl_cat_estatus_equipo`, `tbl_cat_categorias_juego`, `tbl_cat_estatus_renta`, `tbl_cat_metodos_pago`).
* **Porcentaje de catálogos simples:** **5 / 22 = 22.7 %** (cumple la regla académica de no superar el 25 %).
* **Porcentaje de entidades principales (maestras, transaccionales, N:M y auditoría):** **17 / 22 = 77.3 %** (cumple el mínimo requerido del 75 %).
* **Integridad Referencial:** 100 % de tablas interconectadas con llaves primarias (`PK`) y foráneas (`FK`), logrando **0 % de tablas huérfanas**.
* **Cobertura de la solución de software:** Implementada en `App/MaomaoPlay.Web` (.NET 10 ASP.NET Core MVC) y verificada mediante `App/MaomaoPlay.Tests` (`xUnit`, 6/6 pruebas funcionales y de seguridad aprobadas).

---

## Fuentes y referencias

**Declaración de transparencia y metodología:**  
El contenido y la estructuración de este capítulo fueron elaborados específicamente para el proyecto integrador **Maomao Play**, basados en los planes de estudio oficiales del Tecnológico Nacional de México y la legislación nacional aplicable. Las siguientes referencias fundamentan formalmente las normas y estándares técnicos citados:

1. **Planes de Estudio del Tecnológico Nacional de México (TecNM):**
   - *Análisis y Modelado de Sistemas de Información (IFE-1005)*.
   - *Fundamentos de Base de Datos (AEF-1031)*.
   - *Redes de Computadoras (IFD-1020)*.
   - *Taller de Legislación Informática (IFR-1024)*.  
   - Portal oficial: https://www.tecnm.mx/
2. **Tecnologías de Implementación y Pruebas:**
   - Microsoft. *ASP.NET Core MVC & Entity Framework Core (.NET 10)*. https://learn.microsoft.com/en-us/aspnet/core/
   - xUnit.net. *Unit and Integration Testing for .NET*. https://xunit.net/
3. **Estándares Internacionales de Infraestructura de Telecomunicaciones y Cableado Estructurado:**
   - Telecommunications Industry Association (TIA). *ANSI/TIA/EIA-568: Commercial Building Telecommunications Cabling Standard*.  
   - Telecommunications Industry Association (TIA). *TIA-569: Telecommunications Pathways and Spaces*.  
   - Portal oficial: https://tiaonline.org/
4. **Estándares de Seguridad Criptográfica y Almacenamiento Seguro:**
   - OWASP (Open Web Application Security Project). *Password Storage Cheat Sheet* (Criterios de hashing robusto con salt y funciones de derivación).  
   - Enlace oficial: https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
5. **Marco Jurídico Mexicano de Protección de Datos y Ciberseguridad:**
   - *Constitución Política de los Estados Unidos Mexicanos*, Artículo 16 (Garantía de protección de datos personales y seguridad).  
   - *Ley Federal de Protección de Datos Personales en Posesión de los Particulares (LFPDPPP)*.  
   - *Código Penal Federal* (Delitos contra la confidencialidad y acceso ilícito a sistemas y equipos de informática).  
   - Cámara de Diputados del H. Congreso de la Unión: https://www.diputados.gob.mx/LeyesBiblio/
