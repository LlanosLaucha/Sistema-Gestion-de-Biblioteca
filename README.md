# Sistema de Gestión de Biblioteca - Trabajo Práctico Integrador

Este proyecto es una aplicación de escritorio desarrollada en C# con Windows Forms para la gestión de socios y préstamos de una biblioteca.

## Integrantes del Grupo
* Llanos, Lautaro Jacobo Nicolas.
* Fernandez, Candela Anahí.
* Rodriguez, Lautaro Agustín.

## Descripción del Sistema
La aplicación permite realizar operaciones CRUD (Crear, Leer, Actualizar, Eliminar) para los socios y gestionar los préstamos de libros, aplicando reglas de negocio como el límite de préstamos por socio y la gestión de suspensiones por devoluciones tardías. La arquitectura está implementada en 5 capas desacopladas.

## Instrucciones para la Ejecución
1.  Clonar este repositorio.
2.  Ejecutar los scripts SQL (incluidos en la carpeta `Database` de este repositorio) en MySQL Workbench para crear la base de datos `biblioteca` y cargar los datos iniciales.
3.  Abrir el archivo `GestionBiblioteca.sln` con Visual Studio 2022 o superior.
4.  Asegurarse de que la contraseña en el archivo `Repository/Conexion.cs` coincida con la de su instancia de MySQL.
5.  Establecer el proyecto `View` como proyecto de inicio.
6.  Compilar y ejecutar la solución (F5).