namespace XamppMysqlRecoveryTool.Helpers;

public static class ExceptionMessageHelper
{
    public static string GetFriendlyMessage(Exception exception) =>
        exception switch
        {
            FileNotFoundException fileNotFound when fileNotFound.Message.Contains(
                "ibdata1",
                StringComparison.OrdinalIgnoreCase) =>
                "No se encontró el archivo ibdata1 en la carpeta data original.",
            DirectoryNotFoundException =>
                "No se encontró una de las carpetas requeridas. Verifique la ruta y las carpetas data y backup.",
            UnauthorizedAccessException =>
                "Permisos insuficientes para leer o escribir en la carpeta seleccionada. Ejecute la aplicación con permisos adecuados.",
            IOException =>
                "Ocurrió un error de lectura o escritura. Compruebe que los archivos no estén bloqueados y que haya espacio disponible.",
            ArgumentException =>
                "La ruta no es válida. Seleccione la carpeta mysql de XAMPP.",
            InvalidOperationException =>
                exception.Message,
            _ =>
                "Ocurrió un error inesperado durante la recuperación. Consulte el archivo de log para más detalles."
        };
}
