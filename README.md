# Sistema de Gestión de Inventario

## Descripción del proyecto

El Sistema de Gestión de Inventario es una aplicación web desarrollada con ASP.NET Core MVC que permite administrar productos, controlar las entradas y salidas de inventario y gestionar los usuarios del sistema.

Su objetivo es facilitar el control de las existencias, mantener un historial de los movimientos y ofrecer información general mediante un Dashboard.

## Funcionalidades principales

### 1. Gestión de productos
- Registrar nuevos productos.
- Consultar productos registrados.
- Modificar la información de los productos.
- Eliminar productos.
- Administrar precios, descripciones y existencias.
- Configurar el stock mínimo de cada producto.

### 2. Control de inventario
- Registrar entradas de productos.
- Registrar salidas de productos.
- Actualizar automáticamente las existencias.
- Evitar salidas superiores al stock disponible.
- Consultar el historial de movimientos.
- Identificar productos con bajo inventario.

### 3. Usuarios y seguridad
- Inicio y cierre de sesión.
- Registro inicial del administrador.
- Administración de usuarios.
- Asignación de roles.
- Roles de Administrador y Empleado.
- Control de acceso según los permisos de cada usuario.

### 4. Dashboard
- Visualizar el total de productos registrados.
- Consultar las unidades disponibles.
- Identificar productos con bajo inventario.
- Visualizar los movimientos recientes.
- Acceder rápidamente a las principales funcionalidades.

## Tecnologías utilizadas

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core 10
- SQL Server
- ASP.NET Core Identity
- Bootstrap
- HTML y CSS
- JavaScript
- Git y GitHub
- Jira

## Arquitectura y organización

El proyecto utiliza el patrón Modelo-Vista-Controlador (MVC).

- **Models:** contiene los modelos y las estructuras de datos.
- **Views:** contiene las interfaces de usuario.
- **Controllers:** gestiona las solicitudes y la lógica de las funcionalidades.
- **Data:** contiene el contexto de acceso a la base de datos.
- **Migrations:** contiene las migraciones para administrar la estructura de la base de datos.
- **wwwroot:** contiene los archivos estáticos, estilos y recursos de la aplicación.

## Requisitos para ejecutar el proyecto

- Visual Studio Code o Visual Studio.
- SDK de .NET 10.
- SQL Server Express.
- SQL Server Management Studio (SSMS).
- Herramienta de Entity Framework Core.

## Instalación y ejecución

1. Clonar el repositorio:

   ```bash
   git clone https://github.com/carlosgustavo040630/Sistema-Gestion-Inventario.git
   ```

2. Entrar en la carpeta del proyecto:

   ```bash
   cd Sistema-Gestion-Inventario/SistemaGestionInventario
   ```

3. Configurar la cadena de conexión a SQL Server en `appsettings.json`, utilizando el nombre de la instancia SQL Server correspondiente.

4. Restaurar los paquetes:

   ```bash
   dotnet restore
   ```

5. Aplicar las migraciones para crear la base de datos:

   ```bash
   dotnet ef database update
   ```

6. Ejecutar la aplicación:

   ```bash
   dotnet run
   ```

7. Abrir en el navegador la dirección local que indique la consola.

## Base de datos

El sistema utiliza SQL Server y Entity Framework Core para almacenar y administrar la información.

La base de datos incluye entidades relacionadas con:

- Productos.
- Movimientos de inventario.
- Usuarios.
- Roles y permisos.

Las migraciones permiten crear y actualizar la estructura de la base de datos.

## Gestión del proyecto

La planificación y seguimiento de las actividades se realizó mediante Jira, organizando el trabajo en épicas, historias de usuario y sprints.

El control de versiones y almacenamiento del código fuente se realizó mediante Git y GitHub.

## Autor

**Carlos Rodríguez**

Proyecto académico desarrollado en el Instituto Tecnológico de las Américas (ITLA).

---

**Repositorio:** https://github.com/carlosgustavo040630/Sistema-Gestion-Inventario