using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AprilsDayAtFools
{
    public class UsedColorCondition : EffectConditionSO
    {
        public ManaColorSO mana;
        public bool Should;
        public override bool MeetCondition(IUnit caster, EffectInfo[] effects, int currentIndex)
        {
            if (mana == null) return false;
            bool contains = false;
            foreach (ManaColorSO pigment in PigmentUsedCollector.lastUsed)
            {
                if (pigment.SharesPigmentColor(mana)) contains = true;
            }
            return Should == contains;
        }
        public static UsedColorCondition Create(ManaColorSO Mana, bool ShouldHave)
        {
            UsedColorCondition ret = ScriptableObject.CreateInstance<UsedColorCondition>();
            ret.mana = Mana;
            ret.Should = ShouldHave;
            return ret;
        }
    }
}
