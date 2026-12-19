# Biblioteca

Sistema de gestión de biblioteca.

<img src="imagenes/login.png" alt="Inicio de sesión" width="48%"> <img src="imagenes/libros.png" alt="Pantalla de libros" width="49%">

# Guía de instalación y uso

## Instalación

Requisitos: Windows 10 u 11, .NET Framework 4.8 y PostgreSQL 12 o superior (probado con la versión 16).

1. Instalar PostgreSQL y disponer de un rol con permiso para crear bases de datos (por defecto, `postgres`).
2. Descomprimir la aplicación en un directorio con permisos de escritura, fuera de `Program Files`, ya que el log se genera junto al ejecutable.
3. Crear `conexion.config` y completar la cadena de conexión.
4. Crear `mail.config` con los datos de la cuenta SMTP. En Gmail se requiere una contraseña de aplicación. Sin este archivo la aplicación funciona, pero los avisos se registran como "Con error".
5. Ejecutar `Biblioteca.exe`. En el primer inicio se crea la base de datos, se aplican las migraciones y se solicita el alta del primer administrador.

Para compilar desde el código fuente, abrir `Biblioteca.sln`, ubicar los dos archivos en `Biblioteca.UI` y ejecutar. Si el código se descarga como zip, conviene desbloquearlo antes de extraerlo: de lo contrario, Visual Studio rechaza los archivos `.resx`. Las pruebas unitarias se ejecutan desde el Explorador de pruebas.

## Configuración

`conexion.config`, la conexión a PostgreSQL:

```xml
<?xml version="1.0" encoding="utf-8"?>
<connectionStrings>
  <add name="Biblioteca" providerName="Npgsql"
       connectionString="Host=localhost;Port=5432;Database=biblioteca;Username=postgres;Password=ESCRIBIR_ACA_LA_CONTRASEÑA_DE_POSTGRES" />
</connectionStrings>
```

- `Host` y `Port`: el servidor de PostgreSQL (por defecto, `localhost` y `5432`).
- `Database`: el nombre de la base. Si no existe, la aplicación la crea.
- `Username` y `Password`: un rol con permiso para crear bases de datos.

`mail.config`, el servidor SMTP de los avisos:

```xml
<?xml version="1.0" encoding="utf-8"?>
<smtp from="cuenta@gmail.com" deliveryMethod="Network">
  <network host="smtp.gmail.com" port="587" enableSsl="true"
           userName="cuenta@gmail.com" password="ESCRIBIR_ACA_LA_CONTRASEÑA_DE_APLICACION" />
</smtp>
```

- `from`: el remitente de los avisos.
- `host`, `port` y `enableSsl`: el servidor SMTP. Para Gmail, `smtp.gmail.com`, `587` y `true`.
- `userName` y `password`: la cuenta y su contraseña. Gmail exige una contraseña de aplicación (16 letras, sin espacios), que se genera desde la cuenta de Google con la verificación en dos pasos activada.


## Uso

Entrás con tu usuario de administrador y usás el menú de la izquierda:

- Libros: "Catalogo" busca un libro en Open Library y lo importa con sus ejemplares. En la lista podés agregar o dar de baja ejemplares y actualizar los datos del libro.
- Usuarios: alta de usuarios simples y administradores, baja y reactivación. La ficha muestra el puntaje y los préstamos de cada usuario.
- Nuevo préstamo: elegir el usuario, el libro y los días (de 5 al máximo que le da su puntaje).
- Devoluciones: elegís el préstamo y el estado del ejemplar. La pantalla muestra los puntos que suma o pierde el usuario.
- Próximos a vencer: los préstamos que vencen en los próximos 7 días.
- Notificaciones: los avisos enviados y su resultado. Los avisos salen solos al abrir la aplicación y cada 12 horas, cuando faltan 2 días hábiles para el vencimiento.

Un préstamo dura 5 días hábiles, más 1 por cada 5 puntos, hasta 15. Devolver a tiempo y en buen estado suma 5 puntos. Si vuelve en mal estado resta 10, y cada día hábil de atraso resta 2. Nadie puede tener más de 3 préstamos a la vez, ni llevarse otro si tiene uno vencido.

## Pruebas

Las pruebas unitarias están en `Biblioteca.PruebasUnitarias` (xUnit). Se ejecutan desde el Explorador de pruebas de Visual Studio.

## Diagrama de clases

Al hacer clic se abre en tamaño completo.

[![Diagrama de clases](Diagrama%20de%20clases.svg)](Diagrama%20de%20clases.svg?raw=true)
