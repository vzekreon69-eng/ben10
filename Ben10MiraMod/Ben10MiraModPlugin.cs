using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MiraAPI.PluginLoading;
using MiraAPI.Translation;
using MiraAPI;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;

namespace Ben10MiraMod;

[BepInAutoPlugin("zekreon.ben10miramod", "Ben 10 Impostor")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class Ben10MiraModPlugin : BasePlugin, IMiraPlugin
{
    public Ben10MiraModPlugin()
    {
        MiraLocaleManager.Register("zekreon.ben10miramod");
    }

    public Harmony Harmony { get; } = new(Id);
    public string OptionsTitleText => "Ben 10\nImpostor";
    public string CustomOptionMenuNameTwo => "Ben 10 Options";
    public ConfigFile GetConfigFile() => Config;

    public override void Load()
    {
        Harmony.PatchAll();
    }
}
