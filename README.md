# 🏋️‍♂️ Sistema de Gestión de Gimnasio - GymMaster

## Descripción

GymMaster es una aplicación de escritorio desarrollada en C# y SQL Server para gestionar las operaciones de un gimnasio, incluyendo la administración de alumnos, usuarios, pagos y planes de entrenamiento.

El proyecto fue desarrollado originalmente como trabajo académico para la materia Taller de Programación II, en equipo de dos integrantes, con participación principal en el análisis, diseño, desarrollo e implementación del sistema.

Posteriormente, se realizó una revisión técnica y una mejora incremental del proyecto, corrigiendo problemas funcionales, de seguridad y mantenibilidad, sin modificar su arquitectura original de cuatro capas.

---

## ⚙️ Funcionalidades principales

- Gestión de alumnos: registro, consulta, modificación y baja de alumnos.
- Gestión de usuarios: administración de usuarios y roles del sistema.
- Gestión de pagos: registro y control de cuotas.
- Planes de entrenamiento: administración de rutinas y ejercicios.
- Backups: generación y restauración de copias de seguridad de la base de datos.
- Reportes: generación de informes para la gestión del gimnasio.

## 👥 Roles del sistema

### 🔹 Propietario
- Registro de nuevos usuarios.
- Generación de backups de la base de datos.
- Acceso a reportes del sistema.

### 🔹 Coach
- Administración de planes de entrenamiento.
- Consulta de sus alumnos.

### 🔹 Administrador
- Administración de alumnos y pagos.
- Consulta de planes de entrenamiento y profesores.


## 🛠️ Tecnologías utilizadas

- Lenguaje: C#
- Framework: .NET Framework 4.7.2
- Interfaz de usuario: Windows Forms
- Base de datos: Microsoft SQL Server
- Acceso a datos: ADO.NET
- Pruebas unitarias: MSTest


## 🧱 Arquitectura

El sistema implementa una arquitectura tradicional de cuatro capas, separando las responsabilidades de la aplicación:

| Capa | Responsabilidad |
|---|---|
| **Capa Presentación** | Interfaz gráfica desarrollada con Windows Forms. |
| **Capa Negocio** | Implementación de reglas y validaciones del sistema. |
| **Capa Datos** | Acceso y persistencia de información mediante ADO.NET y procedimientos almacenados. |
| **Capa Entidad** | Definición de las entidades y objetos utilizados por las distintas capas. |


## ⚙️ Instalación y configuración

### 1. Requisitos

- Windows.
- Visual Studio con soporte para .NET Framework 4.7.2.
- Microsoft SQL Server (Express o superior).
- SQL Server Management Studio (SSMS).

---

### 2. Configuración de la base de datos

1. Abrir SQL Server Management Studio.
2. Conectarse a una instancia de SQL Server.
3. Ejecutar los scripts ubicados en la carpeta `/database`, respetando el siguiente orden:

   1. `BDGymMaster_CreacionDeTablas.sql`
   2. `BDGymMaster_CreacionDeProcedimientos.sql`
   3. `BDGymMaster_InsercionDeDatos.sql`

---

### 3. Configuración de la conexión

1. Abrir el archivo `App.config` del proyecto de presentación.
2. Localizar la sección `connectionStrings`.
3. Modificar el valor de `Data Source` para indicar la instancia local de SQL Server.

Ejemplo:

```xml
<connectionStrings>
    <add name="cadena_conexion"
         connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=GymMaster;Integrated Security=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

---

### 4. Ejecución

1. Abrir la solución `.sln` en Visual Studio.
2. Verificar la configuración de compilación.
3. Compilar la solución.
4. Ejecutar el proyecto de presentación mediante `F5`.

---

### 5. Usuarios de prueba

El sistema incluye usuarios de prueba para explorar las funcionalidades correspondientes a cada rol.

| Rol | DNI | Contraseña |
|---|---|---|
| Propietario | `12345678` | `propietario` |
| Administrador | `44444444` | `administrador` |
| Coach | `55555555` | `profesor` |

Estas credenciales son exclusivamente para pruebas y demostración local.

---

## 🧪 Pruebas unitarias

El proyecto incorpora un conjunto de pruebas unitarias desarrollado con **MSTest**, ubicado en `CapaNegocio.Tests`.

Las pruebas contemplan:

- Hashing y verificación de contraseñas.
- Validaciones de usuarios.
- Reglas de negocio relacionadas con pagos.
- Operaciones y validaciones de backups.

Para ejecutarlas desde Visual Studio:

1. Abrir el Explorador de pruebas.
2. Seleccionar **Ejecutar todas las pruebas**.

Las pruebas están diseñadas para validar los componentes contemplados sin requerir una conexión activa a SQL Server.

## 🔧 Mejoras técnicas incorporadas

Como parte de una revisión técnica posterior al desarrollo académico original, se realizaron mejoras incrementales para fortalecer la seguridad, integridad y mantenibilidad del sistema, conservando las tecnologías y la arquitectura de cuatro capas.

### Base de datos e integridad
- Corrección de los scripts de creación e inicialización de la base de datos.
- Incorporación de clave foránea para la relación entre alumnos y membresías.
- Restricciones `UNIQUE` para evitar DNI duplicados.
- Corrección del manejo de alumnos sin pagos previos.

### Seguridad
- Implementación de hashing de contraseñas mediante PBKDF2, utilizando SHA-256 y salt.
- Incorporación de autenticación puntual por DNI mediante `SP_AUTENTICARUSUARIO`.
- Exclusión de contraseñas en los listados de usuarios.
- Parametrización de consultas de Backup y Restore.

### Integridad transaccional
- Incorporación de `SqlTransaction` para garantizar la atomicidad del registro de pagos, incluyendo cabecera y detalle.

### Separación de responsabilidades y mantenibilidad
- Centralización del acceso a datos de Backup y Reportes en sus respectivas capas.
- Eliminación de cadenas de conexión hardcodeadas y consultas SQL directas en la capa de presentación.
- Unificación de validaciones de usuarios.
- Limpieza de referencias no utilizadas en los archivos de proyecto.
- Incorporación de pruebas unitarias para componentes de la capa de negocio.

## 💾 Consideraciones sobre Backup y Restore

Las operaciones de backup y restauración requieren que la cuenta del servicio de SQL Server tenga permisos de lectura y escritura sobre la carpeta utilizada para almacenar los archivos `.bak`.

Se recomienda utilizar una carpeta accesible para el servicio de SQL Server y verificar sus permisos antes de realizar estas operaciones.

En la carpeta `backup-prueba/` se incluyen archivos `.bak` de ejemplo para realizar pruebas locales.
