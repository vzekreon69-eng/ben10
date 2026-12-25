using Ben10MiraMod.Modifiers;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Ben10MiraMod.Buttons;

/// <summary>Picks which unlocked alien the Omnitrix will use.</summary>
public class SelectAlienButton : CustomActionButton
{
    public override string Name => "ben10.button.select";
    public override float Cooldown => 0.5f;
    public override float InitialCooldown => 0;
    public override LoadableAsset<Sprite> Sprite => Ben10Assets.OmnitrixButton;

    public override bool Enabled(RoleBehaviour? role) => role is Ben10ImpostorRole;

    public override bool CanUse() =>
        Ben10State.Unlocked > 1 && !PlayerControl.LocalPlayer.HasModifier<AlienFormModifier>();

    protected override void OnClick() => Ben10State.SelectNext();

    protected override void FixedUpdate(PlayerControl playerControl) =>
        OverrideName(Ben10State.Unlocked == 0 ? "LOCKED" : Ben10State.Selected.ToString().ToUpperInvariant());
}
