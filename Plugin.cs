using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using NoScavSelect.Patches;

namespace NoScavSelect
{
    [BepInPlugin("com.mcreaper.noscavselect", "No Scav Select", "3.0.0")]
    [BepInDependency("com.sptushonka.core", ">=5.0.0")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;

            new SkipSideSelect().Enable();

            LogSource.LogInfo("[No Scav Select] plugin loaded!");
        }
    }
}
