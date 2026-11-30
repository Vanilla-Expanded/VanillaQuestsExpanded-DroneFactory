using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace VanillaQuestsExpandedDroneFactory
{
    [HarmonyPatch(typeof(RitualBehaviorWorker_GravshipLaunch), nameof(RitualBehaviorWorker_GravshipLaunch.TryExecuteOn))]
    public static class RitualBehaviorWorker_GravshipLaunch_TryExecuteOn_Patch
    {
        public static void Postfix(TargetInfo target)
        {
            var building_GravEngine = target.Thing.TryGetComp<CompPilotConsole>()?.engine;
            if (building_GravEngine is null)
            {
                return;
            }
            List<Pawn> tmpPawns = [];
            tmpPawns.AddRange(target.Map.mapPawns.AllPawnsSpawned);
            foreach (var tmpPawn in tmpPawns)
            {
                if (tmpPawn.Downed)
                {
                    continue;
                }
                if (tmpPawn.Faction == Faction.OfPlayer && tmpPawn.IsDrone())
                {
                    building_GravEngine.pawnsToBoard.Add(tmpPawn);
                    tmpPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
                }
            }
        }
    }
}