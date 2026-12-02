using System.Diagnostics;
using XamppMysqlRecoveryTool.Models;

namespace XamppMysqlRecoveryTool.Services;

public sealed class RecoveryService
{
    private readonly FileService _fileService;
    private readonly LoggerService _logger;

    public RecoveryService(FileService fileService, LoggerService logger)
    {
        _fileService = fileService;
        _logger = logger;
    }

    public RecoveryResult Recover(string requestedMysqlPath, IProgress<RecoveryProgress>? progress = null)
    {
        var mysqlPath = ValidateAndNormalizePath(requestedMysqlPath);
        var dataPath = Path.Combine(mysqlPath, "data");
        var backupPath = Path.Combine(mysqlPath, "backup");
        var ibdataPath = Path.Combine(dataPath, "ibdata1");

        _logger.Log(LogLevel.Info, "Iniciando recuperación...");
        progress?.Report(new RecoveryProgress(0, "Verificando directorios"));

        if (!Directory.Exists(dataPath))
        {
            throw new DirectoryNotFoundException($"No se encontró la carpeta data: {dataPath}");
        }

        _logger.Log(LogLevel.Ok, "Carpeta data encontrada.");
        if (!Directory.Exists(backupPath))
        {
            throw new DirectoryNotFoundException($"No se encontró la carpeta backup: {backupPath}");
        }

        _logger.Log(LogLevel.Ok, "Carpeta backup encontrada.");
        if (!File.Exists(ibdataPath))
        {
            throw new FileNotFoundException("No se encontró el archivo ibdata1.", ibdataPath);
        }

        _logger.Log(LogLevel.Ok, "Archivo ibdata1 encontrado.");

        var mysqlProcesses = Process.GetProcessesByName("mysqld");
        var mysqlIsRunning = mysqlProcesses.Length > 0;
        foreach (var process in mysqlProcesses)
        {
            process.Dispose();
        }

        if (mysqlIsRunning)
        {
            throw new InvalidOperationException(
                "MySQL está en ejecución. Detenga MySQL desde el Panel de Control de XAMPP antes de continuar.");
        }

        var stopwatch = Stopwatch.StartNew();
        var previousDataPath = GetUniquePreviousDataPath(mysqlPath);
        _logger.Log(LogLevel.Info, "Renombrando la carpeta data actual para conservarla como respaldo.");
        Directory.Move(dataPath, previousDataPath);

        _logger.Log(LogLevel.Info, "Creando una nueva carpeta data.");
        Directory.CreateDirectory(dataPath);

        _logger.Log(LogLevel.Info, "Copiando el contenido de backup...");
        var filesCopied = _fileService.CopyDirectoryContents(backupPath, dataPath);
        progress?.Report(new RecoveryProgress(25, "Copia de backup completada"));
        _logger.Log(LogLevel.Ok, $"Contenido de backup copiado ({filesCopied} archivos).");

        _logger.Log(LogLevel.Info, "Restaurando ibdata1...");
        _fileService.CopyFile(
            sourceFile: Path.Combine(previousDataPath, "ibdata1"),
            destinationFile: Path.Combine(dataPath, "ibdata1"));
        filesCopied++;
        progress?.Report(new RecoveryProgress(50, "ibdata1 restaurado"));
        _logger.Log(LogLevel.Ok, "Archivo ibdata1 restaurado.");

        _logger.Log(LogLevel.Info, "Restaurando carpetas de bases de datos...");
        var databaseDirectories = Directory.EnumerateDirectories(previousDataPath)
            .Count(directory => !IsExcludedDatabaseDirectory(Path.GetFileName(directory)));
        filesCopied += _fileService.CopyDatabaseDirectories(previousDataPath, dataPath);
        progress?.Report(new RecoveryProgress(75, "Carpetas de bases de datos restauradas"));
        _logger.Log(LogLevel.Ok, $"{databaseDirectories} carpetas de bases de datos restauradas.");

        stopwatch.Stop();
        var result = new RecoveryResult(
            mysqlPath,
            databaseDirectories,
            filesCopied,
            stopwatch.Elapsed,
            previousDataPath);

        LogSummary(result);
        progress?.Report(new RecoveryProgress(100, "Recuperación completada"));
        _logger.Log(LogLevel.Ok, "Restauración completada.");
        return result;
    }

    private static string ValidateAndNormalizePath(string requestedPath)
    {
        if (string.IsNullOrWhiteSpace(requestedPath))
        {
            throw new ArgumentException("Indique la ruta de la carpeta MySQL de XAMPP.", nameof(requestedPath));
        }

        var mysqlPath = Path.GetFullPath(requestedPath.Trim());
        var directoryName = Path.GetFileName(Path.TrimEndingDirectorySeparator(mysqlPath));
        if (!string.Equals(directoryName, "mysql", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "La ruta debe apuntar a la carpeta mysql de XAMPP (por ejemplo, C:\\xampp\\mysql).",
                nameof(requestedPath));
        }

        if (!Directory.Exists(mysqlPath))
        {
            throw new DirectoryNotFoundException($"La ruta no existe: {mysqlPath}");
        }

        return mysqlPath;
    }

    private static string GetUniquePreviousDataPath(string mysqlPath)
    {
        var baseName = $"data-old-{DateTime.Now:yyyyMMdd-HHmmss}";
        var candidate = Path.Combine(mysqlPath, baseName);
        var suffix = 1;

        while (Directory.Exists(candidate) || File.Exists(candidate))
        {
            candidate = Path.Combine(mysqlPath, $"{baseName}-{suffix}");
            suffix++;
        }

        return candidate;
    }

    private static bool IsExcludedDatabaseDirectory(string directoryName) =>
        string.Equals(directoryName, "mysql", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(directoryName, "performance_schema", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(directoryName, "phpmyadmin", StringComparison.OrdinalIgnoreCase);

    private void LogSummary(RecoveryResult result)
    {
        _logger.Log(LogLevel.Info, "====================================================");
        _logger.Log(LogLevel.Info, "RESUMEN DE RECUPERACIÓN");
        _logger.Log(LogLevel.Info, $"Ruta: {result.MysqlPath}");
        _logger.Log(LogLevel.Info, $"Bases restauradas: {result.DatabasesRestored}");
        _logger.Log(LogLevel.Info, $"Archivos copiados: {result.FilesCopied}");
        _logger.Log(LogLevel.Info, $"Tiempo total: {result.Elapsed.TotalSeconds:F1} segundos");
        _logger.Log(LogLevel.Info, "Estado: EXITOSO");
        _logger.Log(LogLevel.Info, $"Datos anteriores conservados en: {result.PreviousDataPath}");
        _logger.Log(LogLevel.Info, "====================================================");
    }
}
