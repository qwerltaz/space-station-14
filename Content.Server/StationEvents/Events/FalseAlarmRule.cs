using System.Linq;
using Content.Server.StationEvents.Components;
using Content.Shared.GameTicking.Components;
using Content.Shared.StationEvents.Components;
using Content.Shared.StationEvents.Events;
using Robust.Shared.Random;

namespace Content.Server.StationEvents.Events;

/// <summary>
/// Mimics another event with a false announcement.
/// </summary>
public sealed partial class FalseAlarmRule : StationEventSystem<FalseAlarmRuleComponent>
{
    [Dependency] private EventManagerSystem _event = default!;

    protected override void Added(Entity<FalseAlarmRuleComponent, GameRuleComponent> ent, ref GameRuleAddedEvent args)
    {
        var candidates = _event.AllEvents().Where(p => p.Value.StartAnnouncement is not null);
        if (ent.Comp1.Whitelist.Count > 0)
            candidates = candidates.Where(p => ent.Comp1.Whitelist.Contains(p.Key.ID));

        var candidatesList = candidates.Select(p => p.Value).ToList();

        if (candidatesList.Count > 0
            && TryComp<StationEventComponent>(ent, out var stationEvent))
        {
            var picked = RobustRandom.Pick(candidatesList);

            stationEvent.StartAnnouncement = picked.StartAnnouncement;
            stationEvent.StartAudio = picked.StartAudio;
            stationEvent.StartAnnouncementColor = picked.StartAnnouncementColor;
        }

        base.Added(ent, ref args);
    }
}
