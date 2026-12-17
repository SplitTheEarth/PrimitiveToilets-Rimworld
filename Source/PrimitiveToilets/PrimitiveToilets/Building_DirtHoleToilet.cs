using System;
using DubsBadHygiene;
using Verse;

namespace PrimitiveToilets
{
    public class Building_DirtHoleToilet : Building_Latrine
    {
        public Building_DirtHoleToilet()
        {
            this.sewageLimit = 250f;
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            this.sewageLimit = 250f;
        }

        public override AcceptanceReport Working(float WaterUsed = 0.0f)
        {
            if (this.sewage >= this.sewageLimit)
                return "PrimitiveToilets_EmptyPitToilet".Translate();

            return true;
        }

        public override bool TryUseFlush()
        {
            if (this.sewage >= this.sewageLimit)
                return false;

            if (Settings.LiteMode)
                return true;

            TerrainDef terrainDef = this.Map.terrainGrid.UnderTerrainAt(this.Position);
            if (terrainDef != null && (terrainDef.IsWater || terrainDef.IsRiver))
                return true;

            this.floater = true;
            this.sewage = Math.Clamp(this.sewage + this.flushSize, 0.0f, this.sewageLimit);
            return true;
        }
    }
}