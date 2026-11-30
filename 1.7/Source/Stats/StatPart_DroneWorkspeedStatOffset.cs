
using RimWorld;
using Verse;
namespace VanillaQuestsExpandedDroneFactory
{
    public class StatPart_DroneWorkspeedStatOffset : StatPart
    {

        public override void TransformValue(StatRequest req, ref float val)
        {
            if (TryGetOffset(req, out float offset))
            {
                val += offset;
            }
        }

        public override string ExplanationPart(StatRequest req)
        {
            if (TryGetOffset(req, out float offset) && offset != 0f)
            {
                return "VQE_DroneWorkspeedStatOffset" + ": +" + offset.ToStringPercent();
            }
            return null;
        }

        private bool TryGetOffset(StatRequest req, out float offset)
        {
            if (req.HasThing && req.Thing is Pawn pawn && StaticCollections.pawnCapacityLabels.ContainsKey(pawn.def) && pawn.Faction == Faction.OfPlayerSilentFail && ModsConfig.BiotechActive && ModsConfig.IdeologyActive && HasMechanoidLaborPrecept())
            {
                offset = 0.2f;
                return true;
            }
            offset = 0f;
            return false;
        }

        private static bool hasMechanoidLaborPrecept;
        private static int lastPreceptCheckTick = -1;

        private bool HasMechanoidLaborPrecept()
        {
            if (Find.TickManager.TicksGame != lastPreceptCheckTick)
            {
                lastPreceptCheckTick = Find.TickManager.TicksGame;
                hasMechanoidLaborPrecept = Current.Game.World.factionManager.OfPlayer.ideos.GetPrecept(InternalDefOf.MechanoidLabor_Enhanced) is not null;
            }
            return hasMechanoidLaborPrecept;
        }
    }
}