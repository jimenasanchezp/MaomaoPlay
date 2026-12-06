# Guía Paso a Paso para Armar la Red del Centro de Videojuegos en Cisco Packet Tracer 9.0.1

*(Alineada 100 % al Capítulo IV: 1 Router + 5 Switches en 3 capas jerárquicas + 6 subredes VLSM + 23 equipos activos + 25 puertos libres en VLAN 999)*

Esta guía te permite construir el archivo **`red_centro_videojuegos.pkt`** de forma rápida y exacta: solo arrastras los equipos, conectas los cables en los puertos indicados y **copias y pegas** cada bloque en la pestaña **CLI**.

> **Tip práctico para armar rápido:** Si quieres probar la topología antes de arrastrar las 12 PCs y 4 consolas completas, puedes colocar al inicio **2 PCs de Zona de Juego (`PC-01`, `PC-02`)**, **1 Consola simulada (`XBOX-01`)**, **1 Antena Wi-Fi (`AP-WIFI-01` + 1 Smartphone)**, **1 PC de Mostrador (`POS-CAJA-01`)**, **1 PC de Gerencia (`PC-ADMIN-01`)**, **los 3 Servidores (`SRV-WEB-01`, `SRV-DB-MSSQL`, `SRV-DB-PGSQL`)** y **1 PC de Soporte TI (`PC-TI-SOPORTE-01`)**. Todos los puertos quedan preconfigurados para agregar los demás equipos sin cambiar una sola línea.

---

## Paso 1: Arrastrar los Equipos en Cisco Packet Tracer

Abre **Cisco Packet Tracer 9.0.1** y coloca los siguientes dispositivos:

| Cantidad | Nombre a asignar | Ubicación en Packet Tracer |
| :---: | :--- | :--- |
| 1 | `RTR-EDGE-01` | `Network Devices` → `Routers` → **`4331`** |
| 1 | `SW-CORE-01` | `Network Devices` → `Switches` → **`3650-24PS`** |
| 2 | `SW-DIST-OP`, `SW-DIST-SITE` | `Network Devices` → `Switches` → **`3560-24PS`** |
| 2 | `SW-ACC-JUEGOS`, `SW-ACC-LOCAL-SITE` | `Network Devices` → `Switches` → **`2960-24TT`** |
| 16 *(o 3+)* | `PC-01`..`PC-12`, `XBOX-01..02`, `PS5-01..02` | `End Devices` → **`PC`** *(simula PCs y consolas)* |
| 3 | `POS-CAJA-01`, `PC-ADMIN-01`, `PC-TI-SOPORTE-01` | `End Devices` → **`PC`** |
| 3 | `SRV-WEB-01`, `SRV-DB-MSSQL`, `SRV-DB-PGSQL` | `End Devices` → **`Server`** |
| 1 | `AP-WIFI-01` *(+ 1 `Smartphone` o `Laptop`)* | `Network Devices` → `Wireless Devices` → **`AP-PT`** |

> **¡IMPORTANTE para `SW-CORE-01` (`3650-24PS`)!**  
> En Packet Tracer, el switch `3650-24PS` viene **apagado sin fuente de poder**. Haz clic en `SW-CORE-01` → pestaña **Physical** → arrastra el módulo **`AC-POWER-SUPPLY`** (abajo a la izquierda) hacia la ranura vacía de la parte derecha. Espera unos segundos a que inicie la pestaña **CLI**.

---

## Paso 2: Conectar los Cables (Puerto por Puerto)

Usa el cable negro continuo (**Copper Straight-Through**) o el cable automático (rayo) respetando **estrictamente estos puertos**:

| Equipo A | Puerto A | ↔ | Equipo B | Puerto B | Subred / VLAN / Función |
| :--- | :--- | :-: | :--- | :--- | :--- |
| `RTR-EDGE-01` | `GigabitEthernet0/0/1` | ↔ | `SW-CORE-01` | `GigabitEthernet1/0/24` | **Subred 6** (`192.168.10.136/30` — Enlace P2P) |
| `SW-CORE-01` | `GigabitEthernet1/0/1` | ↔ | `SW-DIST-OP` | `GigabitEthernet0/1` | Troncal 802.1Q Core ↔ Distribución Operativa |
| `SW-CORE-01` | `GigabitEthernet1/0/2` | ↔ | `SW-DIST-SITE` | `GigabitEthernet0/1` | Troncal 802.1Q Core ↔ Distribución SITE |
| `SW-DIST-OP` | `FastEthernet0/1` | ↔ | `SW-ACC-JUEGOS` | `GigabitEthernet0/1` | Troncal 802.1Q Dist. Operativa ↔ Acceso Juegos |
| `SW-DIST-SITE` | `FastEthernet0/1` | ↔ | `SW-ACC-LOCAL-SITE` | `GigabitEthernet0/1` | Troncal 802.1Q Dist. SITE ↔ Acceso Local/SITE |
| `SW-ACC-JUEGOS` | `Fa0/1` – `Fa0/12` | ↔ | `PC-01` – `PC-12` | `FastEthernet0` | **Subred 1** (VLAN 10 — 12 PCs Gamer) |
| `SW-ACC-JUEGOS` | `Fa0/13` – `Fa0/14` | ↔ | `XBOX-01`, `XBOX-02` | `FastEthernet0` | **Subred 1** (VLAN 10 — 2 Consolas Xbox Series X) |
| `SW-ACC-JUEGOS` | `Fa0/15` – `Fa0/16` | ↔ | `PS5-01`, `PS5-02` | `FastEthernet0` | **Subred 1** (VLAN 10 — 2 Consolas PlayStation 5) |
| `SW-ACC-LOCAL-SITE` | `Fa0/1` | ↔ | `POS-CAJA-01` | `FastEthernet0` | **Subred 3** (VLAN 30 — Mostrador / POS) |
| `SW-ACC-LOCAL-SITE` | `Fa0/2` | ↔ | `PC-ADMIN-01` | `FastEthernet0` | **Subred 3** (VLAN 30 — Administración / Gerencia) |
| `SW-ACC-LOCAL-SITE` | `Fa0/3` | ↔ | `AP-WIFI-01` | `Port 0` | **Subred 2** (VLAN 20 — Red de Invitados Wi-Fi) |
| `SW-ACC-LOCAL-SITE` | `Fa0/4` | ↔ | `SRV-WEB-01` | `FastEthernet0` | **Subred 4** (VLAN 40 — Servidor Web .NET 10 / 443) |
| `SW-ACC-LOCAL-SITE` | `Fa0/5` | ↔ | `SRV-DB-MSSQL` | `FastEthernet0` | **Subred 4** (VLAN 40 — SQL Server 2022 / 1433) |
| `SW-ACC-LOCAL-SITE` | `Fa0/6` | ↔ | `SRV-DB-PGSQL` | `FastEthernet0` | **Subred 4** (VLAN 40 — PostgreSQL 16+ / 5432) |
| `SW-ACC-LOCAL-SITE` | `Fa0/7` | ↔ | `PC-TI-SOPORTE-01` | `FastEthernet0` | **Subred 5** (VLAN 50 — Gestión y Soporte TI) |

> **Puertos de reserva (25 en total):** `Fa0/17–24` de `SW-ACC-JUEGOS` (8 puertos) y `Fa0/8–24` de `SW-ACC-LOCAL-SITE` (17 puertos) quedan administrativamente apagados (`shutdown`) en **`VLAN 999`**.

---

## Paso 3: Copiar y Pegar los Scripts en la Pestaña CLI

Haz clic en cada equipo → pestaña **CLI** → si aparece *"Continue with configuration dialog? [yes/no]:"* escribe **`no`** y presiona **Enter**. Luego copia y pega el bloque correspondiente.

### 3.1 Router de Borde (`RTR-EDGE-01` — Cisco ISR 4331)

```cisco
enable
configure terminal
hostname RTR-EDGE-01
no ip domain-lookup
service password-encryption
ip domain-name centro-juegos.local
enable secret C3ntr0#Core2026!
username ti_admin privilege 15 secret Adm!nNet$2026#
crypto key generate rsa modulus 2048
ip ssh version 2

banner motd #
ACCESO RESTRINGIDO - CENTRO DE VIDEOJUEGOS (Art. 211 bis 1 CPF)
El acceso no autorizado a este equipo de red sera registrado y sancionado.
#

! Subred 6: Enlace Punto a Punto hacia SW-CORE-01 (192.168.10.136/30)
interface GigabitEthernet0/0/1
 description ENLACE_P2P_HACIA_SW-CORE-01
 ip address 192.168.10.137 255.255.255.252
 no shutdown
exit

! Ruta estatica de regreso hacia toda la red LAN corporativa
ip route 192.168.10.0 255.255.255.0 192.168.10.138

! Seguridad en consola y lineas VTY (solo SSHv2 desde Subred 5 - Gestion TI)
line console 0
 login local
 exec-timeout 5 0
 logging synchronous
exit

ip access-list standard SOLO_SOPORTE_TI
 permit 192.168.10.128 0.0.0.7
 deny any
exit
line vty 0 4
 access-class SOLO_SOPORTE_TI in
 transport input ssh
 login local
 exec-timeout 5 0
exit
end
write memory
```

### 3.2 Switch de Núcleo (`SW-CORE-01` — Catalyst 3650-24PS)

```cisco
enable
configure terminal
hostname SW-CORE-01
no ip domain-lookup
service password-encryption
ip domain-name centro-juegos.local
enable secret C3ntr0#Core2026!
username ti_admin privilege 15 secret Adm!nNet$2026#
crypto key generate rsa modulus 2048
ip ssh version 2

banner motd #
ACCESO RESTRINGIDO - CENTRO DE VIDEOJUEGOS (Art. 211 bis 1 CPF)
El acceso no autorizado a este equipo de red sera registrado y sancionado.
#

! Habilitar enrutamiento Capa 3 inter-VLAN
ip routing

vlan 10
 name ZONA_JUEGO
vlan 20
 name WIFI_INVITADOS
vlan 30
 name MOSTRADOR_ADMIN
vlan 40
 name SERVIDORES_SITE
vlan 50
 name GESTION_TI
vlan 99
 name NATIVA
vlan 999
 name PUERTOS_SIN_USO
exit

! Gateways (SVI) de las 5 VLANs operativas
interface vlan 10
 description GW_SUBRED1_ZONA_JUEGO
 ip address 192.168.10.1 255.255.255.192
 no shutdown
interface vlan 20
 description GW_SUBRED2_WIFI_INVITADOS
 ip address 192.168.10.65 255.255.255.224
 no shutdown
interface vlan 30
 description GW_SUBRED3_MOSTRADOR_ADMIN
 ip address 192.168.10.97 255.255.255.240
 no shutdown
interface vlan 40
 description GW_SUBRED4_SERVIDORES_SITE
 ip address 192.168.10.113 255.255.255.240
 no shutdown
interface vlan 50
 description GW_SUBRED5_GESTION_TI
 ip address 192.168.10.129 255.255.255.248
 no shutdown
exit

! Pool DHCP automatico para Red de Invitados Wi-Fi (Subred 2: .68 a .94)
ip dhcp excluded-address 192.168.10.65 192.168.10.67
ip dhcp pool POOL_WIFI_INVITADOS
 network 192.168.10.64 255.255.255.224
 default-router 192.168.10.65
 dns-server 8.8.8.8
exit

! Subred 6: Enlace Punto a Punto hacia RTR-EDGE-01
interface GigabitEthernet1/0/24
 no switchport
 description ENLACE_P2P_HACIA_RTR-EDGE-01
 ip address 192.168.10.138 255.255.255.252
 no shutdown
exit
ip route 0.0.0.0 0.0.0.0 192.168.10.137

! Enlaces troncales hacia SW-DIST-OP y SW-DIST-SITE
interface range GigabitEthernet1/0/1 - 2
 switchport mode trunk
 switchport trunk native vlan 99
 switchport trunk allowed vlan 10,20,30,40,50,99
 no shutdown
exit

! ACL 1: Zona de Juego (VLAN 10) bloqueada hacia Mostrador, Servidores y Gestion TI
ip access-list extended BLOQUEAR_JUEGOS_INTERNO
 deny ip 192.168.10.0 0.0.0.63 192.168.10.96 0.0.0.15
 deny ip 192.168.10.0 0.0.0.63 192.168.10.112 0.0.0.15
 deny ip 192.168.10.0 0.0.0.63 192.168.10.128 0.0.0.7
 permit ip any any
exit
interface vlan 10
 ip access-group BLOQUEAR_JUEGOS_INTERNO in
exit

! ACL 2: Red de Invitados Wi-Fi (VLAN 20) aislada de todas las subredes internas
ip access-list extended BLOQUEAR_INVITADOS_INTERNO
 deny ip 192.168.10.64 0.0.0.31 192.168.10.0 0.0.0.63
 deny ip 192.168.10.64 0.0.0.31 192.168.10.96 0.0.0.15
 deny ip 192.168.10.64 0.0.0.31 192.168.10.112 0.0.0.15
 deny ip 192.168.10.64 0.0.0.31 192.168.10.128 0.0.0.7
 permit ip any any
exit
interface vlan 20
 ip access-group BLOQUEAR_INVITADOS_INTERNO in
exit

! ACL 3: Mostrador/Admin (VLAN 30) accede a SRV-WEB-01 (.114), bloqueado a BD (.115 y .116)
ip access-list extended PROTEGER_SERVIDORES_BD
 deny ip 192.168.10.96 0.0.0.15 host 192.168.10.115
 deny ip 192.168.10.96 0.0.0.15 host 192.168.10.116
 permit ip any any
exit
interface vlan 30
 ip access-group PROTEGER_SERVIDORES_BD in
exit

! Seguridad en consola y lineas VTY (solo SSHv2 desde Subred 5)
line console 0
 login local
 exec-timeout 5 0
 logging synchronous
exit
ip access-list standard SOLO_SOPORTE_TI
 permit 192.168.10.128 0.0.0.7
 deny any
exit
line vty 0 15
 access-class SOLO_SOPORTE_TI in
 transport input ssh
 login local
 exec-timeout 5 0
exit
end
write memory
```

### 3.3 Switches de Distribución (`SW-DIST-OP` y `SW-DIST-SITE` — Catalyst 3560-24PS)

> **Para `SW-DIST-SITE`:** Usa exactamente este mismo bloque cambiando únicamente:
> - `hostname SW-DIST-SITE`
> - `ip address 192.168.10.132 255.255.255.248`

```cisco
enable
configure terminal
hostname SW-DIST-OP
no ip domain-lookup
service password-encryption
ip domain-name centro-juegos.local
enable secret C3ntr0#Core2026!
username ti_admin privilege 15 secret Adm!nNet$2026#
crypto key generate rsa modulus 2048
ip ssh version 2

banner motd #
ACCESO RESTRINGIDO - CENTRO DE VIDEOJUEGOS (Art. 211 bis 1 CPF)
El acceso no autorizado a este equipo de red sera registrado y sancionado.
#

vlan 10
 name ZONA_JUEGO
vlan 20
 name WIFI_INVITADOS
vlan 30
 name MOSTRADOR_ADMIN
vlan 40
 name SERVIDORES_SITE
vlan 50
 name GESTION_TI
vlan 99
 name NATIVA
vlan 999
 name PUERTOS_SIN_USO
exit

! IP de gestion SSHv2 en Subred 5 (SW-DIST-OP = .131 | SW-DIST-SITE = .132)
interface vlan 50
 ip address 192.168.10.131 255.255.255.248
 no shutdown
exit
ip default-gateway 192.168.10.129

interface GigabitEthernet0/1
 switchport trunk encapsulation dot1q
 switchport mode trunk
 switchport trunk native vlan 99
 switchport trunk allowed vlan 10,20,30,40,50,99
 no shutdown
interface FastEthernet0/1
 switchport trunk encapsulation dot1q
 switchport mode trunk
 switchport trunk native vlan 99
 switchport trunk allowed vlan 10,20,30,40,50,99
 no shutdown
exit

line console 0
 login local
 exec-timeout 5 0
 logging synchronous
exit
ip access-list standard SOLO_SOPORTE_TI
 permit 192.168.10.128 0.0.0.7
 deny any
exit
line vty 0 15
 access-class SOLO_SOPORTE_TI in
 transport input ssh
 login local
 exec-timeout 5 0
exit
end
write memory
```

### 3.4 Switch de Acceso 1 — Zona de Juego (`SW-ACC-JUEGOS` — Catalyst 2960-24TT)

```cisco
enable
configure terminal
hostname SW-ACC-JUEGOS
no ip domain-lookup
service password-encryption
ip domain-name centro-juegos.local
enable secret C3ntr0#Core2026!
username ti_admin privilege 15 secret Adm!nNet$2026#
crypto key generate rsa modulus 2048
ip ssh version 2

banner motd #
ACCESO RESTRINGIDO - CENTRO DE VIDEOJUEGOS (Art. 211 bis 1 CPF)
El acceso no autorizado a este equipo de red sera registrado y sancionado.
#

vlan 10
 name ZONA_JUEGO
vlan 50
 name GESTION_TI
vlan 99
 name NATIVA
vlan 999
 name PUERTOS_SIN_USO
exit

! Interfaz de gestion en Subred 5 (Gestion y Soporte TI - VLAN 50)
interface vlan 50
 ip address 192.168.10.133 255.255.255.248
 no shutdown
exit
ip default-gateway 192.168.10.129

! Seguridad en puerto fisico de Consola
line console 0
 login local
 exec-timeout 5 0
 logging synchronous
exit

! Restriccion de acceso remoto VTY solo por SSHv2 desde Subred 5
ip access-list standard SOLO_SOPORTE_TI
 permit 192.168.10.128 0.0.0.7
 deny any
exit
line vty 0 15
 access-class SOLO_SOPORTE_TI in
 transport input ssh
 login local
 exec-timeout 5 0
exit

! Puertos 1-16: 12 PCs Gamer + 4 Consolas con Port Security (sticky + shutdown)
interface range FastEthernet0/1 - 16
 switchport mode access
 switchport access vlan 10
 switchport port-security
 switchport port-security maximum 1
 switchport port-security mac-address sticky
 switchport port-security violation shutdown
 no shutdown
exit

! Puertos 17-24: 8 puertos libres apagados en VLAN 999
interface range FastEthernet0/17 - 24
 switchport mode access
 switchport access vlan 999
 shutdown
exit

! Enlace troncal hacia SW-DIST-OP
interface GigabitEthernet0/1
 switchport mode trunk
 switchport trunk native vlan 99
 switchport trunk allowed vlan 10,50,99
 no shutdown
exit
end
write memory
```

### 3.5 Switch de Acceso 2 — Local, Wi-Fi, Servidores y TI (`SW-ACC-LOCAL-SITE` — Catalyst 2960-24TT)

```cisco
enable
configure terminal
hostname SW-ACC-LOCAL-SITE
no ip domain-lookup
service password-encryption
ip domain-name centro-juegos.local
enable secret C3ntr0#Core2026!
username ti_admin privilege 15 secret Adm!nNet$2026#
crypto key generate rsa modulus 2048
ip ssh version 2

banner motd #
ACCESO RESTRINGIDO - CENTRO DE VIDEOJUEGOS (Art. 211 bis 1 CPF)
El acceso no autorizado a este equipo de red sera registrado y sancionado.
#

vlan 20
 name WIFI_INVITADOS
vlan 30
 name MOSTRADOR_ADMIN
vlan 40
 name SERVIDORES_SITE
vlan 50
 name GESTION_TI
vlan 99
 name NATIVA
vlan 999
 name PUERTOS_SIN_USO
exit

! Interfaz de gestion en Subred 5 (Gestion y Soporte TI - VLAN 50)
interface vlan 50
 ip address 192.168.10.134 255.255.255.248
 no shutdown
exit
ip default-gateway 192.168.10.129

line console 0
 login local
 exec-timeout 5 0
 logging synchronous
exit

ip access-list standard SOLO_SOPORTE_TI
 permit 192.168.10.128 0.0.0.7
 deny any
exit
line vty 0 15
 access-class SOLO_SOPORTE_TI in
 transport input ssh
 login local
 exec-timeout 5 0
exit

! Puertos 1-2: Subred 3 — Mostrador (POS-CAJA-01) y Gerencia (PC-ADMIN-01)
interface range FastEthernet0/1 - 2
 switchport mode access
 switchport access vlan 30
 switchport port-security
 switchport port-security maximum 1
 switchport port-security mac-address sticky
 switchport port-security violation shutdown
 no shutdown
exit

! Puerto 3: Subred 2 — Punto de Acceso Wi-Fi Invitados (AP-WIFI-01)
interface FastEthernet0/3
 switchport mode access
 switchport access vlan 20
 no shutdown
exit

! Puertos 4-6: Subred 4 — Granja de Servidores (Web, SQL Server y PostgreSQL)
interface range FastEthernet0/4 - 6
 switchport mode access
 switchport access vlan 40
 switchport port-security
 switchport port-security maximum 1
 switchport port-security mac-address sticky
 switchport port-security violation shutdown
 no shutdown
exit

! Puerto 7: Subred 5 — Estacion de Soporte Tecnico TI (PC-TI-SOPORTE-01)
interface FastEthernet0/7
 switchport mode access
 switchport access vlan 50
 switchport port-security
 switchport port-security maximum 1
 switchport port-security mac-address sticky
 switchport port-security violation shutdown
 no shutdown
exit

! Puertos 8-24: 17 puertos libres apagados en VLAN 999
interface range FastEthernet0/8 - 24
 switchport mode access
 switchport access vlan 999
 shutdown
exit

! Enlace troncal hacia SW-DIST-SITE
interface GigabitEthernet0/1
 switchport mode trunk
 switchport trunk native vlan 99
 switchport trunk allowed vlan 20,30,40,50,99
 no shutdown
exit
end
write memory
```

---

## Paso 4: Configurar las IPs en las Estaciones y Servidores

En cada equipo → pestaña **Desktop** → **IP Configuration** → **Static** (excepto el Smartphone/Laptop de invitados, que usa **DHCP**):

| Equipo | Subred / VLAN | IPv4 Address | Subnet Mask | Default Gateway |
| :--- | :--- | :--- | :--- | :--- |
| `PC-01` a `PC-06` | Subred 1 (VLAN 10) | `192.168.10.11` – `.16` | `255.255.255.192` | `192.168.10.1` |
| `PC-07` a `PC-12` | Subred 1 (VLAN 10) | `192.168.10.17` – `.22` | `255.255.255.192` | `192.168.10.1` |
| `XBOX-01` y `XBOX-02` | Subred 1 (VLAN 10) | `192.168.10.31` – `.32` | `255.255.255.192` | `192.168.10.1` |
| `PS5-01` y `PS5-02` | Subred 1 (VLAN 10) | `192.168.10.41` – `.42` | `255.255.255.192` | `192.168.10.1` |
| `Smartphone / Laptop` | Subred 2 (VLAN 20) | **DHCP** (`192.168.10.68`–`.94`) | `255.255.255.224` | `192.168.10.65` |
| `POS-CAJA-01` | Subred 3 (VLAN 30) | `192.168.10.98` | `255.255.255.240` | `192.168.10.97` |
| `PC-ADMIN-01` | Subred 3 (VLAN 30) | `192.168.10.99` | `255.255.255.240` | `192.168.10.97` |
| `SRV-WEB-01` | Subred 4 (VLAN 40) | `192.168.10.114` | `255.255.255.240` | `192.168.10.113` |
| `SRV-DB-MSSQL` | Subred 4 (VLAN 40) | `192.168.10.115` | `255.255.255.240` | `192.168.10.113` |
| `SRV-DB-PGSQL` | Subred 4 (VLAN 40) | `192.168.10.116` | `255.255.255.240` | `192.168.10.113` |
| `PC-TI-SOPORTE-01` | Subred 5 (VLAN 50) | `192.168.10.130` | `255.255.255.248` | `192.168.10.129` |

*(En `AP-WIFI-01` → pestaña **Config** → **Port 1** puedes dejar el SSID por defecto o nombrarlo `Invitados_CentroJuegos` y conectar el `Smartphone` a ese SSID para que reciba IP automática en `192.168.10.68`–`.94`).*

---

## Paso 5: Pruebas de Verificación antes de Guardar `red_centro_videojuegos.pkt`

1. **Caja → Servidor Web (DEBE funcionar):** Desde `POS-CAJA-01` ejecuta `ping 192.168.10.114` → `Reply from...` ✅
2. **Caja → Servidores de BD (DEBE estar bloqueado):** Desde `POS-CAJA-01` ejecuta `ping 192.168.10.115` (SQL Server) y `ping 192.168.10.116` (PostgreSQL) → `Destination host unreachable` ✅ *(solo `SRV-WEB-01` les llega directamente).*
3. **Zona de Juego → Servidor Web (DEBE estar bloqueado) y → Router (DEBE responder):** Desde `PC-01` ejecuta `ping 192.168.10.114` → `Destination host unreachable` ✅; luego `ping 192.168.10.137` → `Reply from...` ✅.
4. **Wi-Fi Invitados (DHCP + Aislamiento):** Verifica que el `Smartphone` recibió IP entre `192.168.10.68` y `.94`, que `ping 192.168.10.137` responde ✅ y que `ping 192.168.10.98` (Caja) o `.114` (Web) falla ✅.
5. **Administración SSHv2 desde Soporte TI:** Desde `PC-TI-SOPORTE-01` ejecuta `ssh -l ti_admin 192.168.10.133` (contraseña `Adm!nNet$2026#`) → entra a `SW-ACC-JUEGOS` mostrando el `banner motd` ✅ *(y `telnet 192.168.10.133` es rechazado ✅).*
6. **Port Security (Prueba de Intruso):** Después de hacer un `ping` desde `PC-01` para que `Fa0/1` aprenda su MAC vía `sticky`, desconecta `PC-01`, conecta una `Laptop` nueva en `Fa0/1` y haz un `ping` → el puerto se apaga en **ROJO** (`err-disabled`) automáticamente ✅.
7. **Auditoría CLI (Tabla 4.14):** En `SW-ACC-JUEGOS` ejecuta `show port-security`, `show port-security address`, `show ip ssh` y `show vlan brief`.
8. **Guardar:** `File` → `Save As` → **`red_centro_videojuegos.pkt`**.
