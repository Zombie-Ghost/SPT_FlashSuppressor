using System;
using System.Reflection;
using HarmonyLib;

namespace FlashSuppressor
{
    [HarmonyPatch(typeof(MuzzleManager), nameof(MuzzleManager.UpdateJetsAndFumes))]
    internal static class MuzzleFlashPatch
    {
        private static readonly FieldInfo MuzzleJetsField = AccessTools.Field(typeof(MuzzleManager), "__muzzleJets");
        private static bool _missingFieldWarningLogged;

        private static void Postfix(MuzzleManager __instance)
        {
            if (!FlashSuppressorPlugin.DisableFlashMuzzle.Value)
            {
                return;
            }

            if (MuzzleJetsField == null)
            {
                if (!_missingFieldWarningLogged)
                {
                    FlashSuppressorPlugin.LogSource.LogWarning("MuzzleManager.__muzzleJets was not found; muzzle flash suppression is unavailable.");
                    _missingFieldWarningLogged = true;
                }

                return;
            }

            var muzzleJets = MuzzleJetsField.GetValue(__instance) as MuzzleJet[];
            if (muzzleJets == null)
            {
                return;
            }

            for (var i = 0; i < muzzleJets.Length; i++)
            {
                var muzzleJet = muzzleJets[i];
                if (muzzleJet != null)
                {
                    muzzleJet.Chance = 0f;
                }
            }
        }
    }

    [HarmonyPatch(typeof(MuzzleLight), nameof(MuzzleLight.SetIntensity))]
    internal static class MuzzleLightPatch
    {
        private static void Prefix(ref float intensity)
        {
            intensity *= FlashSuppressorPlugin.LightIntensityMultiplier.Value;
        }
    }

    [HarmonyPatch(typeof(MuzzleFume), nameof(MuzzleFume.Emit))]
    internal static class MuzzleFumePatch
    {
        private struct State
        {
            public int CountMin;
            public int CountRange;
            public float Size;
        }

        private static void Prefix(MuzzleFume __instance, out State __state)
        {
            __state = new State
            {
                CountMin = __instance.CountMin,
                CountRange = __instance.CountRange,
                Size = __instance.Size
            };

            var multiplier = FlashSuppressorPlugin.CanonSmokeMultiplier.Value / 100f;
            __instance.CountMin = ScaleCount(__state.CountMin, multiplier);
            __instance.CountRange = ScaleCount(__state.CountRange, multiplier);
            __instance.Size = __state.Size * multiplier;
        }

        private static void Postfix(MuzzleFume __instance, State __state)
        {
            __instance.CountMin = __state.CountMin;
            __instance.CountRange = __state.CountRange;
            __instance.Size = __state.Size;
        }

        private static int ScaleCount(int count, float multiplier)
        {
            return count > 0 ? Math.Max(1, (int)Math.Round(count * multiplier)) : count;
        }
    }

    [HarmonyPatch(typeof(MuzzleSmoke), nameof(MuzzleSmoke.Shot))]
    internal static class MuzzleSmokePatch
    {
        private struct State
        {
            public float SmokeStrength;
            public float SmokeIncreasingByShot;
        }

        private static void Prefix(MuzzleSmoke __instance, out State __state)
        {
            __state = new State
            {
                SmokeStrength = __instance.SmokeStrength,
                SmokeIncreasingByShot = __instance.SmokeIncreasingByShot
            };

            var multiplier = FlashSuppressorPlugin.ResidualSmokeMultiplier.Value / 100f;
            __instance.SmokeStrength = __state.SmokeStrength * multiplier;
            __instance.SmokeIncreasingByShot = __state.SmokeIncreasingByShot * multiplier;
        }

        private static void Postfix(MuzzleSmoke __instance, State __state)
        {
            __instance.SmokeStrength = __state.SmokeStrength;
            __instance.SmokeIncreasingByShot = __state.SmokeIncreasingByShot;
        }
    }
}
