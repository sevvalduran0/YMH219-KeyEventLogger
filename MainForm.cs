using System.Drawing;
using System.Windows.Forms;

namespace KeyEventLogger;

/// <summary>
/// Ana pencere. Yalnizca bu pencere aktifken olusan klavye olaylarini yakalar
/// (global hook, arka plan calismasi veya ag gonderimi YOKTUR).
/// </summary>
public class MainForm : Form
{
    private readonly KeyLogger _logger = new();

    private readonly ListBox _logListBox = new();
    private readonly Label _statusLabel = new();
    private readonly Label _countLabel = new();
    private readonly Button _startButton = new();
    private readonly Button _stopButton = new();
    private readonly Button _clearButton = new();
    private readonly Button _saveButton = new();

    public MainForm()
    {
        Text = "Key Event Logger (Egitsel)";
        ClientSize = new Size(640, 480);
        MinimumSize = new Size(520, 360);
        StartPosition = FormStartPosition.CenterScreen;

        // Butonlar odaktayken bile tus olaylarini once form gorsun.
        KeyPreview = true;
        KeyDown += MainForm_KeyDown;

        BuildUi();

        // Mantik sinifinin olaylarina abone ol
        _logger.EntryAdded += OnEntryAdded;
        _logger.Cleared += OnCleared;
        _logger.RecordingChanged += UpdateUi;

        UpdateUi();

        // Acilista odak bir butonda olmasin; liste kutusu odakta olsun.
        ActiveControl = _logListBox;
    }

    // ---------------- Arayuz olusturma ----------------

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

        // Kayit durumu gostergesi
        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.TextAlign = ContentAlignment.MiddleCenter;
        _statusLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _statusLabel.ForeColor = Color.White;

        // Kayit listesi
        _logListBox.Dock = DockStyle.Fill;
        _logListBox.IntegralHeight = false;
        _logListBox.SelectionMode = SelectionMode.None;
        _logListBox.Font = new Font("Consolas", 10F);

        // Butonlar
        ConfigureButton(_startButton, "Başlat", OnStartClick);
        ConfigureButton(_stopButton, "Durdur", OnStopClick);
        ConfigureButton(_clearButton, "Temizle", OnClearClick);
        ConfigureButton(_saveButton, "Kaydet (.txt)", OnSaveClick);

        _countLabel.AutoSize = true;
        _countLabel.Margin = new Padding(15, 10, 0, 0);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight
        };
        buttonPanel.Controls.Add(_startButton);
        buttonPanel.Controls.Add(_stopButton);
        buttonPanel.Controls.Add(_clearButton);
        buttonPanel.Controls.Add(_saveButton);
        buttonPanel.Controls.Add(_countLabel);

        root.Controls.Add(_statusLabel, 0, 0);
        root.Controls.Add(_logListBox, 0, 1);
        root.Controls.Add(buttonPanel, 0, 2);

        Controls.Add(root);
    }

    private static void ConfigureButton(Button button, string text, EventHandler onClick)
    {
        button.Text = text;
        button.Size = new Size(110, 34);
        button.Click += onClick;
    }

    // ---------------- Klavye olayi ----------------

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        // Kayit kapaliysa KeyLogger.Record zaten bir sey yapmaz.
        _logger.Record(e.KeyCode, e.Modifiers);
    }

    // ---------------- Buton olaylari ----------------

    private void OnStartClick(object? sender, EventArgs e)
    {
        _logger.Start();
        _logListBox.Focus();
    }

    private void OnStopClick(object? sender, EventArgs e)
    {
        _logger.Stop();
        _logListBox.Focus();
    }

    private void OnClearClick(object? sender, EventArgs e)
    {
        _logger.Clear();
        _logListBox.Focus();
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        if (_logger.Count == 0)
        {
            MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            _logListBox.Focus();
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            FileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                _logger.SaveToFile(dialog.FileName);
                MessageBox.Show("Kayıtlar dosyaya yazıldı.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Bu konuma yazma izniniz yok. Başka bir klasör seçin.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        _logListBox.Focus();
    }

    // ---------------- KeyLogger olaylarina tepki ----------------

    private void OnEntryAdded(KeyLogEntry entry)
    {
        _logListBox.Items.Add(entry.ToString());
        // Listeyi en son kayda kaydir
        _logListBox.TopIndex = _logListBox.Items.Count - 1;
        UpdateCountLabel();
    }

    private void OnCleared()
    {
        _logListBox.Items.Clear();
        UpdateCountLabel();
    }

    private void UpdateUi()
    {
        bool recording = _logger.IsRecording;

        _statusLabel.Text = recording ? "KAYIT: AÇIK" : "KAYIT: KAPALI";
        _statusLabel.BackColor = recording ? Color.SeaGreen : Color.Firebrick;

        _startButton.Enabled = !recording;
        _stopButton.Enabled = recording;

        UpdateCountLabel();
    }

    private void UpdateCountLabel()
    {
        _countLabel.Text = $"Toplam kayıt: {_logger.Count}";
    }
}
