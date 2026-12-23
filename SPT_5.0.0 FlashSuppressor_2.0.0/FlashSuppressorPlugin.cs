using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace FlashSuppressor
{
    [BepInPlugin("com.zombieghost.flashSuppressor", "Flash Suppressor", "2.0.0")]
    public class FlashSuppressorPlugin : BasePlugin
    {
        public static ManualLogSource LogSource;

        public static ConfigEntry<bool> DisableFlashMuzzle;
        public static ConfigEntry<float> LightIntensityMultiplier;
        
        public static ConfigEntry<int> CanonSmokeMultiplier;
        public static ConfigEntry<int> ResidualSmokeMultiplier;
        
        public override void Load()
        {
            LogSource = Log;

            DisableFlashMuzzle = Config.Bind("Light", "Muzzle Flash", false, "Disable flash effect from the muzzle when no muzzle break");
            LightIntensityMultiplier = Config.Bind("Light", "Light Emission", 1.0f,
                new ConfigDescription("Adjusts the brightness of the Light Emission when firing indoors", new AcceptableValueRange<float>(0.01f, 10f)));
            
            ResidualSmokeMultiplier = Config.Bind(
                "Smoke", 
                "Smoke Residual Intensity", 
                100,
                new ConfigDescription("Controls the lingering smoke cloud in front of you after firing", new AcceptableValueRange<int>(1, 500)));

            CanonSmokeMultiplier = Config.Bind(
                "Smoke", 
                "Controls smoke expelled from the barrel upon firing", 
                100, 
                new ConfigDescription("", new AcceptableValueRange<int>(1, 500)));
            var harmony = new Harmony("com.zombieghost.flashSuppressor");
            harmony.PatchAll(typeof(FlashSuppressorPlugin).Assembly);
            var patchedMethodCount = 0;
            foreach (var _ in harmony.GetPatchedMethods())
            {
                patchedMethodCount++;
            }

            if (patchedMethodCount == 0)
            {
                LogSource.LogWarning("No game effect methods were patched.");
            }
            else
            {
                LogSource.LogInfo($"Flash Suppressor loaded; patched {patchedMethodCount} game effect methods.");
            }
        }
    }
}