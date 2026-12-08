using System;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace CoastalEmbark;

public class SubModule : MBSubModuleBase
{
    public const string HarmonyId = "com.coastalembark.playerfleet";

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        try
        {
            Harmony harmony = new Harmony(HarmonyId);
            Patches.NavalPartyNavigationModelPatch.Apply(harmony);
            Patches.CheckTransitionParallelPatch.Apply(harmony);
            Patches.PerkHelperPatch.Apply(harmony);
        }
        catch (Exception e)
        {
            Debug.Print("[CoastalEmbark] Failed to apply patches: " + e);
        }
    }
}
