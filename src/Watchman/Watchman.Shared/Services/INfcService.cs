namespace Watchman.Shared.Services;

public interface INfcService
{
    /// <summary>
    /// Check if NFC is available on the device
    /// </summary>
    bool IsAvailable { get; }

    /// <summary>
    /// Check if NFC is enabled on the device
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Start listening for NFC tags
    /// </summary>
    Task StartListeningAsync();

    /// <summary>
    /// Stop listening for NFC tags
    /// </summary>
    Task StopListeningAsync();

    /// <summary>
    /// Event fired when an NFC tag is detected
    /// </summary>
    event EventHandler<NfcTagInfo> TagDetected;

    /// <summary>
    /// Event fired when NFC availability changes
    /// </summary>
    event EventHandler<bool> AvailabilityChanged;
}

public class NfcTagInfo
{
    public string? Id { get; set; }
    public string? Type { get; set; }
    public string? Content { get; set; }
    public DateTime DetectedAt { get; set; }
    public Dictionary<string, object> TechnicalInfo { get; set; } = new();
}