using Ben10MiraMod.Modifiers;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Ben10MiraMod.Buttons;

/// <summary>The one kill each alien gets per game.</summary>
public class AlienAbilityButton : CustomActionButton<PlayerControl>
{
    public override string Name => "ben10.button.ability";
    public override float Cooldown => 1;
    public override float InitialCooldown => 0;
    public override LoadableAsset<Sprite> Sprite => Ben10Assets.AbilityButton;
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.SecondaryAbility;
    public override Color TextOutlineColor => new Color32(100, 220, 40, 255);

    // Four Arms reaches further.
    public override float Distance => Form?.Alien == AlienType.FourArms ? base.Distance * 1.5f : base.Distance;

    private static AlienFormModifier? Form => PlayerControl.LocalPlayer.GetModifier<AlienFormModifier>();

    public override bool Enabled(RoleBehaviour? role) => role is Ben10ImpostorRole;

    public override bool CanUse()
    {
        // The base method highlights a target, so only call it when a kill is possible.
        if (Form is not { } form || !Ben10State.HasKill(form.Alien))
        {
            ResetTarget();
            return false;
        }

        return base.CanUse();
    }

    public override PlayerControl? GetTarget() => PlayerControl.LocalPlayer.GetClosestPlayer(false, Distance);

    public override void SetOutline(bool active) =>
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(Color.green));

    public override bool IsTargetValid(PlayerControl? target) => target != null && !target.Data.IsDead;

    protected override void OnClick()
    {
        if (Target == null || Form is not { } form) return;

        Ben10State.UseKill(form.Alien);
        Ben10State.AlienTargetId = Target.PlayerId;
        PlayerControl.LocalPlayer.RpcCustomMurder(Target, resetKillTimer: false, teleportMurderer: false);
    }
}
