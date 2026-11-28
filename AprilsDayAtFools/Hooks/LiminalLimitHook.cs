using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AprilsDayAtFools
{
    public static class LiminalLimitHook
    {
        public static void Setup()
        {
            IDetour hook = new Hook(typeof(CharacterCombat).GetMethod(nameof(CharacterCombat.SimpleSetStoredValue), ~BindingFlags.Default), typeof(LiminalLimitHook).GetMethod(nameof(CharacterCombat_SimpleSetStoredValue), ~BindingFlags.Default));
        }
        public static void CharacterCombat_SimpleSetStoredValue(Action<CharacterCombat, string, int> orig, CharacterCombat self, string unitStoreDataID, int amount)
        {
            if (unitStoreDataID == Entropy.Limit && self.ContainsPassiveAbility(IDs.Liminal) && !CombatManager.Instance._stats.IsPassiveLocked(IDs.Liminal))
            {
                amount = Math.Max(amount, 3);
            }
            orig(self, unitStoreDataID, amount);
        }

    }
}
