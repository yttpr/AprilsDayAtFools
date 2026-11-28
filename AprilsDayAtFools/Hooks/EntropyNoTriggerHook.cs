using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AprilsDayAtFools
{
    public static class EntropyNoTriggerHook
    {
        public static void PostNotification(Action<CombatManager, string, object, object> orig, CombatManager self, string notificationName, object sender, object args)
        {
            if (notificationName == Entropy.TriggerCall && sender is IUnit unit && !unit.IsUnitCharacter && !(args is bool val && val))
            {
                foreach (CharacterCombat chara in CombatManager.Instance._stats.CharactersOnField.Values)
                {
                    if (chara.SimpleGetStoredValue(IDs.Liminal) > 0) return;
                }
            }
            orig(self, notificationName, sender, args);
        }
        public static void Setup()
        {
            IDetour hook = new Hook(typeof(CombatManager).GetMethod(nameof(CombatManager.PostNotification), ~BindingFlags.Default), typeof(EntropyNoTriggerHook).GetMethod(nameof(PostNotification), ~BindingFlags.Default));
        }
    }
}
