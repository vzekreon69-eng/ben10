using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;

namespace Ben10MiraMod.Options.Roles;

public class Ben10ImpostorOptions : AbstractRoleOptionGroup<Ben10ImpostorRole>
{
    public override string GroupName => "ben10.settings.group";

    public ModdedNumberOption TransformCooldown { get; set; } = new("ben10.settings.transformCooldown", 20, 5, 60, 5, MiraNumberSuffixes.Seconds);
    public ModdedNumberOption AlienDuration { get; set; } = new("ben10.settings.alienDuration", 15, 5, 30, 5, MiraNumberSuffixes.Seconds);
}
