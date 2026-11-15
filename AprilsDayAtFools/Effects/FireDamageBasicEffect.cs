using System;
using System.Collections.Generic;
using System.Text;

namespace AprilsDayAtFools
{
    public class FireDamageBasicEffect : DamageEffect
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            if (_usePreviousExitValue)
            {
                entryVariable *= base.PreviousExitValue;
            }

            exitAmount = 0;
            bool flag = false;
            foreach (TargetSlotInfo targetSlotInfo in targets)
            {
                if (targetSlotInfo.HasUnit)
                {
                    int targetSlotOffset = (areTargetSlots ? (targetSlotInfo.SlotID - targetSlotInfo.Unit.SlotID) : (-1));
                    int amount = entryVariable;

                    if (targetSlotInfo.Unit.ContainsStatusEffect(StatusField_GameIDs.OilSlicked_ID.ToString()))
                    {
                        targetSlotInfo.Unit.TryRemoveStatusEffect(StatusField_GameIDs.OilSlicked_ID.ToString());
                        amount *= 3;
                    }

                    DamageInfo damageInfo;
                    if (_indirect)
                    {
                        damageInfo = targetSlotInfo.Unit.Damage(amount, null, "Fire", targetSlotOffset, addHealthMana: false, directDamage: false, ignoresShield: true, "Dmg_Fire");
                    }
                    else
                    {
                        amount = caster.WillApplyDamage(amount, targetSlotInfo.Unit);
                        damageInfo = targetSlotInfo.Unit.Damage(amount, caster, "Fire", targetSlotOffset, addHealthMana: true, directDamage: true, _ignoreShield, "Dmg_Fire");
                    }

                    flag |= damageInfo.beenKilled;
                    exitAmount += damageInfo.damageAmount;
                }
            }

            if (!_indirect && exitAmount > 0)
            {
                caster.DidApplyDamage(exitAmount);
            }

            if (!_returnKillAsSuccess)
            {
                return exitAmount > 0;
            }

            return flag;
        }
    }
}
