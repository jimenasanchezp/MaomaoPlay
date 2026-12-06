<div align="center">
  <img src="./MaomaoPlay.Web/wwwroot/img/logo_maomao.jpg" alt="Maomao Play Gaming Center" width="140" />
  <h1>Maomao Play — Gaming Center &amp; Esports Lounge</h1>
  <p><strong>Proyecto Integrador Multiasignatura · Tecnológico Nacional de México (TecNM)</strong><br />
  Instituto Tecnológico Superior de Monclova</p>

  <p>
    <img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 10" />
    <img src="https://img.shields.io/badge/SQL%20Server-2022-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white" alt="SQL Server 2022" />
    <img src="https://img.shields.io/badge/PostgreSQL-Multi--SGBD-4169E1?style=flat-square&logo=postgresql&logoColor=white" alt="PostgreSQL" />
    <img src="https://img.shields.io/badge/Cisco%20Packet%20Tracer-LAN%20%2F%20VLAN-1BA0D7?style=flat-square&logo=cisco&logoColor=white" alt="Cisco Packet Tracer" />
  </p>

  <p>
    <a href="./README/Proyecto_Integrador.pdf">📄 Documento Maestro (PDF · APA 7)</a> ·
    <a href="./Proyecto%20Integrador%20Presentación.pdf">📊 Presentación Ejecutiva (PDF)</a> ·
    <a href="./README/practica_red_maomao_play.mp4">🎬 Video Práctica de Red (MP4)</a>
  </p>
</div>

---

## Descripción del Proyecto
Plataforma integral para la gestión operativa, financiera, de red y normativa de **Maomao Play Gaming Center**. El proyecto unifica el desarrollo de una aplicación web en **ASP.NET Core MVC (.NET 10)**, una base de datos relacional normalizada hasta **BCNF** de **22 tablas** en arquitectura **Multi-SGBD** con conmutación en caliente (*Hot Swap* entre Microsoft SQL Server 2022 y PostgreSQL), una infraestructura LAN segmentada mediante VLSM/VLAN y el marco jurídico-contractual aplicable en México.

### Equipo y Asignaturas
| Rol / Asignatura | Detalle |
| :--- | :--- |
| **Institución** | Tecnológico Nacional de México (TecNM) — **Instituto Tecnológico Superior de Monclova** (Equipo 7) |
| **Submódulo A (50 %)** | **Carolina Sustaita de Luna** (`i24050020`) — Hardware, Videojuegos, Tarifas, Rentas y Soporte Técnico (11 tablas) |
| **Submódulo B (50 %)** | **Jimena Monzerrat Sanchez Palos** (`i24050019`) — Clientes, Punto de Venta (POS), Finanzas y Seguridad RBAC (11 tablas) |
| **AMSI** *(IFE-1005)* | Análisis y Modelado de Sistemas de Información — **Prof. Mayela Valadez Zamarrón** |
| **FBD** *(AEF-1031)* | Fundamentos de Base de Datos — **Prof. Rubén Miguel Riojas Rodríguez** |
| **RC** *(IFD-1020)* | Redes de Computadoras — **Prof. Javier Martínez Campos** |
| **TLI** *(IFR-1024)* | Taller de Legislación Informática — **Prof. Carmina González** |

---

## Stack Tecnológico y Arquitectura
- **Aplicación Web y Pruebas:** ASP.NET Core MVC (`.NET 10`), Entity Framework Core (`MaomaoPlay.Web`) y pruebas de integración/seguridad con **xUnit** (`MaomaoPlay.Tests`).
- **Bases de Datos (Multi-SGBD + *Hot Swap*):** Microsoft SQL Server 2022 y PostgreSQL (22 tablas en BCNF, 0 % de tablas huérfanas).
- **Seguridad Criptográfica y RBAC:** `PBKDF2-HMAC-SHA512` (100,000 iteraciones + *salt* CSPRNG de 32 bytes) y `BCrypt` (factor de costo 12), protección anti-enumeración, bloqueo progresivo ante fuerza bruta y bitácora inmutable.
- **Infraestructura de Red:** Cisco Packet Tracer (modelo jerárquico de 3 capas, VLSM, VLANs, Port Security, VTY y cableado estructurado ANSI/TIA/EIA-568-B).
- **Interfaces UI y Diagramas:** [`stitch_maomao_play_gaming_center_ui/`](https://github.com/jimenasanchezp/MaomaoPlay/tree/main/stitch_maomao_play_gaming_center_ui) · [`diagramas_presentacion/`](https://github.com/jimenasanchezp/MaomaoPlay/tree/main/diagramas_presentacion)

```text
MaomaoPlay/
├── MaomaoPlay.Web/                                       # Aplicación web ASP.NET Core MVC (.NET 10)
├── MaomaoPlay.Tests/                                     # Suite de pruebas automatizadas (xUnit)
├── MaomaoPlay.sln                                        # Solución .NET 10
├── README/                                               # Documentación oficial exportada en PDF y video
│   ├── Proyecto_Integrador.pdf                             # Documento maestro completo (APA 7)
│   ├── Capitulo_1_Fundamentacion_y_Metodologia.pdf       # Capítulo I
│   ├── Capitulo_2_AMSI.pdf                               # Capítulo II
│   ├── Capitulo_3_Diseno_y_Normalizacion_FBD.pdf         # Capítulo III
│   ├── Capitulo_4_Infraestructura_de_Red_RC.pdf          # Capítulo IV
│   ├── Capitulo_5_Implementacion_Multi_SGBD_FBD.pdf      # Capítulo V
│   ├── Capitulo_6_Gestion_Normativa_TLI.pdf              # Capítulo VI
│   ├── Guia_Armado_Cisco_Packet_Tracer.pdf               # Guía de armado de red (PDF)
│   └── practica_red_maomao_play.mp4                      # Video práctica de red (MP4 via Git LFS)
├── stitch_maomao_play_gaming_center_ui/                  # Prototipos / Mockups de interfaz
├── diagramas_presentacion/                               # Diagramas de la presentación
├── Proyecto Integrador Presentación.pdf                  # Presentación ejecutiva (Slides en PDF)
├── maomao_sqlserver_v2.sql                               # Anexo A: Script DDL/DML SQL Server
├── maomao_postgresql_v2.sql                              # Anexo A: Script DDL/DML PostgreSQL
├── topologia_proyecto-integrador_centro-videojuegos.pkt  # Anexo B: Simulación Cisco Packet Tracer
├── guia_armado_packet_tracer.md                          # Guía paso a paso de la topología
├── diccionario_datos.xlsx                                # Diccionario de datos (22 tablas)
├── subir_postgresql.bat                                  # Script de carga rápida PostgreSQL
├── iniciar_servidor_red.bat                              # Script de arranque del servidor/app
└── diagrama_*.png / .md                                  # Diagramas ER, red y autenticación
```

---

## Puesta a Punto e Instalación (Anexos A, B y C)

### 1. Base de Datos (Anexo A)
* **SQL Server:** Ejecutar [`maomao_sqlserver_v2.sql`](./maomao_sqlserver_v2.sql) en SSMS o `sqlcmd`.
* **PostgreSQL:** Ejecutar [`subir_postgresql.bat`](./subir_postgresql.bat) o importar [`maomao_postgresql_v2.sql`](./maomao_postgresql_v2.sql).
* **Diccionario de datos:** Disponible en [`diccionario_datos.xlsx`](./diccionario_datos.xlsx) y en [Google Sheets](https://docs.google.com/spreadsheets/d/1X0UpakYCiQ1z50lgNlwNyvkDq5x3CHVPNxKhl7mT04E).

### 2. Aplicación Web y Pruebas (Anexo C)
1. Verificar requisitos previos (`.NET 10 SDK` y motor SQL Server o PostgreSQL activo).
2. Configurar las cadenas de conexión en [`MaomaoPlay.Web/`](https://github.com/jimenasanchezp/MaomaoPlay/tree/main/MaomaoPlay.Web).
3. Iniciar la aplicación con [`iniciar_servidor_red.bat`](./iniciar_servidor_red.bat) (o `dotnet run` dentro de [`MaomaoPlay.Web/`](https://github.com/jimenasanchezp/MaomaoPlay/tree/main/MaomaoPlay.Web)).
4. Ejecutar la suite de pruebas automatizadas con `dotnet test` sobre [`MaomaoPlay.Tests/`](https://github.com/jimenasanchezp/MaomaoPlay/tree/main/MaomaoPlay.Tests).

### 3. Simulación de Red y Video Demostrativo (Anexo B)
* Abrir [`topologia_proyecto-integrador_centro-videojuegos.pkt`](./topologia_proyecto-integrador_centro-videojuegos.pkt) en **Cisco Packet Tracer**.
* Consultar la guía paso a paso en [`Guia_Armado_Cisco_Packet_Tracer.pdf`](./README/Guia_Armado_Cisco_Packet_Tracer.pdf) o [`guia_armado_packet_tracer.md`](./guia_armado_packet_tracer.md).
* Ver demostración completa (VLAN + Servidor + SQL Server/PostgreSQL): [🎬 `practica_red_maomao_play.mp4`](./README/practica_red_maomao_play.mp4).

---

## Documentación por Módulo y Asignatura

| Módulo / Materia | Alcance principal | Documento PDF | Recursos en Repo |
| :--- | :--- | :--- | :--- |
| **Fundamentación** *(Cap. I)* | Diagnóstico, justificación, objetivos y matriz de deslinde 50/50 | [`Capitulo_1_Fundamentacion_y_Metodologia.pdf`](./README/Capitulo_1_Fundamentacion_y_Metodologia.pdf) | [`capitulo_1_fundamentacion.md`](./capitulo_1_fundamentacion.md) |
| **AMSI** *(Cap. II)* | RF/RNF, casos de uso, autenticación segura, UML y mockups | [`Capitulo_2_AMSI.pdf`](./README/Capitulo_2_AMSI.pdf) | [`capitulo_2_amsi.md`](./capitulo_2_amsi.md) · [`flujo_autenticacion_segura_v2.png`](./flujo_autenticacion_segura_v2.png) |
| **FBD — Diseño** *(Cap. III)* | Modelo EER, esquema relacional, normalización 1FN–BCNF y álgebra relacional | [`Capitulo_3_Diseno_y_Normalizacion_FBD.pdf`](./README/Capitulo_3_Diseno_y_Normalizacion_FBD.pdf) | [`diagrama_er.png`](./diagrama_er.png) · [`diagrama_er.md`](./diagrama_er.md) |
| **Redes (RC)** *(Cap. IV)* | Arquitectura jerárquica, VLSM, cableado SITE y seguridad (Port Security/VTY) | [`Capitulo_4_Infraestructura_de_Red_RC.pdf`](./README/Capitulo_4_Infraestructura_de_Red_RC.pdf) | [`capitulo_4_redes.md`](./capitulo_4_redes.md) · [`diagrama_jerarquico_subredes.png`](./diagrama_jerarquico_subredes.png) |
| **FBD — Multi-SGBD** *(Cap. V)* | Implementación SQL Server vs. PostgreSQL, *Hot Swap* y pruebas criptográficas | [`Capitulo_5_Implementacion_Multi_SGBD_FBD.pdf`](./README/Capitulo_5_Implementacion_Multi_SGBD_FBD.pdf) | [`capitulo_5_implementacion_fbd.md`](./capitulo_5_implementacion_fbd.md) |
| **TLI — Normativa** *(Cap. VI)* | Art. 16 Const., Aviso de Privacidad, SLA, EULA/SaaS, INDAUTOR y delitos | [`Capitulo_6_Gestion_Normativa_TLI.pdf`](./README/Capitulo_6_Gestion_Normativa_TLI.pdf) | [`capitulo_6_tli.md`](./capitulo_6_tli.md) |

<details>
<summary>Ver Matriz de deslinde (11 tablas Carolina Sustaita / 11 tablas Jimena Sanchez — 22 tablas totales)</summary>

* **Submódulo A — Carolina Sustaita de Luna (11 tablas · Hardware, Videojuegos, Tarifas, Rentas y Soporte Técnico):**
  * *Hardware, Videojuegos y Tarifas (7):* `tbl_cat_tipos_equipo`, `tbl_cat_estatus_equipo`, `tbl_cat_categorias_juego`, `tbl_equipos`, `tbl_juegos`, `tbl_tarifas_tiempo`, `tbl_equipo_juegos`.
  * *Operación de Rentas y Soporte Técnico (4):* `tbl_cat_estatus_renta`, `tbl_rentas_tiempo`, `tbl_mantenimiento`, `tbl_reportes_danos`.
* **Submódulo B — Jimena Monzerrat Sanchez Palos (11 tablas · Clientes, POS, Finanzas y Seguridad RBAC):**
  * *Seguridad RBAC y Auditoría (5):* `tbl_roles`, `tbl_permisos`, `tbl_usuarios_empleados`, `tbl_rol_permisos`, `tbl_bitacora_accesos`.
  * *Clientes, Punto de Venta (POS) y Finanzas (6):* `tbl_cat_metodos_pago`, `tbl_clientes`, `tbl_productos`, `tbl_ventas`, `tbl_pagos`, `tbl_detalle_venta`.

</details>

---

## Roadmap (Trabajo a Futuro)
- [ ] Integración de pasarela de pagos en línea para recargas y reservaciones.
- [ ] Monitoreo automatizado en tiempo real de estaciones mediante SNMP/telemetría.
- [ ] Empaquetado con Docker Compose para despliegue reproducible del backend y PostgreSQL.

## Documentación Académica Completa
Las conclusiones formales y el listado íntegro de fuentes en formato **APA 7.ª edición** se encuentran consolidados en el documento maestro:
- 📄 [`Proyecto_Integrador.pdf`](./README/Proyecto_Integrador.pdf)
