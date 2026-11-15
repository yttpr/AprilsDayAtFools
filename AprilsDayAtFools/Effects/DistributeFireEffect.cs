using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AprilsDayAtFools
{
    public class DistributeFireEffect : ApplyFireSlotEffect
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            List<TargetSlotInfo> list = [.. targets];

            if (list.Count > 0)
            {
                float num = entryVariable;
                while (list.Count > 0 && num > 0f)
                {
                    int num2 = Mathf.CeilToInt(num / (float)list.Count);
                    int index = Random.Range(0, list.Count);
                    TargetSlotInfo target = list[index];
                    list.RemoveAt(index);
                    base.PerformEffect(stats, caster, [target], areTargetSlots, num2, out int exi);
                    exitAmount += exi;
                    //unit.Damage(num2, null, DeathType_GameIDs.DivineProtection.ToString(), -1, addHealthMana: false, directDamage: false, ignoresShield: true, _soundTypeID);
                    num -= (float)num2;
                }
            }

            return exitAmount > 0;
        }
    }
}
