using Ben10MiraMod.Buttons;
using Ben10MiraMod.Modifiers;
using Ben10MiraMod.Options.Roles;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;

namespace Ben10MiraMod;

public static class Ben10Events
{
    [RegisterEvent]
    public static void RoundStart(RoundStartEvent @event)
    {
        // Only a new game wipes progress, not the end of a meeting.
        if (@event.TriggeredByIntro) Ben10State.Reset();
    }

    [RegisterEvent]
    public static void AfterMurder(AfterMurderEvent @event)
    {
        if (!@event.Source.AmOwner || @event.Source.Data.Role is not Ben10ImpostorRole) return;

        // Alien kills don't unlock anything.
        if (Ben10State.AlienTargetId == @event.Target.PlayerId)
        {
            Ben10State.AlienTargetId = null;
            return;
        }

        if (@event.Source.HasModifier<AlienFormModifier>()) return;

        if (Ben10State.UnlockNext())
        {
            CustomButtonSingleton<OmnitrixButton>.Instance.SetTimer(
                OptionGroupSingleton<Ben10ImpostorOptions>.Instance.TransformCooldown.Value);
        }
    }
}
