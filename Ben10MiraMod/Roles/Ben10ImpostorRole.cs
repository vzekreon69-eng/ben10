using MiraAPI.Roles;
using UnityEngine;

namespace Ben10MiraMod;

public class Ben10ImpostorRole : ImpostorRole, ICustomRole
{
    public string IdPart => "Ben10Impostor";
    public string IdPrefix => "zekreon.ben10miramod.Role";
    public Color RoleColor => new Color32(100, 220, 40, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        CanGetKilled = true,
        CanUseVent = true,
        DefaultChance = 100,
        DefaultRoleCount = 1
    };

}
