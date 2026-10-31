using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Linq;
using UnityEngine;

namespace AprilsDayAtFools
{
    public static class MenuBlocker
    {
        public static string[] BlockList => ["RabidDog_CH", "AnatomyModel_CH", "NN_CH"];
        public static Dictionary<string, string> UnlockList = new Dictionary<string, string>()
        {
            {"Telomere_CH", "Aprils_PlasticLabKit_SW"},
            {"Infanticide_CH", "Aprils_CoatHanger_SW"},
            {"Lyren_CH", "Aprils_SoundOfTheSea_SW"},
            {"Fribble_CH", "Salt_Fribble_SW"},
        };
        public static void Setup()
        {
            IDetour haschara = new Hook(typeof(SelectableCharacterData).GetProperty(nameof(SelectableCharacterData.HasCharacter), ~BindingFlags.Default).GetGetMethod(), typeof(MenuBlocker).GetMethod(nameof(Get_HasCharacter), ~BindingFlags.Default));
            IDetour issecret = new Hook(typeof(SelectableCharacterData).GetProperty(nameof(SelectableCharacterData.IsSecret), ~BindingFlags.Default).GetGetMethod(), typeof(MenuBlocker).GetMethod(nameof(Get_IsSecret), ~BindingFlags.Default));
        }

        public static bool Get_HasCharacter(Func<SelectableCharacterData, bool> orig, SelectableCharacterData self)
        {
            try
            {
                if (BlockList.Contains(self.CharacterName)) return false;
                if (UnlockList.Keys.Contains(self.CharacterName))
                {
                    return LoadedDBsHandler.InfoHolder.Game.IsItemUnlocked(UnlockList[self.CharacterName]);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
            return orig(self);
        }
        public static bool Get_IsSecret(Func<SelectableCharacterData, bool> orig, SelectableCharacterData self)
        {
            try
            {
                if (BlockList.Contains(self.CharacterName)) return true;
                if (UnlockList.Keys.Contains(self.CharacterName)) return true;
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
            return orig(self);
        }
    }
}
