using System;

namespace CoastalEmbark.Settings;

internal static class McmBridge
{
    public static bool TryGetPerksWorkAtSea()
    {
        try
        {
            return McmSettingReader.PerksWorkAtSea;
        }
        catch (Exception)
        {
            return false;
        }
    }
}

internal static class McmSettingReader
{
    public static bool PerksWorkAtSea => CoastalEmbarkMcmSettings.Instance?.PerksWorkAtSea ?? false;
}
