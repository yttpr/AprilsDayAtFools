using BrutalAPI;
using BrutalAPI.Items;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AprilsDayAtFools
{
    public static class Catten
    {
        public static void Add()
        {
            ApplyEntropyEffect entropy = ScriptableObject.CreateInstance<ApplyEntropyEffect>();
            RemoveStatusEffectEffect rem_entropy = ScriptableObject.CreateInstance<RemoveStatusEffectEffect>();
            rem_entropy._status = Entropy.Object;
            TriggerEntropyEffect trigger = ScriptableObject.CreateInstance<TriggerEntropyEffect>();
            CasterStoredValueSetEffect set_liminal = ScriptableObject.CreateInstance<CasterStoredValueSetEffect>();
            set_liminal._valueName = IDs.Liminal;

            PerformDoubleEffectPassiveAbility liminal = ScriptableObject.CreateInstance<PerformDoubleEffectPassiveAbility>();
            liminal.name = "Liminal_PA";
            liminal._passiveName = "Liminal";
            liminal.m_PassiveID = "Liminal_PA";
            liminal.passiveIcon = ResourceLoader.LoadSprite("LiminalPassive.png");
            liminal._characterDescription = "Entropy applied onto enemies won't trigger until the end of the turn.\nTrigger Entropy on all enemies on turn end.";
            liminal._enemyDescription = "wont function properly";
            liminal._triggerOn = [TriggerCalls.OnTurnStart];
            liminal.conditions = [];
            liminal.doesPassiveTriggerInformationPanel = false;
            liminal.effects = [Effects.GenerateEffect(set_liminal, 1, Slots.Self)];
            liminal._secondTriggerOn = [TriggerCalls.OnTurnFinished];
            liminal._secondPerformConditions = [];
            liminal._secondDoesPerformPopUp = true;
            liminal._secondEffects = [
                Effects.GenerateEffect(set_liminal, 0, Slots.Self),
                Effects.GenerateEffect(trigger, 5, Targeting.Unit_AllOpponents)
                ];
            liminal.AddToPassiveDatabase();
            liminal.AddPassiveToGlossary("Liminal", "Entropy on enemies does not trigger during the Player's turn.\nTrigger Entropy on all enemies on turn end.");

            Character catten = new Character("Catten", "Catten_CH");
            catten.HealthColor = Pigments.Purple;
            catten.AddUnitType("FemaleID");
            catten.AddUnitType("Sandwich_Robot");
            catten.AddUnitType("FemaleLooking");
            catten.UsesBasicAbility = true;
            //slap
            catten.UsesAllAbilities = false;
            catten.MovesOnOverworld = true;
            catten.Animator = Joyce.Assets.LoadAsset<RuntimeAnimatorController>("Assets/CattenAnim/CattenAnimator.overrideController");
            catten.FrontSprite = ResourceLoader.LoadSprite("CattenFront.png");
            catten.BackSprite = ResourceLoader.LoadSprite("CattenBack.png");
            catten.OverworldSprite = ResourceLoader.LoadSprite("CattenSubWorld.png", new Vector2(0.5f, 0f));
            //extra sprites
            catten.DeathSound = "event:/Lunacy/SOUNDS3/BlackStarDie";
            catten.DamageSound = "event:/Lunacy/SOUNDS3/BlackStarHit";
            catten.DialogueSound = "event:/Lunacy/SOUNDS3/BlackStarDie";
            catten.AddFinalBossAchievementData("OsmanSinnoks", OsmanACH);
            catten.AddFinalBossAchievementData("Heaven", HeavenACH);
            catten.GenerateMenuCharacter(ResourceLoader.LoadSprite("CattenMenu.png"), ResourceLoader.LoadSprite("CattenLock.png"));
            catten.MenuCharacterIsSecret = true;
            catten.MenuCharacterIgnoreRandom = false;
            catten.SetMenuCharacterAsFullDPS();
            catten.AddPassive(liminal);

            DamageIncreasedByStatusEffect entropydamage = ScriptableObject.CreateInstance<DamageIncreasedByStatusEffect>();
            entropydamage._Status = Entropy.StatusID;
            DamageAndEffectByExitEffect damage_entropy = ScriptableObject.CreateInstance<DamageAndEffectByExitEffect>();
            damage_entropy.byExit = ScriptableObject.CreateInstance<ApplyEntropyEffect>();
            DoubleTargetting highlow = ScriptableObject.CreateInstance<DoubleTargetting>();
            highlow.firstTargetting = Targetting.HighestEnemy;
            highlow.secondTargetting = Targetting.LowestEnemy;

            Ability interest1 = new Ability("Unit Interest", "Cat_Interest_1_A");
            interest1.Description = "Trigger and hasten Entropy on all enemies.\nDistribute 8 Entropy between the Left, Right, and Opposing enemies.";
            interest1.AbilitySprite = ResourceLoader.LoadSprite("ability_interest.png");
            interest1.Cost = [Pigments.Blue, Pigments.Red];
            interest1.Effects = new EffectInfo[3];
            interest1.Effects[0] = Effects.GenerateEffect(trigger, 15, Targeting.Unit_AllOpponents);
            interest1.Effects[1] = Effects.GenerateEffect(BasicEffects.GetVisuals("Salt/Cube", false, Slots.FrontLeftRight));
            interest1.Effects[2] = Effects.GenerateEffect(ScriptableObject.CreateInstance<DistributeEntropyEffect>(), 8, Slots.FrontLeftRight);
            interest1.AddIntentsToTarget(Targeting.Unit_AllOpponents, [IntentType_GameIDs.Misc_State_Sit.ToString()]);
            interest1.AddIntentsToTarget(Slots.FrontLeftRight, [Entropy.Intent_7_9]);
            interest1.AnimationTarget = Slots.Front;
            interest1.Visuals = null;

            Ability interest2 = new Ability(interest1.ability, "Cat_Interest_2_A", interest1.Cost);
            interest2.Name = "Dozen Interest";
            interest2.Description = "Trigger and hasten Entropy on all enemies.\nDistribute 11 Entropy between the Left, Right, and Opposing enemies.";
            interest2.Effects[2].entryVariable = 11;
            interest2.EffectIntents[1].intents[0] = Entropy.Intent_10_12;

            Ability interest3 = new Ability(interest2.ability, "Cat_Interest_3_A", interest1.Cost);
            interest3.Name = "Score Interest";
            interest3.Description = "Trigger and hasten Entropy on all enemies.\nDistribute 14 Entropy between the Left, Right, and Opposing enemies.";
            interest3.Effects[2].entryVariable = 14;
            interest3.EffectIntents[1].intents[0] = Entropy.Intent_1_3;

            Ability interest4 = new Ability(interest3.ability, "Cat_Interest_4_A", interest1.Cost);
            interest4.Name = "Gross Interest";
            interest4.Description = "Trigger and hasten Entropy on all enemies.\nDistribute 16 Entropy between the Left, Right, and Opposing enemies.";
            interest4.Effects[2].entryVariable = 16;
            interest4.EffectIntents[1].intents[0] = Entropy.Intent_4_6;


            Ability graph1 = new Ability("Linear Graph", "Cat_Graph_1_A");
            graph1.Description = "Deal 4 damage to the Opposing enemy increased by their total Entropy.\nTrigger and hasten Entropy on the Opposing enemy.";
            graph1.AbilitySprite = ResourceLoader.LoadSprite("ability_graph.png");
            graph1.Cost = [Pigments.Blue, Pigments.Yellow, Pigments.Red];
            graph1.Effects = new EffectInfo[2];
            graph1.Effects[0] = Effects.GenerateEffect(entropydamage, 4, Slots.Front);
            graph1.Effects[1] = Effects.GenerateEffect(trigger, 15, Slots.Front);
            graph1.AddIntentsToTarget(Slots.Front, ["Misc_Hidden", "Damage_3_6", "Misc_State_Sit"]);
            graph1.AnimationTarget = Slots.Front;
            graph1.Visuals = CustomVisuals.GetVisuals("Salt/Drill");

            Ability graph2 = new Ability(graph1.ability, "Cat_Graph_2_A", graph1.Cost);
            graph2.Name = "Polynomial Graph";
            graph2.Description = "Deal 6 damage to the Opposing enemy increased by their total Entropy.\nTrigger and hasten Entropy on the Opposing enemy.";
            graph2.Effects[0].entryVariable = 6;

            Ability graph3 = new Ability(graph2.ability, "Cat_Graph_3_A", graph1.Cost);
            graph3.Name = "Exponential Graph";
            graph3.Description = "Deal 8 damage to the Opposing enemy increased by their total Entropy.\nTrigger and hasten Entropy on the Opposing enemy.";
            graph3.Effects[0].entryVariable = 8;
            graph3.EffectIntents[0].intents[1] = "Damage_7_10";

            Ability graph4 = new Ability(graph3.ability, "Cat_Graph_4_A", graph1.Cost);
            graph4.Name = "Factorial Graph";
            graph4.Description = "Deal 10 damage to the Opposing enemy increased by their total Entropy.\nTrigger and hasten Entropy on the Opposing enemy.";
            graph4.Effects[0].entryVariable = 10;

            Ability line1 = new Ability("Line Shape", "Cat_Line_1_A");
            line1.Description = "Deal 3 damage to the Highest and Lowest health enemies.\nInflict Entropy on both equal to the total damage dealt.";
            line1.AbilitySprite = ResourceLoader.LoadSprite("ability_line.png");
            line1.Cost = [Pigments.Blue, Pigments.Purple, Pigments.Red];
            line1.Effects = new EffectInfo[1];
            line1.Effects[0] = Effects.GenerateEffect(damage_entropy, 3, highlow);
            line1.AddIntentsToTarget(Targeting.Unit_AllOpponents, ["Misc_Hidden"]);
            line1.AddIntentsToTarget(highlow, ["Damage_3_6", Entropy.Intent_4_6]);
            line1.AnimationTarget = highlow;
            line1.Visuals = Visuals.Strum;

            Ability line2 = new Ability(line1.ability, "Cat_Line_2_A", line1.Cost);
            line2.Name = "Line Weight";
            line2.Description = "Deal 4 damage to the Highest and Lowest health enemies.\nInflict Entropy on both equal to the total damage dealt.";
            line2.Effects[0].entryVariable = 4;
            line2.EffectIntents[1].intents[1] = Entropy.Intent_7_9;

            Ability line3 = new Ability(line2.ability, "Cat_Line_3_A", line1.Cost);
            line3.Name = "Line Gesture";
            line3.Description = "Deal 5 damage to the Highest and Lowest health enemies.\nInflict Entropy on both equal to the total damage dealt.";
            line3.Effects[0].entryVariable = 5;
            line3.EffectIntents[1].intents[1] = Entropy.Intent_10_12;

            Ability line4 = new Ability(line3.ability, "Cat_Line_4_A", line1.Cost);
            line4.Name = "Line Contour";
            line4.Description = "Deal 6 damage to the Highest and Lowest health enemies.\nInflict Entropy on both equal to the total damage dealt.";
            line4.Effects[0].entryVariable = 6;

            catten.AddLevelData(20, [interest1, line1, graph1]);
            catten.AddLevelData(22, [interest2, line2, graph2]);
            catten.AddLevelData(24, [interest3, line3, graph3]);
            catten.AddLevelData(25, [interest4, line4, graph4]);
            catten.AddCharacter(Class1.UnlockedByDefault);
        }

        public static void Items()
        {
            PerformEffect_Item hazard = new PerformEffect_Item("Aprils_SafetyHazard_SW", []);
            hazard.Name = "Safety Hazard";
            hazard.Flavour = "\"Something might happen...\"";
            hazard.Description = "Deal 25% more damage to targets in Slip.";
            hazard.Icon = ResourceLoader.LoadSprite("item_safetyhazard.png");
            hazard.EquippedModifiers = [];
            hazard.TriggerOn = TriggerCalls.OnWillApplyDamage;
            hazard.DoesPopUpInfo = false;
            hazard.Conditions = [ScriptableObject.CreateInstance<SafetyHazardCondition>()];
            hazard.DoesActionOnTriggerAttached = false;
            hazard.ConsumeOnTrigger = TriggerCalls.Count;
            hazard.ConsumeOnUse = false;
            hazard.ConsumeConditions = [];
            hazard.ShopPrice = 1;
            hazard.IsShopItem = true;
            hazard.StartsLocked = true;
            hazard.OnUnlockUsesTHE = true;
            hazard.UsesSpecialUnlockText = false;
            hazard.SpecialUnlockID = UILocID.None;
            hazard.item._ItemTypeIDs = [];
            hazard.item.AddItem("locked_safetyhazard.png", HeavenACH);

            PerformEffect_Item molar = new PerformEffect_Item("Aprils_Molars_TW", []);
            molar.Name = "Molars";
            molar.Flavour = "\"Cheek Teeth\"";
            molar.Description = "Double Status Effects on damaged targets.";
            molar.Icon = ResourceLoader.LoadSprite("item_molars.png");
            molar.EquippedModifiers = [];
            molar.TriggerOn = AdvancedDamageTrigger.Dealt;
            molar.DoesPopUpInfo = false;
            molar.Conditions = [ScriptableObject.CreateInstance<MolarsCondition>()];
            molar.DoesActionOnTriggerAttached = false;
            molar.ConsumeOnTrigger = TriggerCalls.Count;
            molar.ConsumeOnUse = false;
            molar.ConsumeConditions = [];
            molar.ShopPrice = 4;
            molar.IsShopItem = false;
            molar.StartsLocked = true;
            molar.OnUnlockUsesTHE = true;
            molar.UsesSpecialUnlockText = false;
            molar.SpecialUnlockID = UILocID.None;
            molar.item._ItemTypeIDs = [];
            molar.item.AddItem("locked_molars.png", OsmanACH);
        }
        public static void Unlocks()
        {
            Unlocking.GenerateAchievements("Catten", "Safety Hazard", "Molars", HeavenACH, OsmanACH);
            Unlocking.SetUpUnlocks("Catten_CH", "Aprils_SafetyHazard_SW", "Aprils_Molars_TW", HeavenACH, OsmanACH, HeavenUnlock, OsmanUnlock);
        }


        public static string HeavenACH => "Aprils_Catten_Heaven_ACH";
        public static string OsmanACH => "Aprils_Catten_Osman_ACH";

        public static string HeavenUnlock => "Aprils_Catten_Heaven_Unlock";
        public static string OsmanUnlock => "Aprils_Catten_Osman_Unlock";
    }
}
