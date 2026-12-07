using System;
using System.Reflection;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace CoastalEmbark.Patches;

internal static class NavalPartyNavigationModelPatch
{
    private const string ModelTypeName = "NavalDLC.GameComponents.NavalPartyNavigationModel";

    public static void Apply(Harmony harmony)
    {
        Type modelType = AccessTools.TypeByName(ModelTypeName);
        if (modelType == null)
        {
            Debug.Print("[CoastalEmbark] " + ModelTypeName + " not found (War Sails missing or disabled). Water clicks keep vanilla behavior.");
            return;
        }
        MethodInfo target = AccessTools.Method(modelType, "CanPlayerNavigateToPosition");
        MethodInfo prefix = AccessTools.Method(typeof(NavalPartyNavigationModelPatch), nameof(CanPlayerNavigateToPositionPrefix));
        harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        Debug.Print("[CoastalEmbark] Patched " + ModelTypeName + ".CanPlayerNavigateToPosition");
    }

    private static bool Prefix(CampaignVec2 vec2, out MobileParty.NavigationType navigationType, ref bool __result)
    {
        navigationType = MobileParty.NavigationType.None;
        MobileParty mainParty = MobileParty.MainParty;
        if (mainParty == null || mainParty.IsCurrentlyAtSea || !mainParty.HasNavalNavigationCapability || !vec2.Face.IsValid())
        {
            return true;
        }
        if (!NavigationHelper.IsPositionValidForNavigationType(vec2, MobileParty.NavigationType.Naval))
        {
            return true;
        }
        int[] invalidTerrainTypes = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType.All);
        __result = Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(
            mainParty.CurrentNavigationFace,
            vec2.Face,
            mainParty.Position.ToVec2(),
            vec2.ToVec2(),
            0.3f,
            Campaign.PathFindingMaxCostLimit,
            out _,
            invalidTerrainTypes,
            mainParty.GetRegionSwitchCostFromLandToSea(),
            mainParty.GetRegionSwitchCostFromSeaToLand());
        navigationType = MobileParty.NavigationType.Naval;
        return false;
    }
}
