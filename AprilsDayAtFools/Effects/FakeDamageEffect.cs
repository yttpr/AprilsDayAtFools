using MonoMod.RuntimeDetour;
using System;
using UnityEngine;
using System.Reflection;

namespace AprilsDayAtFools
{
    public class FakeDamageEffect : DamageEffect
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
                    targetSlotInfo.Unit.SimpleSetStoredValue(FakeDamageHandler.DoFake, 1);
                    targetSlotInfo.Unit.SimpleSetStoredValue(FakeDamageHandler.StoreHealth, targetSlotInfo.Unit.CurrentHealth);
                    int targetSlotOffset = (areTargetSlots ? (targetSlotInfo.SlotID - targetSlotInfo.Unit.SlotID) : (-1));
                    int amount = entryVariable;
                    DamageInfo damageInfo;
                    if (_indirect)
                    {
                        damageInfo = targetSlotInfo.Unit.Damage(amount, null, _DeathTypeID, targetSlotOffset, addHealthMana: false, directDamage: false, ignoresShield: true);
                    }
                    else
                    {
                        amount = caster.WillApplyDamage(amount, targetSlotInfo.Unit);
                        damageInfo = targetSlotInfo.Unit.Damage(amount, caster, _DeathTypeID, targetSlotOffset, addHealthMana: true, directDamage: true, _ignoreShield);
                    }

                    flag |= damageInfo.beenKilled;
                    exitAmount += damageInfo.damageAmount;
                    targetSlotInfo.Unit.SimpleSetStoredValue(FakeDamageHandler.DoFake, 0);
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

    public static class FakeDamageHandler
    {
        public static string StoreHealth => "FakeDamage_OriginalHealth";
        public static string DoFake => "FakeDamage_Active";

        public static void Setup()
        {
            ConstructorInfo chara_con = null;
            foreach (ConstructorInfo info in typeof(CharacterDamagedUIAction).GetConstructors()) if (info.GetParameters().Length == 6) chara_con = info;
            ConstructorInfo enemy_con = null;
            foreach (ConstructorInfo info in typeof(EnemyDamagedUIAction).GetConstructors()) if (info.GetParameters().Length == 7) enemy_con = info;
            IDetour chara = new Hook(chara_con, typeof(FakeDamageHandler).GetMethod(nameof(CharacterDamagedUIAction_Constructor)));
            IDetour enemy = new Hook(enemy_con, typeof(FakeDamageHandler).GetMethod(nameof(EnemyDamagedUIAction_Constructor)));
        }

        public static void CharacterDamagedUIAction_Constructor(Action<CharacterDamagedUIAction, int, int, int, int, string, bool> orig, CharacterDamagedUIAction self, int id, int currentHealth, int maxHealth, int totalAmount, string dmgTypeID, bool triggerAnimations)
        {
            orig(self, id, currentHealth, maxHealth, totalAmount, dmgTypeID, triggerAnimations);
            try
            {
                CharacterCombat chara = CombatManager.Instance._stats.TryGetCharacter(id);
                if (chara != null && chara.SimpleGetStoredValue(DoFake) > 0)
                {
                    chara._currentHealth = chara.SimpleGetStoredValue(StoreHealth);
                    self._currentHealth = chara.SimpleGetStoredValue(StoreHealth);
                }
            }
            catch
            {
                Debug.LogWarning("probably chara null. ADAF hook");
            }
        }
        public static void EnemyDamagedUIAction_Constructor(Action<EnemyDamagedUIAction, int, int, int, int, string, bool, bool> orig, EnemyDamagedUIAction self, int id, int currentHealth, int maxHealth, int totalAmount, string dmgTypeID, bool triggerPopUp, bool triggerAnimations)
        {
            orig(self, id, currentHealth, maxHealth, totalAmount, dmgTypeID, triggerPopUp, triggerAnimations);
            try
            {
                EnemyCombat enemy = CombatManager.Instance._stats.TryGetEnemyOnField(id);
                if (enemy != null && enemy.SimpleGetStoredValue(DoFake) > 0)
                {
                    enemy._currentHealth = enemy.SimpleGetStoredValue(StoreHealth);
                    self._currentHealth = enemy.SimpleGetStoredValue(StoreHealth);
                }
            }
            catch
            {
                Debug.LogError("probably enemy null. ADAF hook");
            }
        }
    }
}
