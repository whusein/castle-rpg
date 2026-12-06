using System;
using System.Collections.Generic;
using System.Linq;
using CastleRPG.Data;
using CastleRPG.Save;

namespace CastleRPG.Castle
{
    /// <summary>
    /// The castle's rules: recruits join, each opens a facility, and enough
    /// recruits raise the castle to its next preset stage. No scene code here,
    /// so it can be tested without Play mode.
    /// </summary>
    public sealed class CastleState
    {
        private readonly GameDatabase db;
        private readonly CastleSave save;
        private readonly List<CastleStageDef> stages;

        public event Action<RecruitDef> RecruitJoined;
        public event Action<FacilityDef> FacilityOpened;
        public event Action<CastleStageDef> StageReached;

        public CastleState(GameDatabase db, CastleSave save)
        {
            this.db = db;
            this.save = save;
            stages = db.AllOf<CastleStageDef>().OrderBy(s => s.order).ToList();
        }

        public IEnumerable<RecruitDef> Recruits =>
            save.recruitIds.Select(id => db.Get<RecruitDef>(id)).Where(r => r != null);

        public IEnumerable<FacilityDef> OpenFacilities =>
            Recruits.Where(r => r.facility != null).Select(r => r.facility);

        public CastleStageDef CurrentStage =>
            stages.LastOrDefault(s => s.order <= save.stageOrder) ?? stages.FirstOrDefault();

        public bool HasRecruit(RecruitDef recruit) => save.recruitIds.Contains(recruit.Id);

        /// <summary>Adds a recruit. Returns false if they already live in the castle.</summary>
        public bool AddRecruit(RecruitDef recruit)
        {
            if (recruit == null || HasRecruit(recruit)) return false;
            save.recruitIds.Add(recruit.Id);
            RecruitJoined?.Invoke(recruit);
            if (recruit.facility != null) FacilityOpened?.Invoke(recruit.facility);
            CheckStage();
            return true;
        }

        private void CheckStage()
        {
            foreach (var stage in stages)
            {
                if (stage.order <= save.stageOrder) continue;
                if (save.recruitIds.Count < stage.recruitsRequired) break;
                if (stage.requiredRecruits.Any(r => r != null && !HasRecruit(r))) break;
                save.stageOrder = stage.order;
                StageReached?.Invoke(stage);
            }
        }
    }
}
