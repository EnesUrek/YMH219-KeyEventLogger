namespace KeyEventLogger;

/// <summary>
/// Tek bir klavye olayının kaydını temsil eder (zaman, olay türü, tuş adı).
/// </summary>
public class KeyLogEntry
{
    public DateTime Time { get; }
    public string EventType { get; }
    public string KeyName { get; }

    public KeyLogEntry(DateTime time, string eventType, string keyName)
    {
        Time = time;
        EventType = eventType;
        KeyName = keyName;
    }

    public override string ToString()
    {
        return $"[{Time:dd.MM.yyyy HH:mm:ss.fff}]  {EventType,-7}  {KeyName}";
    }
}
