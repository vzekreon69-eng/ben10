using Ben10MiraMod.Modifiers;
using HarmonyLib;
using MiraAPI.Modifiers;

namespace Ben10MiraMod.Patches;

/// <summary>Stops the normal kill button giving an alien form extra kills.</summary>
[HarmonyPatch(typeof(KillButton), nameof(KillButton.DoClick))]
public static class BlockKillInAlienForm
{
    public static bool Prefix() => !PlayerControl.LocalPlayer.HasModifier<AlienFormModifier>();
}
