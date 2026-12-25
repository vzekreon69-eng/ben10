using Ben10MiraMod.Visuals;
using MiraAPI.Modifiers;

namespace Ben10MiraMod.Modifiers;

/// <summary>
/// The alien disguise. It is added by RPC, so these methods run on every client.
/// The button owns the 15 second timer.
/// </summary>
public class AlienFormModifier : BaseModifier
{
    private const float XLR8SpeedBoost = 1.6f;

    private AlienSprite? _sprite;

    public AlienFormModifier(int alien)
    {
        Alien = (AlienType)alien;
    }

    public AlienType Alien { get; }

    public override string ModifierName => Alien.ToString();

    public override void OnActivate()
    {
        // Placeholder look: a plain coloured crewmate named after the alien.
        // Colour ids: 10 = cyan, 0 = red.
        Player.RawSetName(Alien.ToString());
        Player.RawSetColor(Alien == AlienType.XLR8 ? 10 : 0);
        Player.RawSetHat(string.Empty, 0);
        Player.RawSetSkin(string.Empty, 0);
        Player.RawSetVisor(string.Empty, 0);
        Player.RawSetPet(string.Empty, 0);

        if (Alien == AlienType.XLR8) Player.MyPhysics.Speed *= XLR8SpeedBoost;

        // Replaces the coloured placeholder if this alien has art.
        _sprite = AlienSprite.TryCreate(Player, Alien);
    }

    public override void Update() => _sprite?.Update();

    public override void OnDeactivate()
    {
        _sprite?.Destroy();
        _sprite = null;

        var outfit = Player.Data.DefaultOutfit;
        Player.RawSetName(Player.Data.PlayerName);
        Player.RawSetColor(outfit.ColorId);
        Player.RawSetHat(outfit.HatId, outfit.ColorId);
        Player.RawSetSkin(outfit.SkinId, outfit.ColorId);
        Player.RawSetVisor(outfit.VisorId, outfit.ColorId);
        Player.RawSetPet(outfit.PetId, outfit.ColorId);

        if (Alien == AlienType.XLR8) Player.MyPhysics.Speed /= XLR8SpeedBoost;
    }

    public override void OnMeetingStart() => ModifierComponent?.RemoveModifier(this);

    public override void OnDeath(DeathReason reason) => ModifierComponent?.RemoveModifier(this);
}
