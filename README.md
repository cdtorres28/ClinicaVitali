# Clínica Vitali
### API para la gestión de una clínica médica

## Descripción
Proyecto académico desarrollado para el curso Análisis y Diseño de Sistemas. Consiste en una API para administrar pacientes, citas médicas y médicos de la Clínica Vitali.

## Tecnologías
- C#
- ASP.NET Core
- .NET 9
- JSON para almacenamiento de datos
- Postman para pruebas de la API
- Git y GitHub para control de versiones

## Estructura del proyecto

- `Autenticación/`: mecanismo de autenticación.
- `Controllers/`: controladores de pacientes, citas y médicos.
- `Data/`: consultas y operaciones sobre los archivos JSON.
- `Modelo/`: modelos de las entidades del sistema.
- `Archivos/`: almacenamiento de datos JSON.
- `Properties/`: configuración de ejecución.
- `Program.cs`: configuración e inicio de la API.

## Funcionalidades

### Pacientes
- Registrar pacientes.
- Consultar todos los pacientes.
- Buscar pacientes por cédula.
- Actualizar información mediante PUT.
- Eliminar pacientes.

### Citas médicas
- Registrar citas.
- Consultar todas las citas.
- Buscar citas por identificador.
- Actualizar información mediante PUT.
- Cancelar citas.

### Médicos
- Registrar médicos.
- Consultar todos los médicos.
- Buscar médicos por identificador.
- Actualizar información mediante PUT.
- Inactivar médicos.

Las operaciones PUT permiten modificar únicamente los campos enviados, conservando los demás valores.

## Almacenamiento
Los registros se almacenan en archivos JSON dentro de la carpeta `Archivos`:
- `pacientes.json`
- `medicos.json`
- `citas.json`

## Autenticación
La API incorpora un mecanismo de autenticación para controlar el acceso a sus operaciones y proteger los recursos del sistema.

## Ejecución del proyecto
1. Abrir `ClinicaVitali.sln` en Visual Studio.
2. Restaurar los paquetes del proyecto.
3. Ejecutar la aplicación.
4. Utilizar la dirección HTTPS local que proporciona Visual Studio para realizar las solicitudes.

## Pruebas
Las pruebas de los métodos GET, POST, PUT y DELETE se realizan mediante una colección de Postman denominada **Clinica Vitali**.

## Autor
Cindy Torres
