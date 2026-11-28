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
            CasterStoredValueSetEffect reset_entropy = ScriptableObject.CreateInstance<CasterStoredValueSetEffect>();
            reset_entropy._valueName = Entropy.Limit;
            CasterStoredValueSetEffect liminal_effect = ScriptableObject.CreateInstance<CasterStoredValueSetEffect>();
            liminal_effect._valueName = IDs.Liminal;

            AttackAnimationOnCondition anims_on = ScriptableObject.CreateInstance<AttackAnimationOnCondition>();
            anims_on.Should = true;
            AttackAnimationOnCondition anims_off = ScriptableObject.CreateInstance<AttackAnimationOnCondition>();
            anims_off.Should = false;

            PerformEffectPassiveAbility liminal = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            liminal.name = "Liminal_3_PA";
            liminal._passiveName = "Liminal (3)";
            liminal.m_PassiveID = IDs.Liminal;
            liminal.passiveIcon = ResourceLoader.LoadSprite("LiminalPassive.png");
            liminal._characterDescription = "Entropy's interval on this party member will not reduce below 3 seconds.\nOn turn end, reset Entropy's timer on this party member.";
            liminal._enemyDescription = "Reset Entropy's timer on this enemy on turn end.";
            liminal._triggerOn = [TriggerCalls.OnTurnFinished, TriggerCalls.OnPlayerTurnEnd_ForEnemy];
            liminal.conditions = [];
            liminal.doesPassiveTriggerInformationPanel = false;
            liminal.effects = [Effects.GenerateEffect(reset_entropy, 30, Slots.Self),
            Effects.GenerateEffect(liminal_effect, 1, Slots.Self)];
            liminal.AddToPassiveDatabase();
            liminal.AddPassiveToGlossary("Liminal", "Entropy's interval on this party member will not reduce below 3 seconds.\nOn turn end, reset Entropy's timer on this party member.");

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

            StatusEffectCheckerEffect hasEntropy = ScriptableObject.CreateInstance<StatusEffectCheckerEffect>();
            hasEntropy._allTargetsHaveStatusEffect = true;
            hasEntropy._status = Entropy.Object;

            Ability interest1 = new Ability("Unit Interest", "Cat_Interest_1_A");
            interest1.Description = "Distribute 8 Entropy between the Left, Right, and Opposing enemies. Gain 3 Entropy if any of them didn't already have Entropy.\nTrigger and hasten Entropy on all enemies if Attack Animations are on.";
            interest1.AbilitySprite = ResourceLoader.LoadSprite("ability_interest.png");
            interest1.Cost = [Pigments.Blue, Pigments.Red];
            interest1.Effects = new EffectInfo[5];
            interest1.Effects[0] = Effects.GenerateEffect(hasEntropy, 1, Slots.FrontLeftRight);
            interest1.Effects[1] = Effects.GenerateEffect(ScriptableObject.CreateInstance<DistributeEntropyEffect>(), 8, Slots.FrontLeftRight);
            interest1.Effects[2] = Effects.GenerateEffect(entropy, 3, Slots.Self, BasicEffects.DidThat(false, 2));
            interest1.Effects[3] = Effects.GenerateEffect(BasicEffects.GetVisuals("Salt/Cube", false, Slots.Self), 0, null, anims_on);
            interest1.Effects[4] = Effects.GenerateEffect(trigger, 15, Targeting.Unit_AllOpponents, anims_on);
            interest1.AddIntentsToTarget(Slots.FrontLeftRight, [Entropy.Intent_7_9]);
            interest1.AddIntentsToTarget(Slots.Self, [Entropy.Intent_1_3]);
            interest1.AddIntentsToTarget(Targeting.Unit_AllOpponents, [IntentType_GameIDs.Misc_State_Sit.ToString()]);
            interest1.AnimationTarget = Slots.FrontLeftRight;
            interest1.Visuals = LoadedAssetsHandler.GetCharacterAbility("Purify_1_A").visuals;

            Ability interest2 = new Ability(interest1.ability, "Cat_Interest_2_A", interest1.Cost);
            interest2.Name = "Dozen Interest";
            interest2.Description = "Distribute 11 Entropy between the Left, Right, and Opposing enemies. Gain 3 Entropy if any of them didn't already have Entropy.\nTrigger and hasten Entropy on all enemies if Attack Animations are on.";
            interest2.Effects[1].entryVariable = 11;
            interest2.EffectIntents[1].intents[0] = Entropy.Intent_10_12;

            Ability interest3 = new Ability(interest2.ability, "Cat_Interest_3_A", interest1.Cost);
            interest3.Name = "Score Interest";
            interest3.Description = "Distribute 14 Entropy between the Left, Right, and Opposing enemies. Gain 3 Entropy if any of them didn't already have Entropy.\nTrigger and hasten Entropy on all enemies if Attack Animations are on.";
            interest3.Effects[1].entryVariable = 14;
            interest3.EffectIntents[1].intents[0] = Entropy.Intent_1_3;

            Ability interest4 = new Ability(interest3.ability, "Cat_Interest_4_A", interest1.Cost);
            interest4.Name = "Gross Interest";
            interest4.Description = "Distribute 16 Entropy between the Left, Right, and Opposing enemies. Gain 3 Entropy if any of them didn't already have Entropy.\nTrigger and hasten Entropy on all enemies if Attack Animations are on.";
            interest4.Effects[1].entryVariable = 16;
            interest4.EffectIntents[1].intents[0] = Entropy.Intent_4_6;

            IncreaseStatusEffectsEffect neg_up = ScriptableObject.CreateInstance<IncreaseStatusEffectsEffect>();
            neg_up.m_AffectStatusEffects = true;
            neg_up.m_AffectFieldEffects = false;
            neg_up._increasePositives = false;

            Ability graph1 = new Ability("Linear Graph", "Cat_Graph_1_A");
            graph1.Description = "Deal 5 damage and inflict 5 Entropy on the Left and Right enemies.\nIncrease their Negative Status Effects by 2 if Attack Animations are on.\nGain 4 Entropy.";
            graph1.AbilitySprite = ResourceLoader.LoadSprite("ability_graph.png");
            graph1.Cost = [Pigments.Blue, Pigments.Yellow, Pigments.Red];
            graph1.Effects = new EffectInfo[4];
            graph1.Effects[0] = Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 5, Slots.LeftRight);
            graph1.Effects[1] = Effects.GenerateEffect(entropy, 5, Slots.LeftRight);
            graph1.Effects[2] = Effects.GenerateEffect(neg_up, 2, Slots.LeftRight, anims_on);
            graph1.Effects[3] = Effects.GenerateEffect(entropy, 4, Slots.Self);
            graph1.AddIntentsToTarget(Slots.LeftRight, ["Damage_3_6", Entropy.Intent_4_6, "Misc"]);
            graph1.AddIntentsToTarget(Slots.Self, [Entropy.Intent_4_6]);
            graph1.AnimationTarget = Slots.LeftRight;
            graph1.Visuals = CustomVisuals.GetVisuals("Salt/Drill");

            Ability graph2 = new Ability(graph1.ability, "Cat_Graph_2_A", graph1.Cost);
            graph2.Name = "Polynomial Graph";
            graph2.Description = "Deal 6 damage and inflict 5 Entropy on the Left and Right enemies.\nIncrease their Negative Status Effects by 3 if Attack Animations are on.\nGain 5 Entropy.";
            graph2.Effects[0].entryVariable = 6;
            graph2.Effects[2].entryVariable = 3;
            graph2.Effects[3].entryVariable = 5;

            Ability graph3 = new Ability(graph2.ability, "Cat_Graph_3_A", graph1.Cost);
            graph3.Name = "Exponential Graph";
            graph3.Description = "Deal 8 damage and inflict 6 Entropy on the Left and Right enemies.\nIncrease their Negative Status Effects by 3 if Attack Animations are on.\nGain 6 Entropy.";
            graph3.Effects[0].entryVariable = 8;
            graph3.Effects[1].entryVariable = 6;
            graph3.Effects[3].entryVariable = 6;
            graph3.EffectIntents[0].intents[0] = "Damage_7_10";

            Ability graph4 = new Ability(graph3.ability, "Cat_Graph_4_A", graph1.Cost);
            graph4.Name = "Factorial Graph";
            graph4.Description = "Deal 9 damage and inflict 6 Entropy on the Left and Right enemies.\nIncrease their Negative Status Effects by 4 if Attack Animations are on.\nGain 7 Entropy.";
            graph4.Effects[0].entryVariable = 9;
            graph4.Effects[2].entryVariable = 4;
            graph4.Effects[3].entryVariable = 7;
            graph4.EffectIntents[1].intents[0] = Entropy.Intent_7_9;

            Ability line1 = new Ability("Line Shape", "Cat_Line_1_A");
            line1.Description = "Deal 3 damage to the Highest and Lowest health enemies. Inflict Entropy on both equal to the total damage dealt.\nGain 6 Entropy; 9 instead if Attack Animations are off.";
            line1.AbilitySprite = ResourceLoader.LoadSprite("ability_line.png");
            line1.Cost = [Pigments.Blue, Pigments.Purple, Pigments.Red];
            line1.Effects = new EffectInfo[3];
            line1.Effects[0] = Effects.GenerateEffect(damage_entropy, 3, highlow);
            line1.Effects[1] = Effects.GenerateEffect(entropy, 6, Slots.Self, anims_on);
            line1.Effects[2] = Effects.GenerateEffect(entropy, 9, Slots.Self, anims_off);
            line1.AddIntentsToTarget(Targeting.Unit_AllOpponents, ["Misc_Hidden"]);
            line1.AddIntentsToTarget(highlow, ["Damage_3_6", Entropy.Intent_4_6]);
            line1.AddIntentsToTarget(Slots.Self, [Entropy.Intent_7_9]);
            line1.AnimationTarget = highlow;
            line1.Visuals = Visuals.Strum;

            Ability line2 = new Ability(line1.ability, "Cat_Line_2_A", line1.Cost);
            line2.Name = "Line Weight";
            line2.Description = "Deal 4 damage to the Highest and Lowest health enemies. Inflict Entropy on both equal to the total damage dealt.\nGain 7 Entropy; 10 instead if Attack Animations are off.";
            line2.Effects[0].entryVariable = 4;
            line2.EffectIntents[1].intents[1] = Entropy.Intent_7_9;
            line2.Effects[1].entryVariable = 7;
            line2.Effects[2].entryVariable = 10;
            line2.EffectIntents[2].intents[0] = Entropy.Intent_10_12;

            Ability line3 = new Ability(line2.ability, "Cat_Line_3_A", line1.Cost);
            line3.Name = "Line Gesture";
            line3.Description = "Deal 5 damage to the Highest and Lowest health enemies. Inflict Entropy on both equal to the total damage dealt.\nGain 8 Entropy; 11 instead if Attack Animations are off.";
            line3.Effects[0].entryVariable = 5;
            line3.EffectIntents[1].intents[1] = Entropy.Intent_10_12;
            line3.Effects[1].entryVariable = 8;
            line3.Effects[2].entryVariable = 11;

            Ability line4 = new Ability(line3.ability, "Cat_Line_4_A", line1.Cost);
            line4.Name = "Line Contour";
            line4.Description = "Deal 6 damage to the Highest and Lowest health enemies. Inflict Entropy on both equal to the total damage dealt.\nGain 9 Entropy; 12 instead if Attack Animations are off.";
            line4.Effects[0].entryVariable = 6;
            line4.Effects[1].entryVariable = 9;
            line4.Effects[2].entryVariable = 12;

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
