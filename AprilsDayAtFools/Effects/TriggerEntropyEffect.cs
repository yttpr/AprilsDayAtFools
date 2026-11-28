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
                    target.Unit.SimpleSetStoredValue(Entropy.Limit, Math.Max(target.Unit.SimpleGetStoredValue(Entropy.Limit) - entryVariable, 1));
                    CombatManager.Instance.PostNotification(Entropy.TriggerCall, target.Unit, true);
                    exitAmount++;
                }
            }
            return exitAmount > 0;
        }
    }
}
