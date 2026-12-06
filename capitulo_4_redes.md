# CAPÍTULO IV: INFRAESTRUCTURA DE RED Y COMUNICACIONES (RC)
**Proyecto Integrador "Maomao Play" — Gaming Center & Esports Lounge**  
**Asignatura:** Redes de Computadoras (IFD-1020)

Este capítulo presenta el diseño completo y realista de la red local (LAN) de **Maomao Play**, ajustado al **conteo real de 28 equipos** del establecimiento (incluyendo las 12 PCs Gamer, 4 consolas, 1 PC de mostrador, 3 servidores, **4 cámaras de seguridad + grabador NVR**, 1 PC de gerencia, 1 PC de soporte TI y 1 antena Wi-Fi), dejando **amplio margen para sumar más equipos y cámaras en el futuro** sin tener que rediseñar la red.

### Resumen General de la Red
* **Clase de red elegida:** Red privada **Clase C** (`192.168.10.0/24`), que ofrece 256 direcciones totales y se divide mediante subneteo (**VLSM**) en **7 subredes independientes**.
* **Equipos hoy vs. crecimiento futuro:** Hoy se conectan **28 equipos reales** sobre **5 switches** en 3 niveles, dejando **20 puertos físicos libres** en los switches de acceso, **23 puertos libres** en los Patch Panels, **44 direcciones IP de reserva** y espacio libre en el Rack de 42U para crecer.
* **Las 7 subredes del local:**
  1. **Subred 1 (`192.168.10.0/26`):** Zona de Juegos — 16 equipos hoy (12 PCs + 4 consolas), capacidad hasta 62.
  2. **Subred 2 (`192.168.10.64/26`):** Wi-Fi para Invitados — 1 antena hoy + celulares por DHCP, capacidad hasta 62.
  3. **Subred 3 (`192.168.10.128/27`):** Mostrador / Caja — 1 PC de mostrador hoy, capacidad hasta 30.
  4. **Subred 4 (`192.168.10.160/28`):** Gerencia y Cámaras de Seguridad (CCTV) — 1 PC Admin + 1 NVR + 4 cámaras hoy (6 equipos), capacidad hasta 14 (hasta 10–11 cámaras).
  5. **Subred 5 (`192.168.10.176/28`):** Servidores del SITE — 3 servidores hoy (Web `.NET 8`, SQL Server 2022, PostgreSQL 16+), capacidad hasta 14.
  6. **Subred 6 (`192.168.10.192/28`):** Soporte Técnico TI — 1 PC del técnico + gestión de los 5 switches, capacidad hasta 14.
  7. **Subred 7 (`192.168.10.208/30`):** Enlace punto a punto entre el Router de Internet y el Switch Central (2 IPs).

---

## 4.1 Arquitectura jerárquica de la red LAN corporativa

Para evitar mezclar todo en un solo módem casero (lo que provoca *lag* y expone los servidores), la red de **Maomao Play** se diseña bajo el **modelo jerárquico de 3 capas de Cisco** utilizando **5 switches** (una configuración realista, eficiente y escalable):

1. **Nivel 1 — Núcleo (*Core*):** **1 Switch Central Capa 3 (`SW-CORE-01`)** dentro del SITE. Recibe la salida del router de Internet y comunica únicamente las subredes autorizadas.
2. **Nivel 2 — Distribución:** **2 Switches (`SW-DIST-OP` y `SW-DIST-SITE`)** que aplican las reglas de seguridad (bloquean que Juegos e Invitados entren a Cajas, Cámaras o Servidores).
3. **Nivel 3 — Acceso:** **2 Switches de 24 puertos** (48 puertos en total para 28 equipos hoy + 20 puertos libres para crecer):
   - **`SW-ACC-JUEGOS` (normal):** conecta los **16 equipos de juego** y deja **8 puertos libres** para futuras PCs o consolas.
   - **`SW-ACC-LOCAL-SITE` (con energía PoE):** conecta los **12 equipos restantes** (Caja, Gerencia, NVR, **4 cámaras PoE**, Antena Wi-Fi PoE, 3 Servidores y PC TI) y deja **12 puertos libres** para más cámaras, otra caja, otra antena o un servidor NAS.

![Figura 4.1: Estructura de la Red en 3 Niveles (5 Switches y 7 Subredes)](diagrama_jerarquico_subredes.png)

*Figura 4.1. Arquitectura jerárquica de 3 capas (1 Núcleo, 2 Distribución y 2 Acceso) y distribución de las 7 subredes con margen de crecimiento.*

### Protección del Sistema Web y Bases de Datos Multi-SGBD
La PC de mostrador (Subred 3) y la PC de Gerencia (Subred 4) solo pueden abrir `MaomaoPlay.Web` por **HTTPS cifrado (puerto 443)**. Únicamente ese servidor web tiene permiso para consultar **Microsoft SQL Server 2022** (puerto `1433`) y **PostgreSQL 16+** (puerto `5432`), manteniendo las bases de datos totalmente ocultas del resto del local.

---

## 4.2 Topología lógica y física de la infraestructura

### 4.2.1 Topología Lógica (Aislamiento de las 7 Subredes)

Cada subred trabaja aislada en su propia red virtual (**VLAN**) y los 20 puertos físicos sin usar permanecen apagados en `VLAN 999` hasta que el negocio agregue nuevos equipos.

| Subred | VLAN | Dirección de Subred | Equipos Reales Hoy | Regla de Comunicación |
| :--- | :---: | :--- | :--- | :--- |
| **Subred 1** | VLAN 10 | `192.168.10.0/26` | 12 PCs Gamer + 4 Consolas (16) | Solo salida a Internet para jugar. **Bloqueada** hacia Caja, Gerencia y Servidores. |
| **Subred 2** | VLAN 60 | `192.168.10.64/26` | 1 Antena Wi-Fi + celulares clientes | Solo Internet con límite de velocidad. Totalmente aislada del negocio. |
| **Subred 3** | VLAN 20 | `192.168.10.128/27` | 1 PC Mostrador (+ periféricos) | Solo accede al sistema web (443) y a Internet para pagos con tarjeta. |
| **Subred 4** | VLAN 30 | `192.168.10.160/28` | 1 PC Gerencia + 1 NVR + 4 Cámaras IP (6) | Accede al sistema web y al video de vigilancia de las 4 cámaras. |
| **Subred 5** | VLAN 40 | `192.168.10.176/28` | 3 Servidores: Web, SQL Server y PostgreSQL | Zona protegida en el SITE. Solo recibe peticiones autorizadas. |
| **Subred 6** | VLAN 50 | `192.168.10.192/28` | 1 PC Soporte TI + gestión de 5 switches | Única subred con permiso para configurar switches mediante **SSH**. |
| **Subred 7** | Enlace P2P | `192.168.10.208/30` | Router Principal ↔ Switch Central | Une el router de Internet con el switch central del local. |

### 4.2.2 Topología Física del Local (140 m²)

Todos los cables del local salen en **topología de estrella** desde cada zona (Juegos, Wi-Fi, Mostrador, Gerencia/Cámaras y Soporte TI), suben por una **charola aérea en el techo** a 2.60 m de altura (separada 30 cm de los cables de luz) y llegan a los 2 Patch Panels del **Cuarto SITE**.

![Figura 4.2: Mapa Físico del Local y Recorrido de los Cables (28 Equipos Reales)](diagrama_cableado_local.png)

*Figura 4.2. Mapa físico del local (140 m²) mostrando la ubicación de los 28 equipos reales, las 4 cámaras de seguridad y el recorrido de los cables hacia el SITE.*

---

## 4.3 Memoria de cálculo y tablas de direccionamiento IPv4 (Subneteo VLSM)

Sobre la **red privada Clase C (`192.168.10.0/24`)** aplicamos **subneteo VLSM** ordenando las subredes de mayor a menor y usando la fórmula **Equipos útiles = 2ʰ − 2 ≥ Equipos requeridos** (respetando exactamente las IPs de `tbl_equipos`: `.11` a `.42`):

### 4.3.1 Cálculo Paso a Paso (de Mayor a Menor)
1. **Subred 1 — Zona de Juegos (VLAN 10):** 16 equipos hoy, proyectando crecimiento a **45 equipos**.  
   2⁶ − 2 = 62 ≥ 45 ⇒ `h = 6`, prefijo **/26** (`255.255.255.192`, salto 64). Red: `192.168.10.0/26` | Útiles: `.1`–`.62` | Broadcast: `.63`.
2. **Subred 2 — Wi-Fi Invitados (VLAN 60):** hasta **50 visitantes simultáneos**.  
   2⁶ − 2 = 62 ≥ 50 ⇒ `h = 6`, prefijo **/26** (`255.255.255.192`, salto 64). Red: `192.168.10.64/26` | Útiles: `.65`–`.126` | Broadcast: `.127`.
3. **Subred 3 — Mostrador / Caja (VLAN 20):** 1 PC hoy, proyectando crecimiento a **20 equipos**.  
   2⁵ − 2 = 30 ≥ 20 ⇒ `h = 5`, prefijo **/27** (`255.255.255.224`, salto 32). Red: `192.168.10.128/27` | Útiles: `.129`–`.158` | Broadcast: `.159`.
4. **Subred 4 — Gerencia y Cámaras CCTV (VLAN 30):** 6 equipos hoy (1 Admin + 1 NVR + 4 Cámaras), proyectando hasta **12 equipos** (más cámaras).  
   2⁴ − 2 = 14 ≥ 12 ⇒ `h = 4`, prefijo **/28** (`255.255.255.240`, salto 16). Red: `192.168.10.160/28` | Útiles: `.161`–`.174` | Broadcast: `.175`.
5. **Subred 5 — Servidores SITE (VLAN 40):** 3 servidores hoy, proyectando hasta **10 servidores**.  
   2⁴ − 2 = 14 ≥ 10 ⇒ `h = 4`, prefijo **/28** (`255.255.255.240`, salto 16). Red: `192.168.10.176/28` | Útiles: `.177`–`.190` | Broadcast: `.191`.
6. **Subred 6 — Soporte TI (VLAN 50):** 1 PC + 5 switches hoy, proyectando hasta **10 equipos/switches**.  
   2⁴ − 2 = 14 ≥ 10 ⇒ `h = 4`, prefijo **/28** (`255.255.255.240`, salto 16). Red: `192.168.10.192/28` | Útiles: `.193`–`.206` | Broadcast: `.207`.
7. **Subred 7 — Enlace Punto a Punto Router ↔ Core:** **2 direcciones**.  
   2² − 2 = 2 ≥ 2 ⇒ `h = 2`, prefijo **/30** (`255.255.255.252`, salto 4). Red: `192.168.10.208/30` | Útiles: `.209`–`.210` | Broadcast: `.211`.

* **Bloque libre de reserva:** `192.168.10.212` a `192.168.10.255` (**44 direcciones IP libres** para futuras subredes).

### 4.3.2 Tabla Resumen de las 7 Subredes

| Subred | Área / Uso | Hoy | Útiles | Red / Prefijo | Máscara | Rango Útil | Broadcast | Gateway |
| :--- | :--- | :---: | :---: | :--- | :--- | :--- | :--- | :--- |
| **Subred 1** | Zona de Juegos (VLAN 10) | 16 | 62 | `192.168.10.0/26` | `255.255.255.192` | `.1` – `.62` | `.63` | `192.168.10.1` |
| **Subred 2** | Wi-Fi Invitados (VLAN 60) | 1* | 62 | `192.168.10.64/26` | `255.255.255.192` | `.65` – `.126` | `.127` | `192.168.10.65` |
| **Subred 3** | Mostrador / Caja (VLAN 20) | 1 | 30 | `192.168.10.128/27` | `255.255.255.224` | `.129` – `.158` | `.159` | `192.168.10.129` |
| **Subred 4** | Gerencia y CCTV (VLAN 30) | 6 | 14 | `192.168.10.160/28` | `255.255.255.240` | `.161` – `.174` | `.175` | `192.168.10.161` |
| **Subred 5** | Servidores SITE (VLAN 40) | 3 | 14 | `192.168.10.176/28` | `255.255.255.240` | `.177` – `.190` | `.191` | `192.168.10.177` |
| **Subred 6** | Soporte TI (VLAN 50) | 1* | 14 | `192.168.10.192/28` | `255.255.255.240` | `.193` – `.206` | `.207` | `192.168.10.193` |
| **Subred 7** | Enlace Router ↔ Core | 2 | 2 | `192.168.10.208/30` | `255.255.255.252` | `.209` – `.210` | `.211` | `192.168.10.209` |

---

### 4.3.3 Tablas de Direcciones IP por Cada Subred

#### Tabla 4.3.3.1 — Subred 1: Zona de Juegos (`192.168.10.0/26` | Máscara `255.255.255.192` | Gateway `.1`)

| Equipo | Puerto en `SW-ACC-JUEGOS` | Dirección IPv4 | Dirección MAC (`tbl_equipos`) | Descripción |
| :--- | :--- | :--- | :--- | :--- |
| `Gateway Subred 1` | `SW-CORE-01 (VLAN 10)` | `192.168.10.1` | *Switch Central* | Puerta de enlace de la subred |
| `PC-01` a `PC-06` | `Fa0/1` – `Fa0/6` | `192.168.10.11` – `.16` | `00:1A:2B:3C:4D:01` – `06` | 6 PCs Gamer Elite (Dragón 01–06) |
| `PC-07` a `PC-12` | `Fa0/7` – `Fa0/12` | `192.168.10.17` – `.22` | `00:1A:2B:3C:4D:07` – `0C` | 6 PCs Gamer Estándar (Fénix 07–12) |
| `XBOX-01` y `XBOX-02` | `Fa0/13` – `Fa0/14` | `192.168.10.31` – `.32` | `00:1A:2B:3C:4D:21` – `22` | 2 Consolas Xbox Series X |
| `PS5-01` y `PS5-02` | `Fa0/15` – `Fa0/16` | `192.168.10.41` – `.42` | `00:1A:2B:3C:4D:31` – `32` | 2 Consolas PlayStation 5 |
| *Crecimiento futuro* | `Fa0/17` – `Fa0/24` *(Apagados)* | `.43` – `.62` | *Libres* | 8 puertos libres hoy + 20 IPs para nuevas PCs |

#### Tabla 4.3.3.2 — Subred 2: Wi-Fi de Invitados (`192.168.10.64/26` | Máscara `255.255.255.192` | Gateway `.65`)

| Equipo | Puerto en `SW-ACC-LOCAL-SITE` | Dirección IPv4 | Tipo de IP | Descripción |
| :--- | :--- | :--- | :--- | :--- |
| `Gateway Subred 2` | `SW-CORE-01 (VLAN 60)` | `192.168.10.65` | Fija | Puerta de enlace de invitados |
| `AP-WIFI-01` | `Fa0/8` *(PoE)* | `192.168.10.66` | Fija | Antena Wi-Fi principal del local |
| `Visitantes Wi-Fi` | *Inalámbrico* | `192.168.10.70` – `.125` | Automática (DHCP) | Hasta 56 celulares/tabletas simultáneos |
| *Crecimiento futuro* | *Puertos reserva `Fa0/13–24`* | `.67` – `.69` | Libre | Espacio para una 2.ª antena Wi-Fi |

#### Tabla 4.3.3.3 — Subred 3: Mostrador / Caja (`192.168.10.128/27` | Máscara `255.255.255.224` | Gateway `.129`)

| Equipo | Puerto en `SW-ACC-LOCAL-SITE` | Dirección IPv4 | Tipo de IP | Descripción |
| :--- | :--- | :--- | :--- | :--- |
| `Gateway Subred 3` | `SW-CORE-01 (VLAN 20)` | `192.168.10.129` | Fija | Puerta de enlace de mostrador |
| `POS-CAJA-01` | `Fa0/1` | `192.168.10.130` | Fija | PC de Mostrador (impresora, lector y terminal) |
| *Crecimiento futuro* | *Puertos reserva `Fa0/13–24`* | `.131` – `.158` | Libre | 28 IPs libres para nuevas cajas o periféricos IP |

#### Tabla 4.3.3.4 — Subred 4: Gerencia y Cámaras de Seguridad CCTV (`192.168.10.160/28` | Máscara `255.255.255.240` | Gateway `.161`)

| Equipo | Puerto en `SW-ACC-LOCAL-SITE` | Dirección IPv4 | Tipo de IP | Descripción / Zona que vigila |
| :--- | :--- | :--- | :--- | :--- |
| `Gateway Subred 4` | `SW-CORE-01 (VLAN 30)` | `192.168.10.161` | Fija | Puerta de enlace administrativa |
| `PC-ADMIN-01` | `Fa0/2` | `192.168.10.162` | Fija | Computadora de Gerencia (`admin_lore`) |
| `NVR-CCTV-01` | `Fa0/3` | `192.168.10.163` | Fija | Grabador de video de seguridad (en el SITE) |
| `CAM-01` | `Fa0/4` *(PoE)* | `192.168.10.164` | Fija | Cámara IP 1 — Arena PC Gamer |
| `CAM-02` | `Fa0/5` *(PoE)* | `192.168.10.165` | Fija | Cámara IP 2 — Sala de Consolas |
| `CAM-03` | `Fa0/6` *(PoE)* | `192.168.10.166` | Fija | Cámara IP 3 — Mostrador / Caja y Entrada |
| `CAM-04` | `Fa0/7` *(PoE)* | `192.168.10.167` | Fija | Cámara IP 4 — Pasillo y Puerta del SITE |
| *Crecimiento futuro* | *Puertos reserva `Fa0/13–24`* | `.168` – `.174` | Libre | 7 IPs libres para agregar hasta 7 cámaras más |

#### Tabla 4.3.3.5 — Subred 5: Servidores en el SITE (`192.168.10.176/28` | Máscara `255.255.255.240` | Gateway `.177`)

| Servidor | Puerto en `SW-ACC-LOCAL-SITE` | Dirección IPv4 | Puerto de Red | Función |
| :--- | :--- | :--- | :--- | :--- |
| `Gateway Subred 5` | `SW-CORE-01 (VLAN 40)` | `192.168.10.177` | *Core* | Puerta de enlace de los servidores |
| `SRV-WEB-01` | `Fa0/9` | `192.168.10.180` | `443 (HTTPS)` | Servidor Web `MaomaoPlay.Web` (.NET 8) |
| `SRV-DB-MSSQL` | `Fa0/10` | `192.168.10.181` | `1433` | Base de Datos **Microsoft SQL Server 2022** |
| `SRV-DB-PGSQL` | `Fa0/11` | `192.168.10.182` | `5432` | Base de Datos **PostgreSQL 16+** |
| *Crecimiento futuro* | *Puertos reserva `Fa0/13–24`* | `.183` – `.190` | Libre | 8 IPs libres (ej. futuro servidor NAS de respaldos) |

#### Tabla 4.3.3.6 — Subred 6: Soporte Técnico TI (`192.168.10.192/28` | Máscara `255.255.255.240` | Gateway `.193`)

| Equipo / Switch | Ubicación | Dirección IPv4 | Uso |
| :--- | :--- | :--- | :--- |
| `SW-CORE-01` *(Gateway)* | En el SITE | `192.168.10.193` | Administración remota SSH del Switch Central |
| `PC-TI-SOPORTE-01` | `SW-ACC-LOCAL-SITE Fa0/12` | `192.168.10.194` | Computadora del Técnico (`tecnico_sergio`) |
| `SW-DIST-OP` y `SW-DIST-SITE` | En el SITE | `.195` y `.196` | Administración SSH de los 2 switches de Distribución |
| `SW-ACC-JUEGOS` y `SW-ACC-LOCAL-SITE` | En el SITE | `.197` y `.198` | Administración SSH de los 2 switches de Acceso |
| *Crecimiento futuro* | En el SITE | `.199` – `.206` | 8 IPs libres para futuros switches |

#### Tabla 4.3.3.7 — Subred 7: Enlace Punto a Punto (`192.168.10.208/30` | Máscara `255.255.255.252`)

| Equipo | Puerto | Dirección IPv4 | Función |
| :--- | :--- | :--- | :--- |
| `RTR-EDGE-01` (Router) | `GigabitEthernet0/0/1` | `192.168.10.209` | Extremo hacia Internet |
| `SW-CORE-01` (Switch Central) | `GigabitEthernet1/0/24` | `192.168.10.210` | Extremo hacia la red local del SITE |

---

## 4.4 Cableado estructurado, equipamiento y diseño del Cuarto SITE

La instalación física cumple las normas **ANSI/TIA-568** (cableado UTP Cat 6 con ponchado **T568B**, máximo 90 m de cable fijo + 10 m en cables cortos) y **ANSI/TIA-569** (charola aérea separada mínimo **30 cm** de la corriente eléctrica y diseño del cuarto SITE).

### 4.4.1 ¿Qué cable se usa y de dónde a dónde va cada uno?

| ¿Qué conecta? | De dónde sale (Origen) | A dónde llega (Destino) | Tipo de cable | Distancia aprox. |
| :--- | :--- | :--- | :--- | :---: |
| **Internet de la calle** | Proveedor ISP (calle) | Router Principal (`RTR-EDGE-01`) | **Fibra óptica** del proveedor | 15 m |
| **Router → Switch Central** | Router Principal (`RTR-EDGE-01`) | Switch Central (`SW-CORE-01`) | **Cable UTP Cat 6A** | 1 m |
| **Switch Central → Distribución** | Switch Central (`SW-CORE-01`) | `SW-DIST-OP` y `SW-DIST-SITE` | **Fibra Óptica OM3** (10 Gbps) | 2 m |
| **Distribución → Acceso** | 2 Switches de Distribución | 2 Switches de Acceso (en el rack) | **Cable UTP Cat 6A** | 1.5 m |
| **12 PCs Gamer + 4 Consolas** | Placas de pared en Zona Juegos | Patch Panel 1 → `SW-ACC-JUEGOS` | **16 cables UTP Cat 6** (T568B) | 15–24 m |
| **PC de Mostrador / Caja** | Mostrador (`POS-CAJA-01`) | Patch Panel 2 → `SW-ACC-LOCAL-SITE` | **1 cable UTP Cat 6** (T568B) | 14 m |
| **Gerencia, NVR y 4 Cámaras** | Oficina y 4 puntos en techo | Patch Panel 2 → `SW-ACC-LOCAL-SITE` | **6 cables UTP Cat 6** (4 con energía PoE) | 8–25 m |
| **Antena Wi-Fi Invitados** | Techo zona central (`AP-WIFI-01`) | Patch Panel 2 → `SW-ACC-LOCAL-SITE` | **1 cable UTP Cat 6** (con energía PoE) | 18 m |
| **PC de Soporte Técnico** | Mesa de soporte (`PC-TI-SOPORTE-01`) | Patch Panel 2 → `SW-ACC-LOCAL-SITE` | **1 cable UTP Cat 6** (T568B) | 6 m |
| **Los 3 Servidores del SITE** | `SW-ACC-LOCAL-SITE` (en el rack) | Web, SQL Server y PostgreSQL | **3 cables UTP Cat 6A blindados** | 2 m |

---

### 4.4.2 Características Técnicas del Equipamiento dentro del Cuarto SITE

El **SITE** es un cuarto cerrado de **3.0 m × 2.5 m (7.5 m²)** y **2.70 m de altura**, con puerta metálica con llave, piso antiestático, tierra física dedicada (**< 5 Ω**), cámara vigilando la entrada y **extintor de CO₂**.

| Cant. | Equipo | Modelo | Características Técnicas Principales | ¿Para qué sirve en Maomao Play? |
| :---: | :--- | :--- | :--- | :--- |
| 1 | **Router Principal** | Cisco ISR 4331 | 3 puertos Gigabit, Firewall, NAT, acceso cifrado SSH, 1U. | Recibe el Internet de fibra (1 Gbps) y protege la red local. |
| 1 | **Switch Central (Núcleo)** | Cisco Catalyst 3650-24PS | Capa 3, 24 puertos Gigabit + 4 puertos de fibra óptica (10G), 1U. | Une las 7 subredes sin causar *lag* y aloja los Gateways. |
| 2 | **Switches de Distribución** | Cisco Catalyst 3560-24PS | 24 puertos + 2 fibra Gigabit c/u, reglas de bloqueo (ACL) y prioridad, 1U c/u. | Aplican la seguridad para aislar Juegos e Invitados de Cajas y Servidores. |
| 1 | **Switch Acceso Juegos** | Cisco Catalyst 2960-24TT | 24 puertos + 2 uplinks Gigabit, VLANs y *Port Security*, 1U. | Conecta los 16 equipos de juego y deja **8 puertos libres** para crecer. |
| 1 | **Switch Acceso Local/SITE (PoE)** | Cisco Catalyst 2960-24PC-L PoE | 24 puertos con energía **PoE (370 W)** + 2 uplinks Gigabit, 1U. | Conecta Caja, Gerencia, NVR, **4 Cámaras PoE**, Antena Wi-Fi PoE, 3 Servidores y TI; deja **12 puertos libres**. |
| 2 | **Patch Panels** | Panel 24 puertos Cat 6 (19") | 48 puertos totales RJ-45 frontales, norma T568B, 1U c/u. | Ordenan los 25 cables del local y dejan **23 puertos libres** para futuros cables. |
| 1 | **Bandeja de Fibra Óptica** | Bandeja 12 puertos LC dúplex | Charola 1U para fibra multimodo OM3. | Protege las conexiones de fibra del Switch Central. |
| 3 | **Organizadores de Cables** | Horizontal 19" con tapa (1U) | Canaletas frontales entre paneles y switches. | Mantienen los cables cortos ordenados y sin dobleces. |
| 1 | **Rack Cerrado Principal** | Gabinete de piso **42U** (19") | **60 cm ancho × 100 cm fondo × 205 cm alto**, soporta **800–1000 kg**, llave y 4 ventiladores arriba. | Mueble metálico seguro con espacio libre para crecer. |
| 3 | **Servidores en Rack (2U c/u)** | Servidores 2U empresariales | 8 núcleos, 32 GB RAM, discos SSD en espejo (RAID 1). | Alojan la página web (`.NET 8`), SQL Server 2022 y PostgreSQL 16+. |
| 1 | **Grabador de Cámaras (NVR)** | NVR 16 canales (2U) | Disco duro de 4–8 TB para grabación continua (soporta hasta 16 cámaras). | Graba las **4 cámaras hoy** y permite sumar más cámaras sin cambiar de grabador. |
| 1 | **Regleta Eléctrica (PDU)** | PDU Horizontal 12 contactos | Grado industrial con supresor de picos (2U). | Reparte la electricidad de forma segura en el rack. |
| 1 | **Batería de Respaldo (UPS)** | UPS Online **3000 VA / 2700 W** | Onda limpia continua, tamaño 4U en la base del rack. | Da **25 a 35 min de respaldo** si se va la luz para guardar ventas y apagar servidores sin daños. |
| 1 | **Aire Acondicionado** | Mini-Split Inverter 1.5 Ton | 18,000 BTU dedicado al SITE (**18 °C–24 °C**, humedad 40–55 %). | Evita sobrecalentamiento de servidores y switches. |

![Figura 4.3: Acomodo del Rack (42U) dentro del Cuarto SITE](diagrama_rack_site.png)

*Figura 4.3. Acomodo vertical de los equipos dentro del rack de 42U en el SITE, mostrando el espacio libre para crecimiento futuro.*

---

## 4.5 Resumen de configuraciones de seguridad en conmutadores (Port Security y VTY)

En cumplimiento del **Art. 19 de la LFPDPPP** y el **Art. 211 bis 1 del Código Penal Federal**, los switches de **Maomao Play** aplican en **Cisco Packet Tracer**:
1. **Contraseñas cifradas y aviso legal (`banner motd`):** Impide accesos sin autorización y muestra la advertencia legal.
2. **Acceso remoto solo por SSH (líneas VTY):** Bloquea Telnet y permite administración cifrada **SSHv2** únicamente desde la **Subred 6 (Soporte TI)**.
3. **Port Security (`shutdown` + `sticky`):** Cada puerto recuerda la MAC autorizada; si alguien conecta una laptop ajena, el puerto se apaga automáticamente. Los **20 puertos libres** permanecen apagados en `VLAN 999`.

```cisco
! Ejemplo resumido de seguridad en SW-ACC-JUEGOS (Catalyst 2960-24TT)
enable
configure terminal
hostname SW-ACC-JUEGOS
service password-encryption
ip domain-name maomaoplay.local
enable secret M@oM@o#Core2026!
username ti_admin privilege 15 secret Adm!nNet$2026#
crypto key generate rsa modulus 2048
ip ssh version 2

banner motd #
ACCESO RESTRINGIDO - MAOMAO PLAY S.A. DE C.V. (Art. 211 bis 1 CPF)
#

interface vlan 50
 ip address 192.168.10.197 255.255.255.240
 no shutdown
exit
ip default-gateway 192.168.10.193

ip access-list standard SOLO_SOPORTE_TI
 permit 192.168.10.192 0.0.0.15
 deny any
exit
line vty 0 15
 access-class SOLO_SOPORTE_TI in
 transport input ssh
 login local
 exec-timeout 5 0
exit

! Puertos 1-16: 12 PCs + 4 Consolas con Port Security (apagado automatico ante intrusos)
interface range FastEthernet0/1 - 16
 switchport mode access
 switchport access vlan 10
 switchport port-security
 switchport port-security maximum 1
 switchport port-security mac-address sticky
 switchport port-security violation shutdown
 no shutdown
exit

! Puertos 17-24: 8 puertos de reserva apagados hasta crecimiento futuro
interface range FastEthernet0/17 - 24
 switchport mode access
 switchport access vlan 999
 shutdown
exit
end
write memory
```

### Comandos de Verificación en Packet Tracer

| Comando | ¿Qué verifica? |
| :--- | :--- |
| `show port-security` | Puertos protegidos y si hubo intentos de intrusión. |
| `show port-security address` | Direcciones MAC aprendidas (coinciden con `tbl_equipos`). |
| `show ip ssh` | Confirma que el acceso seguro **SSHv2** está activo. |
| `show vlan brief` | Confirma que cada puerto está en su subred y los 20 libres en `VLAN 999`. |

---

## Fuentes y referencias

**Declaración de transparencia y metodología:**  
El diseño de las 7 subredes (red Clase C privada), el conteo real de 28 equipos escalable a futuro, las 4 cámaras CCTV, el equipamiento del SITE y los scripts para Cisco Packet Tracer se elaboraron específicamente para **Maomao Play**, alineados con los Capítulos I, II, VI y los scripts SQL (`tbl_equipos`). Se fundamentan en:

1. **Normas de Cableado y SITE (TIA):** *ANSI/TIA-568* (UTP Cat 6 y Fibra Óptica), *ANSI/TIA-569* (Rutas y espacios) y *ANSI/TIA-607* (Puesta a tierra). https://tiaonline.org/
2. **Arquitectura LAN y Equipos Cisco:** Cisco Networking Academy. *Switching, Routing, and Wireless Essentials (SRWE v7.0)*. https://www.cisco.com/
3. **Protocolos IPv4 y Marco Jurídico Mexicano:** IETF *RFC 1918* y *RFC 4632* (https://datatracker.ietf.org/); *Código Penal Federal* (Art. 211 bis 1) y *LFPDPPP* (Art. 19) (https://www.diputados.gob.mx/LeyesBiblio/).
