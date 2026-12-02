# XamppMysqlRecoveryTool

Aplicación WinForms para Windows que recupera la carpeta de datos de MySQL de XAMPP
a partir de `mysql\backup` y conserva la carpeta de datos anterior.

## Requisitos para compilar

- Windows
- Visual Studio 2022 con la carga de trabajo **Desarrollo de escritorio de .NET**
- .NET 8 SDK

## Abrir en Visual Studio

Abra `XamppMysqlRecoveryTool.sln` o `XamppMysqlRecoveryTool.csproj`. Restaure los
paquetes NuGet y compile la configuración Release.

## Publicar EXE

1. Instale el SDK de .NET 8 en el equipo de desarrollo y abra PowerShell en la
   carpeta que contiene `XamppMysqlRecoveryTool.csproj`.
2. Ejecute el comando de publicación Release para Windows x64:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

3. Espere a que finalice correctamente. El ejecutable distribuible estará en:

```text
bin\Release\net8.0-windows\win-x64\publish\ReparadorXampp.exe
```

4. Distribuya únicamente `ReparadorXampp.exe`. El runtime de .NET y los
   ensamblados administrados se incluyen en el EXE; el equipo Windows x64 de
   destino no necesita instalar .NET, el SDK ni Visual Studio.

El `.csproj` configura `net8.0-windows`, Windows Forms, `win-x64`,
Self-Contained y Single File por defecto. Los parámetros explícitos del comando
refuerzan esas opciones y permiten ver claramente el perfil de publicación.
Compruebe que `publish` contiene `ReparadorXampp.exe`; la configuración evita
archivos de símbolos separados. Las bibliotecas nativas necesarias se extraen
automáticamente al iniciar.

Las dependencias NuGet utilizadas (`Serilog` y `Serilog.Sinks.File`) son
ensamblados administrados y se empaquetan con la aplicación. El proyecto no
carga ensamblados dinámicamente por ruta ni depende de archivos de contenido
externos para iniciar.

## Uso y protección de datos

1. Detenga MySQL desde el Panel de Control de XAMPP antes de ejecutar la recuperación.
   La aplicación se niega a continuar si detecta un proceso `mysqld` en ejecución.
2. Seleccione la carpeta `mysql` de XAMPP (por ejemplo, `C:\xampp\mysql`).
3. Confirme la operación. Se requieren las carpetas `data` y `backup` y el archivo
   `data\ibdata1`.
4. La carpeta `data` existente se renombra a `data-old-yyyyMMdd-HHmmss`; si ese
   nombre ya existe, se añade un sufijo numérico. No se sobrescriben respaldos.
5. Se restaura el contenido de `backup`, `ibdata1` y las carpetas de bases de datos
   anteriores, excepto `mysql`, `performance_schema` y `phpmyadmin`.

Los errores de copia dejan intacta la carpeta `data-old-*` para permitir una
recuperación manual. Revise cuidadosamente la ruta seleccionada antes de confirmar.

Los mensajes se mantienen en memoria al iniciar la aplicación. La carpeta `logs` y
el archivo `logs\recovery.log` se crean únicamente al exportar el registro. Si no
hay permisos para escribir junto al ejecutable, se usa
`%LOCALAPPDATA%\XamppMysqlRecoveryTool\logs\recovery.log`. El log visible también
se guarda como archivo TXT en la ubicación elegida en el diálogo de exportación.
