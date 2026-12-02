using XamppMysqlRecoveryTool.Forms;
using XamppMysqlRecoveryTool.Services;

namespace XamppMysqlRecoveryTool;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using var logger = new LoggerService();
            var fileService = new FileService();
            var recoveryService = new RecoveryService(fileService, logger);
            Application.Run(new MainForm(recoveryService, logger));
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(
                $"No se pudo acceder a la carpeta de logs. Ejecute la aplicación con permisos adecuados.\n\n{ex.Message}",
                "Error de permisos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (IOException ex)
        {
            MessageBox.Show(
                $"No se pudo inicializar la aplicación.\n\n{ex.Message}",
                "Error de inicio",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
