using System.Drawing;
using System.Globalization;
using System.Text;
using XamppMysqlRecoveryTool.Helpers;
using XamppMysqlRecoveryTool.Models;
using XamppMysqlRecoveryTool.Services;

namespace XamppMysqlRecoveryTool.Forms;

public sealed class MainForm : Form
{
    private static readonly Color Navy = Color.FromArgb(25, 45, 75);
    private static readonly Color Accent = Color.FromArgb(35, 112, 210);
    private static readonly Color Surface = Color.White;
    private static readonly Color PageBackground = Color.FromArgb(242, 245, 249);

    private readonly RecoveryService _recoveryService;
    private readonly LoggerService _logger;
    private readonly TextBox _pathTextBox;
    private readonly RichTextBox _logBox;
    private readonly ProgressBar _progressBar;
    private readonly Label _progressLabel;
    private readonly Button _browseButton;
    private readonly Button _runButton;
    private readonly Button _clearButton;
    private readonly Button _openFolderButton;
    private readonly Button _exportButton;
    private readonly Button _exitButton;
    private readonly Label _progressPercentLabel;
    private bool _isBusy;

    public MainForm(RecoveryService recoveryService, LoggerService logger)
    {
        _recoveryService = recoveryService;
        _logger = logger;

        Text = "Recuperador de MySQL para XAMPP";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(800, 620);
        ClientSize = new Size(970, 720);
        BackColor = PageBackground;
        Font = new Font("Segoe UI", 9F);
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 16, 24, 12),
            ColumnCount = 1,
            RowCount = 6,
            BackColor = PageBackground
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        Controls.Add(layout);

        layout.Controls.Add(CreateHeader(), 0, 0);

        var pathCard = CreateCard();
        var pathLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(16, 10, 16, 10),
            BackColor = Surface
        };
        pathLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        pathLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var pathLabel = new Label
        {
            Text = "Ruta MySQL",
            Dock = DockStyle.Fill,
            ForeColor = Navy,
            Font = new Font(Font, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var pathInputLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Surface
        };
        pathInputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pathInputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116));
        _pathTextBox = new TextBox
        {
            Text = @"C:\xampp\mysql",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 3, 10, 2)
        };
        _browseButton = CreateButton("Examinar", outlined: true);
        _browseButton.Dock = DockStyle.Fill;
        _browseButton.Margin = new Padding(0, 1, 0, 1);
        _browseButton.Click += BrowseButton_Click;
        pathInputLayout.Controls.Add(_pathTextBox, 0, 0);
        pathInputLayout.Controls.Add(_browseButton, 1, 0);
        pathLayout.Controls.Add(pathLabel, 0, 0);
        pathLayout.Controls.Add(pathInputLayout, 0, 1);
        pathCard.Controls.Add(pathLayout);
        layout.Controls.Add(pathCard, 0, 1);

        var logCard = CreateCard();
        var logLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(16, 10, 16, 14),
            BackColor = Surface
        };
        logLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        logLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var logTitle = new Label
        {
            Text = "Registro de actividad",
            Dock = DockStyle.Fill,
            ForeColor = Navy,
            Font = new Font(Font, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        _logBox = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(250, 251, 253),
            Font = new Font("Consolas", 9.5F),
            DetectUrls = false,
            HideSelection = false,
            WordWrap = false
        };
        logLayout.Controls.Add(logTitle, 0, 0);
        logLayout.Controls.Add(_logBox, 0, 1);
        logCard.Controls.Add(logLayout);
        layout.Controls.Add(logCard, 0, 2);

        var progressLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(2, 8, 2, 4),
            BackColor = PageBackground
        };
        progressLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        progressLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _progressLabel = new Label
        {
            Text = "Listo para iniciar",
            Dock = DockStyle.Fill,
            ForeColor = Navy,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _progressPercentLabel = new Label
        {
            Text = "0%",
            Dock = DockStyle.Fill,
            ForeColor = Navy,
            Font = new Font(Font, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight
        };
        _progressBar = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 100,
            Value = 0,
            Style = ProgressBarStyle.Continuous
        };
        progressLayout.Controls.Add(_progressLabel, 0, 0);
        progressLayout.Controls.Add(_progressPercentLabel, 1, 0);
        progressLayout.Controls.Add(_progressBar, 0, 1);
        progressLayout.SetColumnSpan(_progressBar, 2);
        layout.Controls.Add(progressLayout, 0, 3);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 4),
            BackColor = PageBackground
        };
        _runButton = CreateButton("Ejecutar recuperación");
        _runButton.Width = 190;
        _runButton.Click += RunButton_Click;
        _clearButton = CreateButton("Limpiar logs", outlined: true);
        _clearButton.Width = 118;
        _clearButton.Click += (_, _) => _logBox.Clear();
        _openFolderButton = CreateButton("Abrir carpeta", outlined: true);
        _openFolderButton.Width = 126;
        _openFolderButton.Click += OpenFolderButton_Click;
        _exportButton = CreateButton("Exportar log", outlined: true);
        _exportButton.Width = 118;
        _exportButton.Click += ExportButton_Click;
        _exitButton = CreateButton("Salir", outlined: true);
        _exitButton.Width = 80;
        _exitButton.Click += (_, _) => Close();
        actions.Controls.AddRange(
        [
            _runButton,
            _clearButton,
            _openFolderButton,
            _exportButton,
            _exitButton
        ]);
        layout.Controls.Add(actions, 0, 4);

        var footer = new Label
        {
            Text = $"Los datos anteriores se conservan en una carpeta data-old.    v{Application.ProductVersion}",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(100, 113, 130),
            TextAlign = ContentAlignment.MiddleRight
        };
        layout.Controls.Add(footer, 0, 5);

        _logger.EntryWritten += Logger_EntryWritten;
        FormClosing += MainForm_FormClosing;
        _logger.Log(LogLevel.Info, "Aplicación iniciada. Seleccione la carpeta mysql de XAMPP.");
    }

    private static Panel CreateCard() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = Surface,
        Padding = new Padding(1),
        Margin = new Padding(0, 4, 0, 4)
    };

    private static Panel CreateHeader()
    {
        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Navy,
            Padding = new Padding(18, 8, 18, 8),
            Margin = new Padding(0, 0, 0, 8)
        };
        header.Controls.Add(new Label
        {
            Text = "Recuperador de MySQL para XAMPP",
            Dock = DockStyle.Top,
            Height = 36,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        });
        header.Controls.Add(new Label
        {
            Text = "Restaura la estructura de datos a partir del respaldo local.",
            Dock = DockStyle.Bottom,
            Height = 24,
            ForeColor = Color.FromArgb(211, 222, 237),
            Font = new Font("Segoe UI", 9F),
            TextAlign = ContentAlignment.MiddleLeft
        });
        return header;
    }

    private static Button CreateButton(string text, bool outlined = false)
    {
        var button = new Button
        {
            Text = text,
            Height = 38,
            FlatStyle = FlatStyle.Flat,
            BackColor = outlined ? Surface : Accent,
            ForeColor = outlined ? Navy : Color.White,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 2, 8, 2),
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderColor = outlined ? Color.FromArgb(205, 215, 227) : Accent;
        button.FlatAppearance.BorderSize = 1;
        return button;
    }

    private void BrowseButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Seleccione la carpeta mysql de XAMPP",
            UseDescriptionForTitle = true,
            SelectedPath = Directory.Exists(_pathTextBox.Text) ? _pathTextBox.Text : @"C:\xampp"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _pathTextBox.Text = dialog.SelectedPath;
        }
    }

    private async void RunButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_pathTextBox.Text))
        {
            ShowError("Indique la ruta de la carpeta mysql de XAMPP.");
            return;
        }

        var confirmation = MessageBox.Show(
            this,
            "Se realizará una recuperación de MySQL.\n\nLa carpeta data existente se conservará como data-old.\n\n¿Desea continuar?",
            "Confirmar recuperación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        SetBusy(true);
        _progressBar.Value = 0;
        var progress = new Progress<RecoveryProgress>(update =>
        {
            _progressBar.Value = Math.Clamp(update.Percent, 0, 100);
            _progressLabel.Text = update.Message;
            _progressPercentLabel.Text = $"{update.Percent}%";
        });

        try
        {
            var result = await Task.Run(() => _recoveryService.Recover(_pathTextBox.Text, progress));
            _progressBar.Value = 100;
            _progressLabel.Text = "Recuperación completada";
            ShowRecoverySummary(result);
        }
        catch (Exception ex)
        {
            _logger.Log(LogLevel.Error, ex.ToString());
            ShowError(ExceptionMessageHelper.GetFriendlyMessage(ex));
            _progressLabel.Text = "La recuperación no se completó";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void ShowRecoverySummary(RecoveryResult result)
    {
        var summary = new StringBuilder()
            .AppendLine("RESUMEN DE RECUPERACIÓN")
            .AppendLine()
            .AppendLine($"Ruta: {result.MysqlPath}")
            .AppendLine($"Bases restauradas: {result.DatabasesRestored}")
            .AppendLine($"Archivos copiados: {result.FilesCopied}")
            .AppendLine($"Tiempo total: {result.Elapsed.TotalSeconds.ToString("F1", CultureInfo.CurrentCulture)} segundos")
            .AppendLine("Estado: EXITOSO")
            .AppendLine()
            .Append($"Datos anteriores conservados en: {result.PreviousDataPath}")
            .ToString();

        MessageBox.Show(this, summary, "Recuperación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OpenFolderButton_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!Directory.Exists(_pathTextBox.Text))
            {
                ShowError("La carpeta seleccionada no existe.");
                return;
            }

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = Path.GetFullPath(_pathTextBox.Text),
                UseShellExecute = true
            });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            ShowError($"No se pudo abrir la carpeta seleccionada.\n\n{ex.Message}");
        }
    }

    private void ExportButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Exportar registro de actividad",
            Filter = "Archivo de texto (*.txt)|*.txt",
            DefaultExt = "txt",
            AddExtension = true,
            FileName = $"recovery-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _logger.EnableFileLogging();
            File.WriteAllText(dialog.FileName, _logBox.Text, Encoding.UTF8);
            MessageBox.Show(this, "El registro se exportó correctamente.", "Exportación completada",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError($"No se pudo guardar el archivo de log.\n\n{ex.Message}");
        }
    }

    private void Logger_EntryWritten(object? sender, LogEntry entry)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => AppendLogEntry(entry)));
            return;
        }

        AppendLogEntry(entry);
    }

    private void AppendLogEntry(LogEntry entry)
    {
        var (label, color) = entry.Level switch
        {
            LogLevel.Info => ("INFO ", Color.FromArgb(35, 104, 190)),
            LogLevel.Ok => ("OK   ", Color.FromArgb(33, 135, 80)),
            LogLevel.Warning => ("WARN ", Color.FromArgb(205, 119, 24)),
            LogLevel.Error => ("ERROR", Color.FromArgb(190, 48, 48)),
            _ => ("INFO ", Color.FromArgb(35, 104, 190))
        };
        var line = $"{entry.Timestamp:yyyy-MM-dd HH:mm:ss} [{label}] {entry.Message}{Environment.NewLine}";
        _logBox.SelectionStart = _logBox.TextLength;
        _logBox.SelectionLength = 0;
        _logBox.SelectionColor = color;
        _logBox.AppendText(line);
        _logBox.SelectionColor = _logBox.ForeColor;
        _logBox.SelectionStart = _logBox.TextLength;
        _logBox.ScrollToCaret();
    }

    private void SetBusy(bool busy)
    {
        _isBusy = busy;
        _pathTextBox.Enabled = !busy;
        _browseButton.Enabled = !busy;
        _runButton.Enabled = !busy;
        _clearButton.Enabled = !busy;
        _openFolderButton.Enabled = !busy;
        _exportButton.Enabled = !busy;
        _exitButton.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_isBusy)
        {
            e.Cancel = true;
            return;
        }

        _logger.EntryWritten -= Logger_EntryWritten;
    }

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "No se pudo completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
