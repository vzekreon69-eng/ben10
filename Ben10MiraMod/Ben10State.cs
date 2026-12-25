using System;
using System.Collections.Generic;

namespace Ben10MiraMod;

/// <summary>Progress of the local player only. Other players never need it.</summary>
public static class Ben10State
{
    private static readonly HashSet<AlienType> UsedKills = new();

    public static int Unlocked { get; private set; }
    public static AlienType Selected { get; private set; }
    public static byte? AlienTargetId { get; set; }

    public static void Reset()
    {
        Unlocked = 0;
        Selected = AlienType.XLR8;
        AlienTargetId = null;
        UsedKills.Clear();
    }

    /// <returns>True if this was the first unlock.</returns>
    public static bool UnlockNext()
    {
        if (Unlocked >= Enum.GetValues<AlienType>().Length) return false;

        Selected = (AlienType)Unlocked;
        Unlocked++;
        return Unlocked == 1;
    }

    public static void SelectNext()
    {
        if (Unlocked > 0) Selected = (AlienType)(((int)Selected + 1) % Unlocked);
    }

    public static bool HasKill(AlienType alien) => !UsedKills.Contains(alien);
    public static void UseKill(AlienType alien) => UsedKills.Add(alien);
}
