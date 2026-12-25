using Ben10MiraMod.Modifiers;
using Ben10MiraMod.Options.Roles;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Ben10MiraMod.Buttons;

/// <summary>Transforms into the selected alien. Press again to change back early.</summary>
public class OmnitrixButton : CustomActionButton
{
    public override string Name => "ben10.button.omnitrix";
    public override float Cooldown => OptionGroupSingleton<Ben10ImpostorOptions>.Instance.TransformCooldown.Value;
    public override float InitialCooldown => 0;
    public override float EffectDuration => OptionGroupSingleton<Ben10ImpostorOptions>.Instance.AlienDuration.Value;
    public override LoadableAsset<Sprite> Sprite => Ben10Assets.OmnitrixButton;
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;
    public override Color TextOutlineColor => new Color32(100, 220, 40, 255);

    public override bool Enabled(RoleBehaviour? role) => role is Ben10ImpostorRole;
    public override bool IsEffectCancellable() => true;
    public override bool CanUse() => Ben10State.Unlocked > 0 && PlayerControl.LocalPlayer.moveable;

    protected override void OnClick() =>
        PlayerControl.LocalPlayer.RpcAddModifier<AlienFormModifier>((int)Ben10State.Selected);

    public override void OnEffectEnd()
    {
        // A meeting or death may already have removed it.
        if (PlayerControl.LocalPlayer.HasModifier<AlienFormModifier>())
        {
            PlayerControl.LocalPlayer.RpcRemoveModifier<AlienFormModifier>();
        }
    }
}
