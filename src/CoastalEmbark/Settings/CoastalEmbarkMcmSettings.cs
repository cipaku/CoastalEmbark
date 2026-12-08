using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace CoastalEmbark.Settings;

public sealed class CoastalEmbarkMcmSettings : AttributeGlobalSettings<CoastalEmbarkMcmSettings>
{
    public override string Id => "CoastalEmbark_v1";
    public override string DisplayName => "Coastal Embark";
    public override string FolderName => "CoastalEmbark";
    public override string FormatType => "json";

    private bool _perksWorkAtSea;

    [SettingPropertyBool("Perks affect prisoner escapes at sea",
        Order = 0,
        RequireRestart = false,
        HintText = "When enabled, Mounted Patrols, Keen Sight and Ransom Broker reduce prisoner escape chance at full strength while the party is at sea, instead of being disabled or halved. When disabled (default), vanilla behavior is kept.")]
    [SettingPropertyGroup("General")]
    public bool PerksWorkAtSea
    {
        get => _perksWorkAtSea;
        set
        {
            if (_perksWorkAtSea != value)
            {
                _perksWorkAtSea = value;
                OnPropertyChanged();
            }
        }
    }
}
