using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using BepInEx.Logging;

namespace ICanRunForever
{
    [BepInPlugin("com.ryzen.icanrunforever", "I Can Run Forever", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource Log { get; private set; }
        
        public static ConfigEntry<bool> IsModEnabled { get; private set; }
        
        private void Awake()
        {
            Log = Logger;
            IsModEnabled = Config.Bind("Main Settings", "Plugin on/off", true, "Enable or disable plugin.");

            var harmony = new Harmony("com.ryzen.icanrunforever");
            
            harmony.PatchAll();
            Log.LogInfo("ICanRunForever: Mod loaded. Stamina is just a nuisance!");
        }
    }
}