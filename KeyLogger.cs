using System.Text;

namespace KeyEventLogger;

/// <summary>
/// Kayit durumunu ve kayit listesini yonetir. Arayuz kontrollerini bilmez;
/// arayuz bu sinifin olaylarina (event) abone olarak kendini gunceller.
/// </summary>
public class KeyLogger
{
    private readonly List<KeyLogEntry> _entries = new();

    public bool IsRecording { get; private set; }
    public int Count => _entries.Count;

    // Arayuzun haberdar olmasi icin olaylar
    public event Action<KeyLogEntry>? EntryAdded;
    public event Action? Cleared;
    public event Action? RecordingChanged;

    public void Start()
    {
        if (IsRecording) return;
        IsRecording = true;
        RecordingChanged?.Invoke();
    }

    public void Stop()
    {
        if (!IsRecording) return;
        IsRecording = false;
        RecordingChanged?.Invoke();
    }

    public void Clear()
    {
        _entries.Clear();
        Cleared?.Invoke();
    }

    /// <summary>
    /// Bir tus olayini kaydeder. Kayit kapaliysa hicbir sey yapmaz.
    /// </summary>
    public void Record(Keys keyCode, Keys modifiers)
    {
        if (!IsRecording) return;

        string name = keyCode.ToString();
        if (modifiers != Keys.None)
        {
            name += $" ({modifiers})";
        }

        var entry = new KeyLogEntry(name);
        _entries.Add(entry);
        EntryAdded?.Invoke(entry);
    }

    /// <summary>
    /// Kayitlari UTF-8 bir .txt dosyasina yazar.
    /// Dosya hatalari (IOException vb.) cagiran tarafa iletilir.
    /// </summary>
    public void SaveToFile(string path)
    {
        if (_entries.Count == 0)
        {
            throw new InvalidOperationException("Kaydedilecek kayit yok.");
        }

        using var writer = new StreamWriter(path, false, Encoding.UTF8);
        foreach (var entry in _entries)
        {
            writer.WriteLine(entry.ToString());
        }
    }
}
