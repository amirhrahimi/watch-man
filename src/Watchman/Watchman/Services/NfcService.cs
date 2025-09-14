using Plugin.NFC;
using Watchman.Shared.Services;

namespace Watchman.Services;

public class NfcService : INfcService
{
    public bool IsAvailable => CrossNFC.IsSupported;
    public bool IsEnabled => CrossNFC.Current.IsEnabled;

    public event EventHandler<NfcTagInfo>? TagDetected;
    public event EventHandler<bool>? AvailabilityChanged;

    public NfcService()
    {
        // Subscribe to NFC events
        CrossNFC.Current.OnMessageReceived += OnMessageReceived;
        CrossNFC.Current.OnTagDiscovered += OnTagDiscovered;
        CrossNFC.Current.OnNfcStatusChanged += OnNfcStatusChanged;
    }

    public async Task StartListeningAsync()
    {
        if (!IsAvailable)
            throw new NotSupportedException("NFC is not supported on this device");

        if (!IsEnabled)
            throw new InvalidOperationException("NFC is not enabled on this device");

        try
        {
            CrossNFC.Current.StartListening();
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to start NFC listening: {ex.Message}", ex);
        }
    }

    public async Task StopListeningAsync()
    {
        try
        {
            CrossNFC.Current.StopListening();
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to stop NFC listening: {ex.Message}", ex);
        }
    }

    private void OnMessageReceived(Plugin.NFC.ITagInfo tagInfo)
    {
        //if (tagInfo?.Records?.Any() == true)
        //{
            //var record = tagInfo.Records.First();
            //var content = record.Message ?? string.Empty;
            
            var nfcTagInfo = new NfcTagInfo
            {
                Id = Convert.ToHexString(tagInfo.Identifier ?? Array.Empty<byte>()),
                //Type = record.TypeFormat.ToString(),
                //Content = content,
                DetectedAt = DateTime.Now,
                TechnicalInfo = new Dictionary<string, object>
                {
                    //["RecordCount"] = tagInfo.Records.Count(),
                    ["IsEmpty"] = tagInfo.IsEmpty,
                    //["TypeFormat"] = record.TypeFormat.ToString(),
                    //["MimeType"] = record.MimeType ?? "Unknown"
                }
            };

            TagDetected?.Invoke(this, nfcTagInfo);
        //}
    }

    private void OnTagDiscovered(Plugin.NFC.ITagInfo tagInfo, bool format)
    {
        var nfcTagInfo = new NfcTagInfo
        {
            Id = Convert.ToHexString(tagInfo.Identifier ?? Array.Empty<byte>()),
            Type = "Discovered",
            Content = tagInfo.IsEmpty ? "Empty Tag" : $"Tag with {tagInfo.Records?.Count() ?? 0} records",
            DetectedAt = DateTime.Now,
            TechnicalInfo = new Dictionary<string, object>
            {
                ["IsEmpty"] = tagInfo.IsEmpty,
                ["RecordCount"] = tagInfo.Records?.Count() ?? 0,
                ["CanFormat"] = format
            }
        };

        TagDetected?.Invoke(this, nfcTagInfo);
    }

    private void OnNfcStatusChanged(bool isEnabled)
    {
        AvailabilityChanged?.Invoke(this, isEnabled);
    }
}