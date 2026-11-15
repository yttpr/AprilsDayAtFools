using System;
using System.Collections.Generic;
using System.Text;

namespace AprilsDayAtFools
{
    public class DamageByTotalFireEffect : DamageEffect
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            int amount = 0;
            foreach (CombatSlot slot in stats.combatSlots.CharacterSlots)
                if (slot.ContainsFieldEffect(StatusField_GameIDs.OnFire_ID.ToString())) amount++;
            foreach (CombatSlot slot in stats.combatSlots.EnemySlots)
                if (slot.ContainsFieldEffect(StatusField_GameIDs.OnFire_ID.ToString())) amount++;

            return base.PerformEffect(stats, caster, targets, areTargetSlots, entryVariable * amount, out exitAmount);
        }
    }
}
