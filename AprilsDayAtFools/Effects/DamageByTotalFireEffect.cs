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
                amount += slot.GetFieldAmount(StatusField_GameIDs.OnFire_ID.ToString(), true);
            foreach (CombatSlot slot in stats.combatSlots.EnemySlots)
                amount += slot.GetFieldAmount(StatusField_GameIDs.OnFire_ID.ToString(), true);

            return base.PerformEffect(stats, caster, targets, areTargetSlots, entryVariable * amount, out exitAmount);
        }
    }
}
