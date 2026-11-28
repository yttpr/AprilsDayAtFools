using System;
using System.Collections.Generic;
using System.Text;

namespace AprilsDayAtFools
{
    public class DamageAndEffectByExitEffect : DamageEffect
    {
        public EffectSO byExit;
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            base.PerformEffect(stats, caster, targets, areTargetSlots, entryVariable, out exitAmount);

            byExit.PerformEffect(stats, caster, targets, areTargetSlots, exitAmount, out int exi);
            
            exitAmount += exi;
            return exitAmount > 0;
        }
    }
}
