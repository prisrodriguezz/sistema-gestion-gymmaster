# 🏋️‍♂️ Sistema de Gestión de Gimnasio - GymMaster

## Descripción

GymMaster es una aplicación de escritorio desarrollada en C# con SQL Server que permite la gestión integral de un gimnasio, incluyendo la administración de clientes, pagos y rutinas.

Este proyecto fue desarrollado como trabajo académico para la materia Taller de Programación II en equipo (2 integrantes), con participación principal en el diseño, desarrollo e implementación del sistema.

---

## ⚙️ Funcionalidades principales

- Gestión de clientes (CRUD)
- Registro y control de pagos
- Gestión de usuarios (CRUD)
- Gestión de rutinas
- Generación y restauración de backups de base de datos


## 👥 Roles del sistema

### 🔹 Propietario
- Registro de nuevos usuarios
- Puede realizar backups
- Acceso a una serie de reportes

### 🔹 Coach
- Administración de Planes de Entrenamiento
- Listado de todos sus Alumnos

### 🔹 Administrador
- Administración de alumnos y pagos
- Puede visualizar la lista de Planes y Usuarios


## 🛠️ Tecnologías utilizadas

- C#
- .NET Framework
- Windows Forms
- SQL Server
- ADO.NET


## 🧱 Arquitectura

El sistema implementa una arquitectura en capas:

- **Capa Presentación:** interfaz de usuario (Windows Forms)
- **Capa Negocio:** lógica del sistema
- **Capa Datos:** acceso a base de datos
- **Capa Entidad:** definición de objetos del dominio


## ⚙️ Instalación y configuración

### 1. Requisitos

- SQL Server (Express o superior)
- SQL Server Management Studio (SSMS)
- Visual Studio
- .NET Framework 4.7.2 o superior

---

### 2. Configuración de la base de datos

1. Abrir SQL Server Management Studio (SSMS)
2. Conectarse a su instancia de SQL Server
   (por ejemplo: `.\SQLEXPRESS`, `localhost\SQLEXPRESS`, `NOMBREPC\SQLEXPRESS2022`)
3. Ejecutar los scripts SQL incluidos en la carpeta `/database` en el siguiente orden:

* `BDGymMaster_CreacionDeTablas.sql`
* `BDGymMaster_CreacionDeProcedimientos.sql`
* `BDGymMaster_InsercionDeDatos.sql`

---

### 3. Configuración de la conexión

1. Abrir el archivo `App.config` en el proyecto de presentación
2. Buscar la sección:

```
<connectionStrings>
    <add name="cadena_conexion" 
         connectionString="..." 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

3. Reemplazar el valor de `Data Source` por su instancia de SQL Server

Ejemplo:

```
Data Source=.\SQLEXPRESS;Initial Catalog=GymMaster;Integrated Security=True
```

---

### 4. Ejecución

1. Abrir la solución (`.sln`) en Visual Studio
2. Compilar el proyecto
3. Ejecutar la aplicación (`F5`)

---

### 5. Acceso al sistema

El sistema incluye usuarios de prueba para cada rol:

🔹 Propietario
DNI: 12345678
Contraseña: propietario

🔹 Administrador
DNI: 44444444
Contraseña: administrador

🔹 Coach
DNI: 55555555
Contraseña: profesor

---

## 🧪 Pruebas unitarias

El proyecto incluye pruebas unitarias en `CapaNegocio.Tests` (MSTest) para validar reglas de negocio, hashing de contraseñas, validaciones de usuario, pagos y backup sin depender de SQL Server.

- Desde **Visual Studio**: **Prueba → Explorador de pruebas → Ejecutar todas las pruebas**.

---

## 🔧 Mejoras técnicas incorporadas

A partir de una revisión técnica posterior al desarrollo académico original, se aplicaron las siguientes mejoras conservando la arquitectura de 4 capas:

- **Base de datos e integridad:** Corrección de scripts iniciales (`Rol` base y datos de prueba), clave foránea `Alumno.id_membresia`, restricciones `UNIQUE` en `dni` y manejo de alumnos sin pagos previos en `SP_VerificarCuotaAlumno`.
- **Seguridad:** Hashing de contraseñas con `PBKDF2` (SHA-256 + salt), autenticación puntual por DNI (`SP_AUTENTICARUSUARIO`), exclusión de contraseñas en listados y parametrización de consultas de Backup/Restore.
- **Integridad transaccional:** Registro atómico de pagos cabecera/detalle mediante `SqlTransaction` (`CN_Pago` / `CD_Pago`).
- **Separación de capas y mantenibilidad:** Eliminación de cadenas de conexión y consultas SQL directas en `CapaPresentacion` (`Reportes.cs`, `BackUp.cs`), unificación de validaciones en `CN_usuario`, limpieza de referencias no utilizadas en `.csproj` y agregado de pruebas unitarias.

> **Nota sobre Backup y Restauración:** En Windows, el servicio de SQL Server (por ejemplo `NT SERVICE\MSSQL$SQLEXPRESS2022`) requiere permisos de lectura/escritura sobre la carpeta donde se guarden o lean los archivos `.bak`. Si colocás los backups dentro de tu carpeta de usuario (`C:\Users\...`), otorgá permiso de lectura al servicio de SQL Server o utilizá la carpeta `Backup` de la instancia. En la carpeta `backup-prueba/` se incluyen archivos `.bak` de ejemplo para realizar pruebas.
