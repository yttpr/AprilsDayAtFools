using BrutalAPI;
using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace AprilsDayAtFools
{

    public static class SaeaHandler
    {
        public static Sprite[] Sprites;
        public static Sprite[] _backs;
        public static void TryUpdateLookAnimation(Action<CharacterInFieldLayout> orig, CharacterInFieldLayout self)
        {
            foreach (CharacterCombat characterCombat in CombatManager.Instance._stats.CharactersOnField.Values)
            {
                if (characterCombat.Character.name == "Saea_CH" && characterCombat.ID == self.CharacterID)
                {
                    self.CharacterSprite = Sprites[0];
                }
            }
            orig(self);
        }
        public static void Setup()
        {
            IDetour hook = new Hook(typeof(CharacterInFieldLayout).GetMethod(nameof(CharacterInFieldLayout.TryUpdateLookAnimation), ~BindingFlags.Default), typeof(SaeaHandler).GetMethod(nameof(TryUpdateLookAnimation), ~BindingFlags.Default));
            Sprites = [
                ResourceLoader.LoadSprite("SaeaFront.png"),
                ];
        }
    }
}
