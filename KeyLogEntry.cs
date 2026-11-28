namespace KeyEventLogger;

/// <summary>
/// Tek bir tus olayinin kaydi: hangi tus ve ne zaman basildi.
/// Olusturulduktan sonra degistirilemez (immutable).
/// </summary>
public sealed class KeyLogEntry
{
    public DateTime Timestamp { get; }
    public string KeyName { get; }

    public KeyLogEntry(string keyName)
    {
        KeyName = keyName;
        Timestamp = DateTime.Now;
    }

    // Hem ekranda hem .txt dosyasinda ayni bicimde gorunur.
    public override string ToString()
    {
        return $"[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] {KeyName}";
    }
}
