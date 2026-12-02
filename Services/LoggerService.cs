using Serilog;
using XamppMysqlRecoveryTool.Models;

namespace XamppMysqlRecoveryTool.Services;

public sealed class LoggerService : IDisposable
{
    private readonly object _sync = new();
    private readonly List<LogEntry> _pendingEntries = [];
    private Serilog.ILogger? _fileLogger;

    public LoggerService()
    {
        LogDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
        LogFilePath = Path.Combine(LogDirectory, "recovery.log");
    }

    public string LogDirectory { get; private set; }
    public string LogFilePath { get; private set; }

    public event EventHandler<LogEntry>? EntryWritten;

    public void Log(LogLevel level, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var entry = new LogEntry(DateTime.Now, level, message);
        lock (_sync)
        {
            if (_fileLogger is null)
            {
                _pendingEntries.Add(entry);
            }
            else
            {
                WriteEntry(_fileLogger, entry);
            }
        }

        EntryWritten?.Invoke(this, entry);
    }

    public void EnableFileLogging()
    {
        lock (_sync)
        {
            if (_fileLogger is not null)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(LogDirectory);
            }
            catch (UnauthorizedAccessException)
            {
                LogDirectory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "XamppMysqlRecoveryTool",
                    "logs");
                LogFilePath = Path.Combine(LogDirectory, "recovery.log");
                Directory.CreateDirectory(LogDirectory);
            }

            var fileLogger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(
                    LogFilePath,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                    shared: true)
                .CreateLogger();

            foreach (var entry in _pendingEntries)
            {
                WriteEntry(fileLogger, entry);
            }

            _pendingEntries.Clear();
            _fileLogger = fileLogger;
        }
    }

    private static void WriteEntry(Serilog.ILogger logger, LogEntry entry)
    {
        switch (entry.Level)
        {
            case LogLevel.Info:
                logger.Information("{Message}", entry.Message);
                break;
            case LogLevel.Ok:
                logger.Information("[OK] {Message}", entry.Message);
                break;
            case LogLevel.Warning:
                logger.Warning("{Message}", entry.Message);
                break;
            case LogLevel.Error:
                logger.Error("{Message}", entry.Message);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(entry), entry.Level, "Nivel de log no válido.");
        }
    }

    public void Dispose()
    {
        lock (_sync)
        {
            if (_fileLogger is IDisposable disposableLogger)
            {
                disposableLogger.Dispose();
                _fileLogger = null;
            }
        }
    }
}
