# CAPÍTULO VI: GESTIÓN NORMATIVA, JURÍDICA Y CONTRACTUAL (TLI)
**Proyecto Integrador "Maomao Play" — Gaming Center & Esports Lounge**  
**Asignatura:** Taller de Legislación Informática (IFR-1024)

> **NOTA DE ALCANCE ACADÉMICO Y ÉTICA PROFESIONAL:**  
> Este capítulo reúne los documentos legales, contratos, cláusulas y análisis normativos desarrollados para el sistema **Maomao Play** conforme a los planes de estudio del Tecnológico Nacional de México (TecNM). Todos los instrumentos se apegan a las leyes mexicanas vigentes y sirven como modelo legal funcional; sin embargo, en un entorno comercial definitivo se recomienda la validación complementaria de un Licenciado en Derecho con cédula profesional.

---

## 6.1 Protección de datos personales, fundamento del Art. 16 Constitucional y Aviso de Privacidad

Este apartado clasifica los datos de clientes y empleados almacenados en las 22 tablas del sistema, fundamenta la obligación legal de protegerlos bajo la Constitución Mexicana y presenta el Aviso de Privacidad oficial que se exhibe en el mostrador para operar con total transparencia y evitar sanciones de la autoridad.

### 6.1.1 Inventario de Datos Personales en el Sistema de "Maomao Play"

Siguiendo el principio de **proporcionalidad** (pedir únicamente los datos indispensables para operar, según el Artículo 13 de la *Ley Federal de Protección de Datos Personales en Posesión de los Particulares* —**LFPDPPP**—), el sistema de Maomao Play fue diseñado bajo el esquema de *Privacidad desde el Diseño*. Esto significa que el software solo recolecta información necesaria para cobrar, rentar máquinas y controlar accesos.

La siguiente tabla resume qué datos se guardan en las bases de datos (**PostgreSQL** y **Microsoft SQL Server**) y para qué se usa cada uno:

| Tabla en la Base de Datos | Datos Capturados | Categoría Legal (LFPDPPP) | Nivel de Riesgo | ¿Para qué se utiliza en el negocio? |
| :--- | :--- | :--- | :--- | :--- |
| **`tbl_clientes`** | `gamertag`, `nombre_completo`, `telefono`, `correo_electronico`, `fecha_registro`, `horas_totales_jugadas`, `puntos_lealtad`, `acepto_aviso_privacidad` | **Identificación y Contacto** *(Art. 3, fracc. V LFPDPPP)* | **Medio (Estándar)** *(Requiere resguardo administrativo y técnico)* | Crear la cuenta del jugador, asignar consolas/PCs en `tbl_rentas_tiempo`, acumular puntos de fidelidad, enviar tickets electrónicos, comprobar la aceptación del aviso de privacidad y vincular reportes de daños si descompone algún periférico (`tbl_reportes_danos`). |
| **`tbl_usuarios_empleados`** | `nombre_usuario`, `nombre_completo`, `correo_institucional`, `password_hash`, `password_salt`, `ultimo_login`, `id_rol` | **Datos Laborales y Credenciales de Seguridad** | **Alto (Confidencial)** | Controlar qué pantallas puede abrir cada empleado mediante permisos (**RBAC** - Control de Acceso Basado en Roles) y saber quién cobró cada venta (`tbl_ventas`) o realizó mantenimiento (`tbl_mantenimiento`). |
| **`tbl_bitacora_accesos`** | `id_usuario`, `direccion_ip`, `evento`, `fecha_hora`, `detalles` | **Datos Técnicos y Auditoría Forense** | **Alto (Solo Auditoría)** | Registrar automáticamente cada inicio y cierre de sesión, bloqueos por intentos fallidos y cierres de turno, sirviendo como evidencia digital legal en caso de fraudes o hackeos. |
| **`tbl_pagos`** *(enlace con `tbl_ventas` y `tbl_cat_metodos_pago`)* | `id_metodo_pago`, `monto_pagado`, `cambio_entregado`, `numero_operacion_voucher`, `fecha_pago` | **Datos Financieros y Transaccionales** | **Alto (Patrimonial)** *(Riesgo controlado: no se guardan números de tarjeta ni CVV)* | Registrar cómo liquidó el cliente su cuenta (efectivo, tarjeta o transferencia SPEI), cuadrar el corte de caja diario y atender dudas sobre pagos con tarjeta bancaria mediante el folio de autorización (`numero_operacion_voucher`). |
| **`tbl_reportes_danos`** | `id_cliente`, `id_equipo`, `periferico_afectado`, `descripcion_dano`, `monto_cobrado`, `es_pagado` | **Obligaciones Civiles y Patrimoniales** | **Medio-Alto** | Documentar mandos, audífonos o pantallas rotas por clientes en el local, determinando el costo de reparación y respaldando el cobro formal del daño. |

> **Declaración de Exclusión de Datos Sensibles:** El sistema de **Maomao Play NO solicita ni almacena datos sensibles** (origen étnico, estado de salud, religión, preferencias políticas o sexuales, según el Art. 3, fracc. VI de la LFPDPPP).

---

### 6.1.2 Fundamentación Legal Mexicana: Artículo 16 Constitucional y LFPDPPP

#### A) Artículo 16 Constitucional (Párrafo Segundo)
La máxima protección legal de la privacidad en México surge del **Artículo 16 de la Constitución Política de los Estados Unidos Mexicanos (CPEUM)**, que establece:

> *"Toda persona tiene derecho a la protección de sus datos personales, al acceso, rectificación y cancelación de los mismos, así como a manifestar su oposición, en los términos que fije la ley..."*

Este mandato obliga a **Maomao Play** a respetar los llamados **Derechos ARCO**, que permiten a cualquier cliente (`tbl_clientes`) o empleado (`tbl_usuarios_empleados`) solicitar en cualquier momento:
1. **Acceso (Art. 23 LFPDPPP):** Saber qué datos personales tiene el negocio sobre él y para qué los utiliza.
2. **Rectificación (Art. 24 LFPDPPP):** Corregir o actualizar sus datos (como un teléfono o correo nuevo) si están equivocados.
3. **Cancelación (Arts. 25 y 26 LFPDPPP):** Pedir que se borren sus datos de la base de datos cuando ya no use el servicio, pasando primero por un periodo de bloqueo para aclarar posibles adeudos.
4. **Oposición (Art. 27 LFPDPPP):** Negarse a que sus datos se utilicen para fines secundarios (como recibir publicidad de torneos o promociones).

#### B) Los 8 Principios Legales de Protección de Datos en "Maomao Play"
Conforme al Artículo 6 de la LFPDPPP y el Artículo 9 de su Reglamento, el sistema cumple con los 8 principios rectores de la ley:
* **Licitud (Art. 7):** Se recaban datos de manera honesta y transparente, sin engaños.
* **Consentimiento (Arts. 8 y 9):** El cliente autoriza el uso de sus datos marcando la casilla obligatoria `acepto_aviso_privacidad` al momento de registrarse en `tbl_clientes`.
* **Información (Arts. 15 y 16):** Se entrega el Aviso de Privacidad en físico en mostrador y en pantalla digital antes de capturar los datos.
* **Calidad (Art. 11):** La base de datos valida formatos limpios y valores únicos para evitar registros falsos o duplicados.
* **Finalidad (Arts. 12 y 13):** Los datos se usan estrictamente para operar el local (rentas de tiempo, cafetería y puntos de lealtad).
* **Lealtad (Art. 7):** Se protege la confianza del cliente; jamás se comercializa su información.
* **Proporcionalidad (Art. 13):** Solo se piden datos básicos (nombre, gamertag y teléfono); jamás se solicitan datos excesivos como CURP o huellas digitales.
* **Responsabilidad (Art. 14):** La gerencia implementa contraseñas cifradas, bitácoras de auditoría y controles de red para responder formalmente ante la ley.

---

### 6.1.3 Aviso de Privacidad Integral de "Maomao Play"

A continuación se reproduce el documento oficial que informa a los usuarios cómo se cuida su privacidad:

```markdown
================================================================================
                        AVISO DE PRIVACIDAD INTEGRAL
                 MAOMAO PLAY — GAMING CENTER & ESPORTS LOUNGE
================================================================================

1. ¿QUIÉN ES EL RESPONSABLE DE TUS DATOS?
Operadora de Entretenimiento Digital Maomao Play, S.A. de C.V. ("MAOMAO PLAY"),
con domicilio en Av. Tecnológico N.° 404, Local B-12, Col. Centro, C.P. 76000,
es el responsable directo de proteger y tratar con seguridad los datos
personales que nos proporciones en nuestro establecimiento o sistema web.

2. ¿QUÉ DATOS PERSONALES RECABAMOS?
En nuestro mostrador o sistema de registro solicitamos los siguientes datos:
  a) Identificación: Nombre completo y alias o pseudónimo de jugador (Gamertag).
  b) Contacto: Número de teléfono celular o fijo y, si lo deseas, correo electrónico.
  c) Datos de pago: Forma de liquidación (efectivo, tarjeta de débito/crédito o
     SPEI), monto cobrado y folio de voucher bancario. (MAOMAO PLAY NO guarda
     números de tarjeta bancaria, claves CVV ni fechas de vencimiento).
  d) Datos operativos y seguridad: Historial de tiempo jugado, puntos de lealtad,
     reportes de daños a controles y grabaciones del circuito cerrado de televisión
     (CCTV) para la seguridad de todos dentro del local.

MAOMAO PLAY NO solicita datos personales sensibles (salud, religión, política, etc.).

3. ¿PARA QUÉ UTILIZAMOS TUS DATOS?

A) FINALIDADES OBLIGATORIAS (Indispensables para darte el servicio):
   1. Crear tu cuenta de jugador y asignarte tu Gamertag en el sistema.
   2. Controlar y cronometrar tu tiempo de renta en las 12 PCs Gamer y 4 consolas.
   3. Cobrar los productos consumidos en la cafetería (Snack Bar) y darte tu ticket.
   4. Sumar tus horas de juego y puntos de recompensa ("Puntos Maomao Play").
   5. Cuidar el equipo y, en caso de maltrato o rotura de controles o audífonos,
      aclarar responsabilidades para la reparación del daño.
   6. Garantizar la seguridad de las personas mediante las cámaras de videovigilancia.

B) FINALIDADES SECUNDARIAS (Opcionales para consentir al cliente):
   1. Avisarte por correo o WhatsApp sobre torneos de Esports y promociones.
   2. Realizar encuestas rápidas de satisfacción para mejorar los servicios.

4. ¿QUÉ PASA SI NO QUIERES RECIBIR PUBLICIDAD?
Puedes pedirle al cajero en cualquier momento que no te envíe mensajes promocionales,
o enviar un correo a: privacidad@maomaoplay.mx. Esto no afectará de ninguna forma tu
derecho a jugar o comprar en nuestro local.

5. ¿COMPARTIMOS TUS DATOS CON TERCEROS?
Tus datos NO se venden, rentan ni transfieren a terceras empresas sin tu permiso. Solo
se comparten cuando una ley o una orden de un juez lo exija formalmente, o para
procesar transacciones de pago con terminales bancarias.

6. ¿CÓMO PUEDES EJERCER TUS DERECHOS ARCO (ACCESO, RECTIFICACIÓN, CANCELACIÓN Y OPOSICIÓN)?
Puedes solicitar conocer qué datos tenemos de ti, corregir errores, pedir que los
borremos o limitar su uso. Solo necesitas entregar una solicitud por escrito en el
mostrador del local o enviarla a: privacidad@maomaoplay.mx, acompañada de tu
identificación oficial (INE o credencial escolar).
Te responderemos formalmente en un plazo máximo de 20 días hábiles.

7. SEGURIDAD DE TUS DATOS
Tus datos se almacenan en servidores seguros con contraseñas cifradas, permisos
restringidos a empleados y redes protegidas contra intrusos.

8. CAMBIOS AL AVISO DE PRIVACIDAD
Cualquier cambio a este aviso se publicará en nuestro mostrador y en las pantallas
principales de inicio de sesión de Maomao Play.

9. TU CONSENTIMIENTO
Al registrarte en mostrador y confirmar tu alta (marcando la casilla electrónica de
`acepto_aviso_privacidad`), reconoces que leíste y autorizas el tratamiento de tus
datos conforme a este aviso.

Última actualización: 14 de noviembre de 2026.
================================================================================
```

---

## 6.2 Justificación técnico-legal de la criptografía obligatoria

Esta sección explica por qué aplicar contraseñas cifradas y seguridad de red no es una opción de los desarrolladores, sino una obligación exigida por la ley mexicana para proteger a la empresa y a los clientes contra robos informáticos y sanciones gubernamentales.

### 6.2.1 El Deber Legal de Cuidar la Información (Art. 19 y 21 LFPDPPP)

La legislación mexicana impone a las empresas el **Principio de Seguridad y Deber de Confidencialidad**:
* **Artículo 19 de la LFPDPPP:** Obliga al negocio a usar medidas técnicas y administrativas actualizadas para que nadie pueda alterar, perder o robar datos personales.
* **Artículo 21 de la LFPDPPP:** Exige a empleados y gerentes guardar absoluta confidencialidad sobre la información que manejan, incluso después de renunciar.
* **Artículos 57 a 62 del Reglamento de la LFPDPPP:** Ordenan tener contraseñas seguras, cuentas individuales por empleado y bitácoras de auditoría.
* **Artículo 63 de la LFPDPPP:** Sanciona con multas muy altas a los negocios que sufran hackeos por negligencia o descuido en sus sistemas.

---

### 6.2.2 Prohibición de Contraseñas en Texto Plano

Guardar contraseñas en texto claro (palabras normales legibles en la base de datos) viola directamente la ley por tres razones prácticas:
1. **Desactualización tecnológica:** Las tarjetas de video modernas (como las RTX 4070 de las PCs de Maomao Play) pueden descifrar contraseñas débiles en segundos si no tienen algoritmos robustos.
2. **Exposición ante robos:** Si un empleado desleal o un hacker roba una copia de la base de datos y las claves están en texto claro, sabría de inmediato las contraseñas de todos los cajeros y administradores.
3. **Culpabilidad legal inmediata:** Ante una auditoría del INAI o un juicio penal, tener contraseñas sin cifrar se califica como negligencia grave de la empresa.

---

### 6.2.3 La Solución en Maomao Play: Hashing con Salt Único (`tbl_usuarios_empleados`)

Para cumplir la ley y las guías internacionales de **OWASP** (*Open Web Application Security Project*), la tabla `tbl_usuarios_empleados` se construyó con protección matemática avanzada:

```sql
-- Estructura de cuentas de empleados protegidas contra hackeos
CREATE TABLE tbl_usuarios_empleados (
    id_usuario SERIAL PRIMARY KEY,
    id_rol INT NOT NULL REFERENCES tbl_roles(id_rol),
    nombre_usuario VARCHAR(30) NOT NULL UNIQUE,
    nombre_completo VARCHAR(100) NOT NULL,
    correo_institucional VARCHAR(100) NOT NULL UNIQUE,
    password_hash VARCHAR(128) NOT NULL, -- Código matemático irreversible
    password_salt VARCHAR(64) NOT NULL,  -- Clave aleatoria secreta única por usuario
    es_activo BOOLEAN NOT NULL DEFAULT TRUE,
    ultimo_login TIMESTAMP NULL,
    fecha_creacion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

#### ¿Cómo funciona de manera sencilla?
1. **Algoritmos PBKDF2-HMAC-SHA512 y BCrypt (costo 12):** En lugar de guardar la palabra escrita por el usuario, el sistema la somete a una función de derivación criptográfica irreversible. Aunque un intruso tenga el código resultante (`password_hash`), no puede volver a convertirlo en la contraseña original.
2. **Salt único (`password_salt`):** A cada empleado se le asigna una cadena secreta y aleatoria generada al azar. Si dos cajeros usan por casualidad la misma contraseña (por ejemplo, `Gamer2026`), sus códigos resultantes en la base de datos serán completamente diferentes. Esto inutiliza los ataques automáticos con listas de contraseñas precalculadas (*Tablas Arcoíris*).

---

### 6.2.4 Medidas de Seguridad Multicapa (Reglamento LFPDPPP)

La protección del sistema opera en varias capas conectadas entre sí:

| Nivel de Seguridad | Control Implementado en Maomao Play | ¿Cómo opera técnicamente? | ¿Cómo protege legalmente al negocio? |
| :--- | :--- | :--- | :--- |
| **Cifrado en la red** | **TLS 1.3 / Conexiones Cifradas** | Todo lo que viaja entre el monitor de mostrador y el servidor en el SITE viaja codificado. | Evita que alguien intercepte datos bancarios o de clientes leyendo los cables de red. |
| **Administración remota segura** | **SSHv2 en lugar de Telnet** | Los conmutadores (*switches*) solo se configuran mediante canales con clave cifrada. | Impide que jugadores o intrusos tomen control de los equipos de red del local. |
| **Aislamiento de red (VLSM)** | **Subredes separadas por zonas** | La red se divide en zonas aisladas: Gamers (PCs/consolas), Mostrador (cobro), Cámaras (CCTV) y SITE (servidor). | Una persona sentada en una PC Gamer no puede ver ni enviar paquetes al servidor de base de datos donde están las 22 tablas. |
| **Protección física de puertos** | **Port Security con MAC Sticky** | El conmutador reconoce el código de fábrica (dirección MAC) de cada consola o PC registrada en `tbl_equipos`. | Si un usuario desconecta el cable de red de una consola para conectar su propia laptop, el puerto se apaga de inmediato (`shutdown`). |
| **Permisos por puesto (RBAC)** | **Roles y Bitácora de Auditoría** | Tablas `tbl_roles`, `tbl_permisos` y `tbl_bitacora_accesos`. Cada empleado solo hace lo que le autoriza su puesto. | Garantiza que un cajero no pueda modificar precios ni borrar ventas, dejando registro de cada acción. |
| **Seguridad física** | **SITE cerrado bajo llave y CCTV** | Los servidores y el cableado están en un cuarto exclusivo bajo normas ANSI/TIA-568 y TIA-569 con cámaras. | Evita que alguien abra el servidor físicamente o robe los discos duros con información. |

---

## 6.3 Contrato de desarrollo de software a medida y acuerdos de nivel de servicio (SLA)

Este apartado contiene el contrato legal formal entre los dos estudiantes desarrolladores y el dueño de Maomao Play, estableciendo cuánto se pagará ($140,000 MXN en 3 partes), quién es el dueño del software y cuáles son los tiempos de respuesta y calidad (SLA con 99.5% de disponibilidad) que garantizan que el sistema no falle.

### 6.3.1 Contrato de Prestación de Servicios Profesionales (Obra por Encargo)

Fundamentado en el **Código Civil Federal** (servicios profesionales) y los **Artículos 83 y 101 al 106 de la Ley Federal del Derecho de Autor** (**LFDA** — obra realizada por encargo para programas de computación y bases de datos).

```markdown
================================================================================
CONTRATO DE PRESTACIÓN DE SERVICIOS PROFESIONALES DE DESARROLLO DE SOFTWARE A
MEDIDA Y DISEÑO DE INFRAESTRUCTURA DE RED (OBRA POR ENCARGO)
================================================================================

REUNIDOS:
Por una parte, OPERADORA DE ENTRETENIMIENTO DIGITAL MAOMAO PLAY, S.A. DE C.V.,
representada por su Administrador Único, el C. Roberto Carlos Mendoza Vázquez
("EL CLIENTE"), con domicilio en Av. Tecnológico N.° 404, Local B-12, Col. Centro,
C.P. 76000, RFC: OED240510MP9.

Por la otra parte, los CC. [Nombre Estudiante A] y [Nombre Estudiante B]
("EL PRESTADOR"), consultores en informática con domicilio en Calzada de los
Ingenieros N.° 208, Despacho 3, Col. Magisterial, C.P. 76020.

Ambas partes se reconocen plena capacidad legal y acuerdan las siguientes:

                                 C L Á U S U L A S

PRIMERA. OBJETO DEL CONTRATO.
"EL CLIENTE" contrata a "EL PRESTADOR" para diseñar, programar e implementar a medida
el sistema "MAOMAO PLAY POS & MANAGEMENT SYSTEM", el cual incluye:
  1. Diseño y modelado del sistema con diagramas UML.
  2. Base de datos relacional de 22 tablas normalizada en BCNF, totalmente funcional
     tanto en Microsoft SQL Server como en PostgreSQL.
  3. Módulo de punto de venta (POS), control de tiempo en las 16 estaciones (12 PCs
     y 4 consolas), cafetería, programa de lealtad y reportes de daños a periféricos.
  4. Seguridad con contraseñas cifradas (PBKDF2-SHA512 / BCrypt), roles de usuario (RBAC)
     y bitácora de auditoría.
  5. Diseño de red LAN jerárquica con subredes (VLSM) y seguridad en conmutadores
     (Port Security con MAC Sticky).

SEGUNDA. PLAZO Y CALENDARIO DE ENTREGAS (16 SEMANAS).
El proyecto se completará en 16 semanas bajo cuatro entregas formales:
  - Semana 4: Requerimientos funcionales y diagramas de casos de uso (Capítulos I y II).
  - Semana 8: Base de datos de 22 tablas creada y probada en SQL Server y PostgreSQL.
  - Semana 12: Simulación de red en Cisco Packet Tracer con Port Security y primer
    prototipo en pantalla del software.
  - Semana 16: Puesta en marcha definitiva en el local, entrega de código fuente,
    manuales de usuario y firma del acta de recepción.

TERCERA. PRECIO Y FORMA DE PAGO.
El precio total del desarrollo es de $140,000.00 M.N. (Ciento cuarenta mil pesos netos
más IVA), pagadero en 3 partes mediante transferencia bancaria (SPEI):
  1. 30 % ($42,000.00 M.N. más IVA) como anticipo al firmar este contrato.
  2. 40 % ($56,000.00 M.N. más IVA) al aprobar la base de datos de 22 tablas y la red.
  3. 30 % ($42,000.00 M.N. más IVA) al entregar el sistema funcionando en el local.

CUARTA. DERECHOS DE AUTOR (OBRA POR ENCARGO — ART. 83 LFDA).
Al ser una obra desarrollada por encargo y debidamente remunerada:
  a) Derechos Patrimoniales: Pertenecen de forma exclusiva a "EL CLIENTE" (Maomao
     Play), quien podrá utilizar, vender, instalar o modificar el sistema en su local
     o futuras sucursales sin pagar regalías adicionales.
  b) Derechos Morales: Pertenecen de manera inalienable a los programadores ([Nombre
     Estudiante A] y [Nombre Estudiante B] al 50 % cada uno), por lo que siempre
     deberá figurar su nombre como creadores originales del software.

QUINTA. CONFIDENCIALIDAD (5 AÑOS).
"EL PRESTADOR" se compromete a no divulgar claves, contraseñas, bases de datos de
clientes ni secretos comerciales del negocio durante la vigencia del proyecto y
por un periodo de 5 años posteriores a su entrega.

SEXTA. GARANTÍA DE FUNCIONAMIENTO Y SOPORTE (90 DÍAS).
"EL PRESTADOR" otorga 90 días naturales de garantía sin costo para corregir cualquier
falla interna de programación (*bugs*) o errores de base de datos a partir de la
entrega final, sujetándose a los acuerdos de servicio estipulados en el Anexo SLA.

SÉPTIMA. INDEPENDENCIA LABORAL.
Este contrato es estrictamente de servicios profesionales civiles y mercantiles; no
existe ninguna relación de subordinación ni relación obrero-patronal.

OCTAVA. LEY Y JURISDICCIÓN.
Para resolver cualquier duda o controversia legal, las partes se someten a los juzgados
civiles y mercantiles de la ciudad donde opera el local, renunciando a otros fueros.

Firmado en duplicado el 14 de noviembre de 2026.

        POR EL CLIENTE                               POR EL PRESTADOR
OPERADORA DE ENTRETENIMIENTO DIGITAL               CONSULTORES EN SOFTWARE
     MAOMAO PLAY, S.A. DE C.V.

____________________________________         ____________________________________
 C. ROBERTO CARLOS MENDOZA VÁZQUEZ            ING. [NOMBRE ESTUDIANTE A]
       Administrador Único                    Responsable Hardware y Rentas

                                             ____________________________________
                                              ING. [NOMBRE ESTUDIANTE B]
                                              Responsable Ventas y Seguridad
```

---

### 6.3.2 Anexo Técnico: Acuerdos de Nivel de Servicio (SLA)

El **SLA (*Service Level Agreement*)** fija las metas de calidad que los programadores deben garantizar en el soporte técnico del software para asegurar que el negocio nunca se detenga:

| Indicador de Servicio | ¿Qué significa en Maomao Play? | Meta Comprometida | Tiempo de Atención Inicial | Tiempo Máximo de Solución | Descuento o Penalización por Incumplir |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Disponibilidad (*Uptime*)** | El sistema de cobro, la base de datos y la red funcionan sin caídas en horario de servicio (10:00 a 23:00 hrs). | **$\ge 99.5\%$ al mes** *(Menos de 2 horas de caída al mes).* | Supervisión automática continua. | N/A | **5% de descuento** en la cuota de mantenimiento por cada 0.5% de caída, con tope de 25%. |
| **Velocidad de Respuesta** | Tiempo que tarda el cajero en abrir una renta, agregar botanas o cobrar un ticket en pantalla. | **Menos de 800 milisegundos ($< 800\text{ ms}$)** en el 95% de las ventas. | Diagnóstico en menos de 4 horas. | Corrección en menos de 24 horas. | **2% de descuento** mensual si el sistema se vuelve lento por más de 3 días seguidos. |
| **Falla Crítica (P1)** | El sistema no deja cobrar, se cayó la base de datos o se apagaron las 16 consolas y PCs en horario pico. | Recuperar la venta de inmediato sin perder datos de cobro. | **15 minutos o menos** (vía remota o llamada). | **2 horas o menos** con solución funcional. | **3% de descuento** mensual por cada hora extra de retraso. |
| **Falla Alta (P2)** | Falla una consola, no abre el módulo de daños o se bloqueó un enchufe del switch, pero la caja sigue cobrando. | Arreglar la función o la máquina afectada. | **30 minutos o menos**. | **4 horas o menos**. | **1.5% de descuento** mensual por cada 2 horas de retraso. |
| **Falla Media (P3)** | Detalles menores que no paran ventas (ej. un reporte histórico que no imprime o duda sobre puntos de lealtad). | Enviar actualización o parche correctivo. | **2 horas o menos**. | **12 horas hábiles o menos**. | **0.5% de descuento** por cada día hábil de retraso. |
| **Mantenimientos de Servidores** | Copias de seguridad de las 22 tablas y actualizaciones de seguridad en el SITE. | **Solo de madrugada (00:00 a 08:00 hrs)**, avisando con 48 horas de anticipación. | Aviso previo de 48 horas. | Máximo 3 horas de trabajo. | Todo mantenimiento que interrumpa el horario comercial de 10:00 a 23:00 hrs se castiga como **Falla Crítica**. |

---

## 6.4 Términos y condiciones y Licencia de Usuario Final (EULA)

Esta sección reúne las reglas de operación: la primera parte protege al negocio contra trampas, piratería o descomposturas causadas por los clientes, y la segunda parte regula el uso correcto que los empleados deben darle al software de trabajo.

### 6.4.1 Términos y Condiciones para Clientes y Jugadores

Regula los derechos y obligaciones de los clientes que visitan las instalaciones, con base en la **Ley Federal de Protección al Consumidor (LFPC)** y los **Artículos 1910 y 1915 del Código Civil Federal** (responsabilidad civil por daños).

```markdown
================================================================================
       TÉRMINOS Y CONDICIONES DE USO DE INSTALACIONES Y SERVICIOS
                 MAOMAO PLAY — GAMING CENTER & ESPORTS LOUNGE
================================================================================

1. CONDICIONES DE ENTRADA Y REGISTRO
Para jugar en nuestras 12 computadoras Gamer o 4 consolas (PS5 y Xbox Series X),
el usuario debe registrarse con datos verdaderos en el mostrador para crear su Gamertag
(`tbl_clientes`) y aceptar el Aviso de Privacidad.

2. RENTA DE TIEMPO
El tiempo se vende en paquetes predefinidos (30 min, 1 hora, 2 horas o pases
especiales) con precios visibles en pesos mexicanos. El reloj inicia cuando el cajero
activa la estación y concluye al terminarse los minutos pagados. El dinero no es
reembolsable, salvo que ocurra una falla técnica propia del establecimiento, en cuyo
caso se repondrá el tiempo en otra máquina.

3. CERO TOLERANCIA A TRAMPAS, CHEATS Y PIRATERÍA
Queda estrictamente prohibido instalar programas de trampa en videojuegos (Cheats,
Aimbots, Wallhacks, Macros ilegales), herramientas de hackeo o software pirata. Si un
jugador causa que una consola o PC sea bloqueada por baneo de hardware (HWID Ban) o
de dirección IP, su sesión será cancelada inmediatamente sin devolución de dinero,
se dará de baja su cuenta y deberá pagar los daños causados al local.
Asimismo, queda prohibido desconectar cables de red o enchufar computadoras ajenas
(nuestros switches tienen apagado automático de seguridad Port Security).

4. CUIDADO DE CONTROLES Y RESPONSABILIDAD POR DAÑOS (`tbl_reportes_danos`)
El cliente recibe su estación y periféricos (control, diadema, teclado y mouse) en
excelentes condiciones. Si nota alguna falla previa, debe avisar al cajero dentro de
sus primeros 5 minutos de juego.
Conforme al Artículo 1910 del Código Civil Federal, quien rompa o descomponga un
aparato por golpes, caídas o tirones de cable está obligado por ley a pagar el costo
de su reparación o reposición comercial, el cual se registrará en el sistema
bajo el módulo `tbl_reportes_danos`.

5. CAFETERÍA Y CONSUMO
Los alimentos y bebidas adquiridos en mostrador pueden cargarse al mismo ticket de
juego para pagarse al final. Se deben colocar únicamente en los portavasos para evitar
derrames. No se permite ingresar con comida externa ni con bebidas alcohólicas.

6. CONVIVENCIA Y CLASIFICACIÓN DE EDAD
Se exige trato respetuoso hacia clientes y personal. Los videojuegos para adultos
se rentan respetando las edades fijadas por los lineamientos oficiales de clasificación.
Al salir, el jugador es responsable de cerrar sus cuentas personales de Steam, Epic,
Discord, PlayStation Network o Xbox.
================================================================================
```

---

### 6.4.2 Licencia de Uso para Empleados (EULA de "Maomao Play POS")

Regula cómo los cajeros y técnicos usan el software de la empresa, conforme a los **Artículos 101 al 114 de la Ley Federal del Derecho de Autor (LFDA)**:

```markdown
================================================================================
              LICENCIA DE USUARIO FINAL PARA EMPLEADOS (EULA)
             SISTEMA "MAOMAO PLAY POS & MANAGEMENT SYSTEM v1.0"
================================================================================

1. LICENCIA INTERNA DE USO.
La empresa otorga a sus colaboradores autorización exclusiva para operar el software
en las computadoras del local con el fin de rentar máquinas, cobrar cafetería y registrar
mantenimientos.

2. CUENTAS INDIVIDUALES Y PROHIBICIÓN DE COMPARTIR CLAVES.
Cada empleado tiene una cuenta personal en `tbl_usuarios_empleados` con contraseña
cifrada. Queda prohibido prestar la cuenta a compañeros. Toda acción queda grabada
automáticamente en `tbl_bitacora_accesos` con usuario, fecha, hora e IP, sirviendo como
registro legal de responsabilidad laboral.

3. PROHIBICIÓN DE COPIAR DATOS O ALTERAR EL CÓDIGO.
Queda terminantemente prohibido al personal:
  a) Intentar extraer o copiar las contraseñas o el código fuente del sistema.
  b) Desactivar las reglas de seguridad o borrar registros de la bitácora de auditoría.
  c) Copiar, descargar o vender listas de clientes (`tbl_clientes`) o ventas
     (`tbl_ventas`), conducta que constituye delito penal federal.

4. DERECHOS DE PROPIEDAD INTELECTUAL.
El diseño de la base de datos de 22 tablas y el software son propiedad de la empresa
y de sus autores. Los empleados no adquieren ningún derecho de reventa sobre el sistema.

5. SANCIONES POR MAL USO.
El uso indebido del software provocará la baja inmediata de la cuenta del trabajador y
la aplicación de las medidas laborales o denuncias penales correspondientes.
================================================================================
```

---

## 6.5 Carpeta de registro de software ante INDAUTOR y dictamen de licencias

Este apartado presenta los datos técnicos que se presentan ante el gobierno mexicano (INDAUTOR) para registrar el software y la base de datos de 22 tablas, y contiene un estudio financiero que demuestra por qué utilizar PostgreSQL ahorra decenas de miles de pesos frente a SQL Server sin infringir leyes de licencias.

### 6.5.1 Expediente Técnico de Registro ante INDAUTOR (Formato Oficial RPDA-01)

Fundamentado en los **Artículos 13 fracc. XI, 101 al 108, 162 y 163 de la Ley Federal del Derecho de Autor (LFDA)**, el software y la base de datos de Maomao Play se inscriben como obra original mediante el trámite **INDAUTOR-01-001 (Formato RPDA-01)**:

#### A) Datos para el Formato Oficial RPDA-01

| Campo Oficial del Trámite | Información Registrada para "Maomao Play" |
| :--- | :--- |
| **Rama de la Obra (Art. 13 y 107 LFDA)** | **Programa de Computación** y **Base de Datos Original** (Estructura organizada de 22 tablas en BCNF). |
| **Título Oficial** | **"MAOMAO PLAY POS & MANAGEMENT SYSTEM v1.0 (Arquitectura de Software y Base de Datos Multi-SGBD de 22 Tablas)"** |
| **Régimen de Autoría** | **Coautoría por Encargo (Art. 83 LFDA):**<br>• Coautor A (50 %): `[Nombre Estudiante A]` — Módulo de Hardware, Juegos, Rentas y Soporte (Tablas 01 a 11).<br>• Coautor B (50 %): `[Nombre Estudiante B]` — Módulo de Clientes, Ventas, Finanzas y Seguridad RBAC (Tablas 12 a 22). |
| **Derechos Morales vs. Patrimoniales** | • **Derechos Morales (Art. 18-21 LFDA):** Pertenecen para siempre a los dos estudiantes desarrolladores (50 % cada uno). Su nombre como autores originales jamás podrá ser borrado.<br>• **Derechos Patrimoniales (Art. 83 y 103 LFDA):** Pertenecen al 100 % a la empresa **Operadora de Entretenimiento Digital Maomao Play, S.A. de C.V.** para su explotación comercial y mejoras. |
| **Descripción Resumida de la Obra** | Sistema informático integral y base de datos relacional de 22 tablas (5 catálogos = 22.7 % y 17 tablas maestras/transaccionales = 77.3 %, sin tablas huérfanas) para centros de videojuegos. Controla tiempos de juego de 12 PCs y 4 consolas, cafetería, cobro unificado, mantenimiento, clientes bajo la ley LFPDPPP, roles RBAC, contraseñas con hash/salt y bitácora de seguridad con IP. |
| **Lenguajes y Portabilidad** | SQL estándar dual en **PostgreSQL** y **Microsoft SQL Server 2022**, con contraseñas cifradas en **PBKDF2-SHA512 / BCrypt**. |
| **Fecha de Creación y País** | Concluida el 14 de noviembre de 2026. País de origen: México. |

#### B) Muestra de Código Fuente para Depósito Legal
Para el registro oficial, se entregan copias digitales completas en memoria USB y discos CD/DVD, acompañadas de las primeras 10 páginas y últimas 10 páginas del script SQL como muestra de autenticidad:
* **Inicio del Script (`maomao_play_postgresql.sql`):** Creación del esquema y los primeros catálogos simples de hardware (`tbl_cat_tipos_equipo` y `tbl_cat_estatus_equipo`).
* **Final del Script:** Definición de la tabla de auditoría `tbl_bitacora_accesos` con sus índices transaccionales (`IX_pg_rentas_equipo_fecha`, `IX_pg_ventas_cliente_fecha` e `IX_pg_bitacora_usuario_fecha`).

#### C) Requisitos que Integran la Carpeta Oficial
1. Solicitud oficial **RPDA-01** por duplicado firmada por los dos coautores y el representante legal.
2. Hoja adicional de ayuda **RPDA-01-A1** para registrar la coautoría al 50 % de cada estudiante.
3. Copias de credenciales oficiales (INE o pasaporte) de los autores y del representante de la empresa.
4. Contrato de Obra por Encargo firmado (demuestra la transmisión legal de derechos patrimoniales a la empresa).
5. Dos memorias USB o discos ópticos con el código fuente y las 22 tablas de la base de datos.
6. Pago de derechos federales mediante la hoja de ayuda bancaria del SAT ante el banco.

---

### 6.5.2 Estudio Comparativo de Licencias: SQL Server vs. PostgreSQL

Como la base de datos se programó con compatibilidad dual (**Multi-SGBD**), se evaluaron las opciones legales y económicas para ponerla en producción en el servidor del local:

| Criterio Legal y Financiero | Microsoft SQL Server 2022 *(Comercial)* | PostgreSQL 16+ *(Código Abierto Permisivo)* | MariaDB / MySQL Community *(Código Abierto Copyleft)* |
| :--- | :--- | :--- | :--- |
| **Tipo de Licencia** | **Comercial Propietaria de Microsoft** (o versión gratuita limitada *SQL Server Express*). | **The PostgreSQL License** (Licencia libre tipo **BSD/MIT**, muy permisiva). | **GPLv2** (Licencia de software libre con reglas estrictas de compartir código si se modifica). |
| **Costo Real de Instalación** | **Muy caro en versión completa:** Más de $900 USD por servidor más licencias de usuario, o más de $3,500 USD por procesador. La versión gratis (Express) tiene un límite de **10 GB de disco y 1 GB de RAM**. | **$0.00 pesos (Totalmente Gratuito)**. Sin cobro por servidores, sin cobro por computadoras conectadas y **sin límites artificiales de disco ni memoria RAM**. | **$0.00 pesos** en versión comunitaria básica. Si se requiere soporte comercial de Oracle, cuesta varios miles de dólares anuales. |
| **Uso Comercial en Maomao Play** | Requiere pagar licencias estándar si el negocio crece y supera los 10 GB de ventas y bitácoras. | **Libre y legal para cualquier negocio comercial** sin pagar regalías ni compras de licencias. | Libre para uso interno en el negocio; si el software se vendiera a terceros se tendrían que liberar partes de código. |
| **Riesgo de Perder el Código Propio** | Cero riesgo de liberar código, pero costos elevados de renovación de licencias. | **Cero riesgo:** Permite que Maomao Play mantenga en secreto su código propio sin obligar a publicarlo en internet. | Puede imponer la obligación de liberar código si se enlaza estáticamente con librerías cliente GPL puras. |

#### Dictamen Final de Adopción Tecnológica:
> **RESOLUCIÓN LEGAL Y ECONÓMICA:**  
> Se dictamina que el motor óptimo para el funcionamiento comercial diario en el cuarto de servidores (**SITE**) es **PostgreSQL**.
> 
> **Beneficios directos para el negocio:**
> 1. **Ahorro financiero de hasta $75,000 pesos:** Se evitan gastos de licencias comerciales de Microsoft sin topar con el límite de 10 GB que impone la versión Express, permitiendo guardar años de ventas y bitácoras de auditoría.
> 2. **Seguridad y privacidad total:** La licencia de PostgreSQL permite que Maomao Play conserve el 100 % de los derechos de su software como secreto comercial privado, sin obligación de publicar su código fuente a la competencia.

---

## 6.6 Prevención y castigo de delitos informáticos

Esta sección analiza las sanciones que establece el Código Penal Federal contra quien intente atacar la red, robar la lista de clientes, alterar los cobros o destruir controles, y demuestra cómo las bitácoras y cámaras del negocio sirven de prueba formal ante un juez.

### 6.6.1 Leyes Penales Aplicables (Código Penal Federal)

El **Título Noveno del Código Penal Federal (CPF)** protege los sistemas informáticos y castiga con prisión los siguientes delitos:

1. **Entrar a sistemas protegidos sin autorización (Art. 211 bis 1 CPF):**  
   - Castiga con **6 meses a 2 años de prisión** a quien borre o altere información de sistemas protegidos por medidas de seguridad.
   - Castiga con **3 meses a 1 año de prisión** a quien espíe o copie datos de computadoras protegidas.
   - *Punto clave de la ley:* El delito solo existe si el sistema tiene *"algún mecanismo de seguridad"*. Gracias a que Maomao Play usa contraseñas con hash, roles RBAC y switches con Port Security, la empresa cumple al 100 % con este requisito para que el Ministerio Público pueda encarcelar al atacante.
2. **Castigo mayor para empleados desleales (Art. 211 bis 7 CPF):**  
   - Si quien roba o altera la información es un cajero o técnico que tenía acceso autorizado, las penas de cárcel se **aumentan hasta en un 50 %**.
3. **Revelar secretos de la empresa (Arts. 210 y 211 CPF):**  
   - Sanciona con **1 a 5 años de prisión** a la persona que por su trabajo conozca información reservada o secretos comerciales y los publique o venda.
4. **Fraude y alteración de cobros (Arts. 382 y 386 CPF):**  
   - Si alguien manipula las ventas o la caja para quedarse con dinero en efectivo o inventario, comete los delitos de **Fraude** o **Abuso de Confianza**. Si rompe periféricos con intención, comete el delito de **Daño en Propiedad Ajena (Art. 399 CPF)**.
5. **Robo y tráfico de datos personales (Arts. 67 y 68 LFPDPPP):**  
   - Castiga con **3 meses a 3 años de prisión** a quien, teniendo permiso para manejar bases de datos, venda o filtre la lista de clientes (`tbl_clientes`) con fines de lucro.

---

### 6.6.2 Matriz de Riesgos, Delitos y Controles Técnicos de Maomao Play

La siguiente matriz vincula cada riesgo real del local con la ley que lo castiga y los mecanismos tecnológicos que lo impiden o que generan pruebas legales para un juicio:

| # | ¿Qué delito o ataque podría ocurrir? | Ley aplicable y pena de cárcel | Riesgo para el negocio | Cómo lo evita el sistema (Prevención) | Prueba legal que genera el sistema para denunciar |
| :-: | :--- | :--- | :--- | :--- | :--- |
| **01** | **Conectar una laptop ajena a los cables de red:**<br>Un cliente desconecta el cable de una PC Gamer o PS5 para enchufar su laptop e intentar escanear la red o hackear el servidor. | **Art. 211 bis 1, párr. 2 del CPF**:<br>• **3 meses a 1 año de prisión** y multa. | Lentitud en los juegos (*lag*), espionaje de paquetes o intentos de entrar al servidor. | **1. Port Security en Switches:** El enchufe del switch solo reconoce la dirección MAC registrada en `tbl_equipos`. Si detecta una máquina extraña, apaga el enchufe al instante.<br>**2. Subredes VLSM:** La red de los clientes está completamente separada de los servidores. | • Registro de seguridad en el switch con la dirección MAC intrusa y número de puerto.<br>• Consulta de la sesión activa en `tbl_rentas_tiempo` cruzada con la grabación de las cámaras (CCTV) para identificar al culpable. |
| **02** | **Robo de la lista de clientes (`tbl_clientes`):**<br>Un empleado desleal intenta copiar los teléfonos y correos de los jugadores para venderlos. | • **Art. 211 bis 1 y 211 bis 7 CPF** (agravante por ser empleado): Hasta **1.5 años de prisión**.<br>• **Art. 67 LFPDPPP**: **3 meses a 3 años de prisión**.<br>• **Arts. 210 y 211 CPF**: **1 a 5 años de prisión**. | Violación a la privacidad de los clientes, daño a la reputación de la empresa y multas del INAI. | **1. Permisos RBAC:** Los cajeros solo pueden consultar clientes individuales; no tienen permisos de exportar ni descargar listas masivas.<br>**2. Cifrado TLS 1.3** y servidor bajo llave en el SITE. | • Registro imborrable en **`tbl_bitacora_accesos`** con usuario, IP, hora exacta y evento de consulta sospechosa.<br>• Registros de auditoría del motor de base de datos (`pgAudit`). |
| **03** | **Borrar ventas o tiempos para robarse dinero de caja:**<br>Un cajero intenta borrar registros en `tbl_ventas` o `tbl_pagos` para quedarse con el efectivo del turno. | • **Art. 211 bis 1 y 211 bis 7 CPF** (destruir datos informáticos): **9 meses a 3 años de prisión**.<br>• **Art. 386 CPF (Fraude)**: Prisión según la cantidad de dinero robada. | Pérdida de dinero, descontrol de productos de cafetería y descuadres en el corte de turno. | **1. Reglas en la Base de Datos:** La base de datos prohíbe borrar ventas mediante llaves foráneas estrictas y valida montos positivos (`CHECK`).<br>**2. Permisos:** Los cajeros tienen bloqueado el comando de eliminar ventas cerradas. | • Trazabilidad cruzada entre el cajero en `tbl_ventas`, su inicio de sesión en `tbl_bitacora_accesos` y la numeración consecutiva de folios que demuestra cualquier faltante. |
| **04** | **Adivinar la clave del Administrador (Fuerza Bruta):**<br>Alguien intenta múltiples contraseñas para entrar como Administrador General y perdonar adeudos o mover precios. | • **Art. 211 bis 1 CPF** (intento de acceso no autorizado).<br>• Delito estatal de **Suplantación de Identidad** (1 a 6 años de prisión). | Pérdida de control del sistema, alteración de precios de renta y robo de facultades. | **1. Contraseñas con PBKDF2-SHA512 / BCrypt y salt:** Imposibilita descifrar contraseñas.<br>**2. Defensa contra fuerza bruta:** Bloqueo temporal progresivo tras 5 intentos fallidos y protección anti-enumeración. | • La tabla `tbl_bitacora_accesos` guarda cada `LOGIN_FALLIDO` y `CUENTA_BLOQUEADA` con la IP exacta de la computadora desde donde intentaron acceder. |
| **05** | **Meter virus/cheats o romper controles intencionalmente:**<br>Un cliente instala programas de trampa o rompe un mando de PS5/Xbox tras perder una partida. | • **Art. 211 bis 1 CPF** (daño a sistemas informáticos): **6 meses a 2 años de prisión**.<br>• **Art. 399 CPF (Daño en Propiedad Ajena)**: Prisión y pago de reposición.<br>• **Art. 1910 Código Civil Federal**. | Estaciones descompuestas que dejan de rentarse, baneo de juegos para el local y gasto en piezas de hardware. | **1. Cuentas restringidas:** Las PCs no tienen permisos para instalar programas raros y congelan el disco.<br>**2. Módulo de Daños:** Registro inmediato del incidente en `tbl_reportes_danos`. | • Hoja de reporte en **`tbl_reportes_danos`** vinculada al folio de renta del cliente en `tbl_rentas_tiempo` y el video de la cámara apuntando a la estación para demandar el pago ante el juez. |

---

## Fuentes y referencias

**Declaración de transparencia y metodología:**  
El marco legal y contractual contenido en este capítulo fue estructurado específicamente para el sistema **Maomao Play**, utilizando como fundamento directo el marco normativo federal mexicano y estándares internacionales de ciberseguridad. Durante esta revisión y redacción no se consultaron fuentes web externas adicionales. Los siguientes ordenamientos e instituciones sustentan formalmente los instrumentos incluidos:

1. **Constitución y Marco de Privacidad de Datos Personales:**
   - *Constitución Política de los Estados Unidos Mexicanos (CPEUM)*, Artículo 16, párrafo segundo (Derecho a la autodeterminación informativa y derechos ARCO).
   - *Ley Federal de Protección de Datos Personales en Posesión de los Particulares (LFPDPPP)* y su Reglamento (RLFPDPPP).
   - *Lineamientos del Aviso de Privacidad* emitidos por el INAI y publicados en el DOF el 17 de enero de 2013.  
   - Portal de leyes federales: https://www.diputados.gob.mx/LeyesBiblio/
2. **Propiedad Intelectual y Derechos de Autor de Software:**
   - *Ley Federal del Derecho de Autor (LFDA)*, Artículos 13 fracc. XI, 83, 101 al 114 (Régimen de obras de computación, bases de datos y obra por encargo).
   - Instituto Nacional del Derecho de Autor (INDAUTOR), *Trámite INDAUTOR-01-001 (Formato RPDA-01 para programas de computación y bases de datos)*.  
   - Portal oficial: https://www.indautor.gob.mx/
3. **Marco Civil, Comercial y de Protección al Consumidor:**
   - *Código Civil Federal (CCF)*, Artículos 1792 a 1859 (Contratos), 1910 (Responsabilidad civil por daños) y 2606 a 2615 (Servicios profesionales).
   - *Ley Federal de Protección al Consumidor (LFPC)*, Artículos 1, 7, 10 y 85.
   - *Ley Federal de Protección a la Propiedad Industrial (LFPPI)*, Artículos 163 a 169 (Secretos industriales).  
   - Portal de leyes federales: https://www.diputados.gob.mx/LeyesBiblio/
4. **Marco Penal de Ciberseguridad y Delitos Informáticos:**
   - *Código Penal Federal (CPF)*, Artículos 210, 211, 211 bis 1 al 211 bis 7 (Revelación de secretos y acceso ilícito a sistemas informáticos), 382, 386 y 399.
   - *Código Nacional de Procedimientos Penales (CNPP)*, Artículos 227 y 228 (Cadena de custodia de evidencias electrónicas) y Artículo 380 (Pruebas digitales).  
   - Portal de leyes federales: https://www.diputados.gob.mx/LeyesBiblio/
5. **Estándares Criptográficos y de Licenciamiento:**
   - OWASP (Open Web Application Security Project). *Password Storage Cheat Sheet* (Recomendaciones técnicas para PBKDF2, BCrypt y salt).  
     Enlace oficial: https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
   - NIST (National Institute of Standards and Technology). *SP 800-132: Recommendation for Password-Based Key Derivation (PBKDF2)* e IETF *RFC 8446: TLS 1.3*.  
     Enlace oficial: https://doi.org/10.6028/NIST.SP.800-132
   - PostgreSQL Global Development Group. *The PostgreSQL License (Licencia OSI Permisiva)*.  
     Enlace oficial: https://www.postgresql.org/about/licence/
