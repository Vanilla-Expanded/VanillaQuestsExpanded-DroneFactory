using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace VanillaQuestsExpandedDroneFactory
{
    [HarmonyPatch]
    public static class JobGiver_DroneCombat_TryGiveJob_Patch
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.DeclaredMethod(typeof(JobGiver_AIFightEnemy), "TryGiveJob");
            yield return AccessTools.DeclaredMethod(typeof(JobGiver_AIGotoNearestHostile), "TryGiveJob");
            yield return AccessTools.DeclaredMethod(typeof(JobGiver_ReactToCloseMeleeThreat), "TryGiveJob");
        }

        public static void Postfix(Pawn pawn, ref Job __result)
        {
            if (__result is null || __result.targetA.IsValid is false)
            {
                return;
            }
            var forbidden = false;
            Utils.ApplyDroneNetworkRestriction(ref forbidden, pawn, __result.targetA.Cell, forbidMode: true);
            if (forbidden)
            {
                __result = null;
            }
        }
    }
}
