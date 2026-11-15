using System;
using System.Collections.Generic;
using System.Text;

namespace AprilsDayAtFools
{
    public class DistributeFireStoredValueEffect : DistributeFireEffect
    {
        public string _storedValue;
        public bool _increase;

        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            int mod = caster.SimpleGetStoredValue(_storedValue);
            if (_increase) entryVariable += mod;
            else entryVariable = Math.Max(0, entryVariable - mod);

            return base.PerformEffect(stats, caster, targets, areTargetSlots, entryVariable, out exitAmount);
        }
    }
}
