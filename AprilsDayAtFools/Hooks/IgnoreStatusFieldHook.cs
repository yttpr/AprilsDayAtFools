using BrutalAPI;
using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static UnityEngine.UI.CanvasScaler;

namespace AprilsDayAtFools
{
    public static class IgnoreStatusFieldHook
    {
        public static bool CheckCondition(IUnit unit)
        {
            return false;
        }
        public static Type[] GetAllDerived(Type baze)
        {
            List<Type> typeList = new List<Type>();
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (Type type in assembly.GetTypes())
                {
                    if (baze.IsAssignableFrom(type) && !typeList.Contains(type) && type != baze)
                        typeList.Add(type);
                }
            }
            return typeList.ToArray();
        }

        public static void Setup()
        {
            foreach (Type type in GetAllDerived(typeof(StatusEffect_SO)))
            {
                try
                {
                    IDetour idetour1 = new Hook(type.GetMethod("OnTriggerAttached", ~BindingFlags.Default), typeof(IgnoreStatusFieldHook).GetMethod(nameof(StatusDoNothing), ~BindingFlags.Default));
                    IDetour idetour2 = new Hook(type.GetMethod("OnTriggerDettached", ~BindingFlags.Default), typeof(IgnoreStatusFieldHook).GetMethod(nameof(StatusDoNothing), ~BindingFlags.Default));
                }
                catch (Exception ex)
                {
                    Debug.LogError("failed hooking on status effect " + type.Name);
                }
            }
            foreach (Type type in GetAllDerived(typeof(FieldEffect_SO)))
            {
                try
                {
                    IDetour idetour3 = (IDetour)new Hook((MethodBase)type.GetMethod("OnTriggerAttached", ~BindingFlags.Default), typeof(IgnoreStatusFieldHook).GetMethod(nameof(FieldDoNothing), ~BindingFlags.Default));
                    IDetour idetour4 = (IDetour)new Hook((MethodBase)type.GetMethod("OnTriggerDettached", ~BindingFlags.Default), typeof(IgnoreStatusFieldHook).GetMethod(nameof(FieldDoNothing), ~BindingFlags.Default));
                }
                catch (Exception ex)
                {
                    Debug.LogError("failed hooking on field effect " + type.Name);
                }
            }
            foreach (Type type in GetAllDerived(typeof(IUnit)))
            {
                try
                {
                    IDetour idetour = (IDetour)new Hook((MethodBase)type.GetMethod("ContainsStatusEffect", ~BindingFlags.Default), typeof(IgnoreStatusFieldHook).GetMethod(nameof(DoNotHaveStatus), ~BindingFlags.Default));
                }
                catch (Exception ex)
                {
                    Debug.LogError("failed hooking on IUnit " + type.Name);
                }
            }
        }

        public static void StatusDoNothing(Action<StatusEffect_SO, StatusEffect_Holder, IStatusEffector> orig, StatusEffect_SO self, StatusEffect_Holder holder, IStatusEffector effector)
        {
            if (effector is IUnit iunit && CheckCondition(iunit))
                return;
            orig(self, holder, effector);
        }

        public static void FieldDoNothing(Action<FieldEffect_SO, FieldEffect_Holder, IStatusEffector> orig, FieldEffect_SO self, FieldEffect_Holder holder, IStatusEffector effector)
        {
            if (effector is IUnit iunit && CheckCondition(iunit))
                return;
            orig(self, holder, effector);
        }

        public static bool DoNotHaveStatus(Func<IUnit, string, int, bool> orig, IUnit self, string status, int amount)
        {
            return !CheckCondition(self) && orig(self, status, amount);
        }
    }
}
