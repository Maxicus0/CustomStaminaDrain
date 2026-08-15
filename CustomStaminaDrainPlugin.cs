using BepInEx;
using BepInEx.Configuration;
using GameNetcodeStuff;
using HarmonyLib;
using System;
using UnityEngine;

namespace LethalCompanyCustomStamina
{
    [BepInPlugin("com.customstaminadrain.plugin", "Custom Stamina Drain", "1.0.0")]
    public class StaminaModifierPlugin : BaseUnityPlugin
    {
        internal const float VanillaJumpCost = 0.08f;

        public static ConfigEntry<float> StaminaDrainMultiplier;

        private Harmony harmony;

        internal static StaminaModifierPlugin Instance;

        private void Awake()
        {
            Instance = this;

            StaminaDrainMultiplier = Config.Bind(
                "General",
                "StaminaDrainMultiplier",
                0.5f,
                new ConfigDescription(
                    "Stamina drain multiplier",
                    new AcceptableValueRange<float>(0.01f, 10f)));

            harmony = new Harmony("com.customstaminadrain.plugin");

            try
            {
                harmony.PatchAll();

                Logger.LogInfo(
                    "[\"Custom Stamina Drain\"] loaded. " +
                    $"Multiplier = {Multiplier:0.##}");
            }
            catch (Exception ex)
            {
                Logger.LogError(
                    $"[\"Custom Stamina Drain\"] Failed to apply Harmony patches:\n{ex}");
            }
        }

        internal static float Multiplier
        {
            get
            {
                if (StaminaDrainMultiplier == null)
                    return 1f;

                return Mathf.Clamp(
                    StaminaDrainMultiplier.Value,
                    0.01f,
                    10f);
            }
        }

        internal static void LogInfo(string message)
        {
            Instance?.Logger.LogInfo(message);
        }

        internal static void LogWarning(string message)
        {
            Instance?.Logger.LogWarning(message);
        }

        internal static void LogError(string message)
        {
            Instance?.Logger.LogError(message);
        }
    }

    [HarmonyPatch(typeof(PlayerControllerB))]
    internal static class PlayerControllerBPatch
    {
        private static float CaptureSprintMeter(PlayerControllerB instance)
        {
            if (instance == null || !instance.IsOwner || !instance.isPlayerControlled)
                return float.NaN;

            return instance.sprintMeter;
        }

        private static void ApplyScaledDrain(PlayerControllerB instance, float before)
        {
            if (instance == null || float.IsNaN(before))
                return;

            float delta = instance.sprintMeter - before;

            if (delta >= 0f)
                return;

            float multiplier = StaminaModifierPlugin.Multiplier;
            float corrected = before + delta * multiplier;

            instance.sprintMeter = Mathf.Clamp01(corrected);
        }
        [HarmonyPatch("LateUpdate")]
        [HarmonyPrefix]
        private static void LateUpdatePrefix(
            PlayerControllerB __instance,
            out float __state)
        {
            __state = CaptureSprintMeter(__instance);
        }

        [HarmonyPatch("LateUpdate")]
        [HarmonyPostfix]
        private static void LateUpdatePostfix(
            PlayerControllerB __instance,
            float __state)
        {
            ApplyScaledDrain(__instance, __state);
        }
        [HarmonyPatch("Jump_performed")]
        [HarmonyPrefix]
        private static void JumpPrefix(
            PlayerControllerB __instance,
            out float __state)
        {
            __state = CaptureSprintMeter(__instance);
        }

        [HarmonyPatch("Jump_performed")]
        [HarmonyPostfix]
        private static void JumpPostfix(
            PlayerControllerB __instance,
            float __state)
        {
            ApplyScaledDrain(__instance, __state);
        }
    }
}
