using System.Collections.Generic;
using DubsBadHygiene;
using RimWorld;
using Verse;
using Verse.AI;

namespace PrimitiveToilets
{
    public class WorkGiver_EmptyPitToilet : WorkGiver_Scanner
    {
        public override ThingRequest PotentialWorkThingRequest =>
            ThingRequest.ForDef(ThingDef.Named("PrimitiveToilets_DirtHoleToilet"));

        public override PathEndMode PathEndMode => PathEndMode.Touch;

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (t is not Building_DirtHoleToilet pit)
                return false;

            if (pit.sewage < pit.sewageLimit && !forced)
                return false;

            if (pit.sewage <= 0f)
                return false;

            return pawn.CanReserve(t, 1, -1, null, forced);
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return JobMaker.MakeJob(DubDef.emptyLatrine, t);
        }
    }
}