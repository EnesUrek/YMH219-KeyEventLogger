using System.Text;

namespace KeyEventLogger;

/// <summary>
/// Kayıt durumunu, kayıt listesini ve tuş istatistiklerini yöneten sınıf.
/// Yalnızca kendisine form tarafından iletilen olayları işler; sistem genelinde
/// (global hook) hiçbir dinleme yapmaz.
/// </summary>
public class KeyLogger
{
    private readonly List<KeyLogEntry> _entries = new();
    private readonly Dictionary<string, int> _keyCounts = new();

    public bool IsRecording { get; private set; }
    public IReadOnlyList<KeyLogEntry> Entries => _entries;
    public int TotalKeyPresses { get; private set; }

    /// <summary>Kayıt başlatıldığında veya durdurulduğunda tetiklenir.</summary>
    public event EventHandler RecordingStateChanged;

    public void Start()
    {
        if (IsRecording) return;
        IsRecording = true;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        if (!IsRecording) return;
        IsRecording = false;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        _entries.Clear();
        _keyCounts.Clear();
        TotalKeyPresses = 0;
    }

    /// <summary>
    /// Kayıt aktifse olayı listeye ekler ve oluşturulan kaydı döndürür.
    /// Kayıt kapalıysa null döner.
    /// </summary>
    public KeyLogEntry Log(Keys keyData, string eventType)
    {
        if (!IsRecording) return null;

        var entry = new KeyLogEntry(DateTime.Now, eventType, FormatKey(keyData));
        _entries.Add(entry);

        if (eventType == "KeyDown")
        {
            TotalKeyPresses++;
            string key = (keyData & Keys.KeyCode).ToString();
            _keyCounts[key] = _keyCounts.GetValueOrDefault(key) + 1;
        }

        return entry;
    }

    /// <summary>En sık basılan tuşları (tuş, adet) olarak döndürür.</summary>
    public IEnumerable<KeyValuePair<string, int>> GetTopKeys(int count)
    {
        return _keyCounts.OrderByDescending(k => k.Value).Take(count);
    }

    /// <summary>Kayıtları UTF-8 metin dosyasına yazar.</summary>
    public void SaveToFile(string path)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);
        writer.WriteLine("Key Event Logger - Kayıt Dosyası");
        writer.WriteLine($"Oluşturulma zamanı : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine($"Toplam kayıt       : {_entries.Count}");
        writer.WriteLine($"Toplam tuş basımı  : {TotalKeyPresses}");
        writer.WriteLine(new string('-', 50));
        foreach (var entry in _entries)
        {
            writer.WriteLine(entry.ToString());
        }
    }

    /// <summary>Tuş + değiştirici tuşları okunabilir metne çevirir (örn. "Ctrl + Shift + A").</summary>
    public static string FormatKey(Keys keyData)
    {
        var parts = new List<string>();
        if ((keyData & Keys.Control) == Keys.Control) parts.Add("Ctrl");
        if ((keyData & Keys.Shift) == Keys.Shift) parts.Add("Shift");
        if ((keyData & Keys.Alt) == Keys.Alt) parts.Add("Alt");

        Keys keyCode = keyData & Keys.KeyCode;
        bool isModifierOnly = keyCode is Keys.ControlKey or Keys.ShiftKey or Keys.Menu
                              or Keys.LControlKey or Keys.RControlKey
                              or Keys.LShiftKey or Keys.RShiftKey
                              or Keys.LMenu or Keys.RMenu;

        if (!isModifierOnly || parts.Count == 0)
        {
            parts.Add(keyCode.ToString());
        }

        return string.Join(" + ", parts);
    }
}
