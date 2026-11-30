namespace KeyEventLogger;

/// <summary>
/// Ana pencere. KeyPreview özelliği sayesinde form, yalnızca KENDİ penceresi
/// odaktayken basılan tuşların KeyDown/KeyUp olaylarını alır.
/// </summary>
public class MainForm : Form
{
    private readonly KeyLogger _logger = new();

    private Button btnStart;
    private Button btnStop;
    private Button btnClear;
    private Button btnSave;
    private CheckBox chkKeyUp;
    private Label lblStatus;
    private Label lblFocus;
    private ListBox lstLog;
    private Label lblStats;

    public MainForm()
    {
        BuildUi();

        KeyPreview = true;               // Alt kontrollerden önce formun olayları alması için
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        Activated += (s, e) => UpdateFocusInfo(true);
        Deactivate += (s, e) => UpdateFocusInfo(false);

        _logger.RecordingStateChanged += (s, e) => UpdateUi();
        UpdateUi();
        UpdateStats();
    }

    private void BuildUi()
    {
        Text = "Key Event Logger (Eğitsel) - YMH219";
        ClientSize = new Size(760, 520);
        MinimumSize = new Size(620, 400);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);

        lstLog = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10F),
            IntegralHeight = false,
            HorizontalScrollbar = true
        };

        lblStats = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            Padding = new Padding(8, 4, 8, 4),
            BackColor = Color.FromArgb(240, 240, 240)
        };

        var statusPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(8, 4, 8, 4) };
        lblStatus = new Label
        {
            Dock = DockStyle.Left,
            Width = 230,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.White
        };
        lblFocus = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0)
        };
        statusPanel.Controls.Add(lblFocus);
        statusPanel.Controls.Add(lblStatus);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(6, 6, 6, 0),
            WrapContents = false
        };
        btnStart = CreateButton("▶ Başlat", BtnStart_Click);
        btnStop = CreateButton("■ Durdur", BtnStop_Click);
        btnClear = CreateButton("Temizle", BtnClear_Click);
        btnSave = CreateButton("TXT Kaydet", BtnSave_Click);
        chkKeyUp = new CheckBox
        {
            Text = "KeyUp olaylarını da kaydet",
            AutoSize = true,
            Margin = new Padding(12, 8, 3, 3),
            TabStop = false
        };
        buttonPanel.Controls.AddRange(new Control[] { btnStart, btnStop, btnClear, btnSave, chkKeyUp });

        // Dock sırası: önce Fill, sonra kenarlar eklenir.
        Controls.Add(lstLog);
        Controls.Add(lblStats);
        Controls.Add(statusPanel);
        Controls.Add(buttonPanel);
    }

    private Button CreateButton(string text, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            Width = 110,
            Height = 32,
            TabStop = false   // Boşluk/Enter tuşları butonu tetiklemesin diye
        };
        button.Click += onClick;
        button.Click += (s, e) => lstLog.Focus();
        return button;
    }

    // ---------------- Klavye olayları ----------------

    private void MainForm_KeyDown(object sender, KeyEventArgs e)
    {
        AddEntry(_logger.Log(e.KeyData, "KeyDown"));
    }

    private void MainForm_KeyUp(object sender, KeyEventArgs e)
    {
        if (chkKeyUp.Checked)
        {
            AddEntry(_logger.Log(e.KeyData, "KeyUp"));
        }
    }

    private void AddEntry(KeyLogEntry entry)
    {
        if (entry == null) return;   // Kayıt kapalı
        lstLog.Items.Add(entry);
        lstLog.TopIndex = Math.Max(0, lstLog.Items.Count - 1);
        UpdateStats();
    }

    // ---------------- Buton olayları ----------------

    private void BtnStart_Click(object sender, EventArgs e) => _logger.Start();

    private void BtnStop_Click(object sender, EventArgs e) => _logger.Stop();

    private void BtnClear_Click(object sender, EventArgs e)
    {
        _logger.Clear();
        lstLog.Items.Clear();
        UpdateStats();
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (_logger.Entries.Count == 0)
        {
            MessageBox.Show("Kaydedilecek kayıt bulunmuyor.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"tus_kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _logger.SaveToFile(dialog.FileName);
            MessageBox.Show("Kayıtlar dosyaya kaydedildi:\n" + dialog.FileName, "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------------- Arayüz güncelleme ----------------

    private void UpdateUi()
    {
        bool recording = _logger.IsRecording;
        btnStart.Enabled = !recording;
        btnStop.Enabled = recording;
        lblStatus.Text = recording ? "● KAYIT AKTİF" : "■ KAYIT DURDURULDU";
        lblStatus.BackColor = recording ? Color.FromArgb(200, 40, 40) : Color.DimGray;
    }

    private void UpdateFocusInfo(bool focused)
    {
        lblFocus.Text = focused
            ? "Pencere odakta: tuşlar yalnızca bu pencere aktifken yakalanır."
            : "Pencere odakta değil: başka uygulamalardaki tuşlar KAYDEDİLMEZ.";
        lblFocus.ForeColor = focused ? Color.DarkGreen : Color.DarkOrange;
    }

    private void UpdateStats()
    {
        var top = _logger.GetTopKeys(5).Select(k => $"{k.Key} ({k.Value})");
        string topText = string.Join(", ", top);
        lblStats.Text = $"Toplam kayıt: {_logger.Entries.Count}    Toplam tuş basımı: {_logger.TotalKeyPresses}\n" +
                        $"En sık basılan tuşlar: {(topText.Length > 0 ? topText : "-")}";
    }
}
