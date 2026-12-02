namespace XamppMysqlRecoveryTool.Services;

public sealed class FileService
{
    private static readonly HashSet<string> ExcludedDatabaseDirectories =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "mysql",
            "performance_schema",
            "phpmyadmin"
        };

    public int CopyDirectoryContents(string sourceDirectory, string destinationDirectory)
    {
        if (!Directory.Exists(sourceDirectory))
        {
            throw new DirectoryNotFoundException($"No se encontró la carpeta de origen: {sourceDirectory}");
        }

        Directory.CreateDirectory(destinationDirectory);
        var pendingDirectories = new Stack<(string Source, string Destination)>();
        pendingDirectories.Push((sourceDirectory, destinationDirectory));
        var copiedFiles = 0;

        while (pendingDirectories.Count > 0)
        {
            var (currentSource, currentDestination) = pendingDirectories.Pop();

            foreach (var sourceEntry in Directory.EnumerateFileSystemEntries(currentSource))
            {
                var attributes = File.GetAttributes(sourceEntry);
                if ((attributes & FileAttributes.ReparsePoint) != 0)
                {
                    throw new IOException($"No se admite un enlace simbólico o punto de reanálisis: {sourceEntry}");
                }

                var destinationEntry = Path.Combine(
                    currentDestination,
                    Path.GetFileName(sourceEntry));

                if ((attributes & FileAttributes.Directory) != 0)
                {
                    Directory.CreateDirectory(destinationEntry);
                    pendingDirectories.Push((sourceEntry, destinationEntry));
                    continue;
                }

                File.Copy(sourceEntry, destinationEntry, overwrite: true);
                copiedFiles++;
            }
        }

        return copiedFiles;
    }

    public int CopyDatabaseDirectories(string previousDataDirectory, string newDataDirectory)
    {
        var copiedFiles = 0;
        foreach (var sourceDirectory in Directory.EnumerateDirectories(previousDataDirectory))
        {
            var directoryName = Path.GetFileName(sourceDirectory);
            if (ExcludedDatabaseDirectories.Contains(directoryName))
            {
                continue;
            }

            var destinationDirectory = Path.Combine(newDataDirectory, directoryName);
            copiedFiles += CopyDirectoryContents(sourceDirectory, destinationDirectory);
        }

        return copiedFiles;
    }

    public void CopyFile(string sourceFile, string destinationFile)
    {
        var destinationDirectory = Path.GetDirectoryName(destinationFile);
        if (string.IsNullOrEmpty(destinationDirectory))
        {
            throw new IOException($"No se pudo determinar la carpeta de destino para: {destinationFile}");
        }

        Directory.CreateDirectory(destinationDirectory);
        File.Copy(sourceFile, destinationFile, overwrite: true);
    }
}
