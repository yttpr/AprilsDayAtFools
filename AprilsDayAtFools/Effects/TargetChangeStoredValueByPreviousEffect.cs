using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AprilsDayAtFools
{
    public class TargetChangeStoredValueByPreviousEffect : EffectSO
    {
        public bool _increase = true;

        public int _minimumValue;

        public bool _exitValueIsChange;

        [UnitStoreValueNamesIDsEnumRef]
        public string m_unitStoredDataID = "";

        public bool _usePreviousExitValue;

        public bool _randomBetweenPrevious;

        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            if (_usePreviousExitValue)
            {
                entryVariable *= base.PreviousExitValue;
            }
            else if (_randomBetweenPrevious)
            {
                entryVariable = Random.Range(base.PreviousExitValue, entryVariable + 1);
            }

            foreach (TargetSlotInfo target in targets)
            {
                if (!target.HasUnit) continue;

                target.Unit.TryGetStoredData(m_unitStoredDataID, out var holder);
                int mainData = holder.m_MainData;

                mainData += (_increase ? entryVariable : (-entryVariable));
                mainData = Mathf.Max(_minimumValue, mainData);
                if (_exitValueIsChange)
                {
                    exitAmount += Mathf.Abs(holder.m_MainData - mainData);
                }
                else
                {
                    exitAmount += mainData;
                }

                holder.m_MainData = mainData;
            }

            return exitAmount > 0;
        }
        public static TargetChangeStoredValueByPreviousEffect Create(string value, bool increase, int min = 0)
        {
            TargetChangeStoredValueByPreviousEffect ret = ScriptableObject.CreateInstance<TargetChangeStoredValueByPreviousEffect>();
            ret._usePreviousExitValue = true;
            ret.m_unitStoredDataID = value;
            ret._increase = increase;
            ret._minimumValue = min;
            return ret;
        }
    }
}
}
