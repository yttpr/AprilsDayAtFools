using System;
using System.Collections.Generic;
using System.Text;

namespace AprilsDayAtFools
{
    public class TriggerEntropyEffect : EffectSO
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            foreach (TargetSlotInfo target in targets)
            {
                if (target.HasUnit)
                {
                    target.Unit.SimpleSetStoredValue(Entropy.Limit, target.Unit.SimpleGetStoredValue(Entropy.Limit) - entryVariable));
                    CombatManager.Instance.PostNotification(Entropy.TriggerCall, target.Unit, null);
                    exitAmount++;
                }
            }
            return exitAmount > 0;
        }
    }
}
