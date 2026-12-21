using System.Linq;
using Content.Server.StationEvents.Components;
using Content.Server.VentHorde.Systems;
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
    [Dependency] private VentHordeSystem _horde = default!;
    [Dependency] private GreytideVirusRule _greytide = default!;
    [Dependency] private IComponentFactory _componentFactory = default!;

    protected override void Added(Entity<FalseAlarmRuleComponent, GameRuleComponent> ent, ref GameRuleAddedEvent args)
    {
        var candidates = _event.AllEvents().Where(p => p.Value.StartAnnouncement is not null);
        if (ent.Comp1.Whitelist.Count > 0)
            candidates = candidates.Where(p => ent.Comp1.Whitelist.Contains(p.Key.ID));

        var candidatesList = candidates.ToList();

        if (candidatesList.Count <= 0
            || !TryComp<StationEventComponent>(ent, out var stationEvent))
        {
            base.Added(ent, ref args);
            return;
        }

        var (prototype, source) = RobustRandom.Pick(candidatesList);

        stationEvent.StartAnnouncement = source.StartAnnouncement;
        stationEvent.StartAudio = source.StartAudio;
        stationEvent.StartAnnouncementColor = source.StartAnnouncementColor;

        // Event-specific announcement work.

        if (prototype.HasComp<VentHordeRuleComponent>(_componentFactory) && _horde.ChooseVent() is { } vent)
            _horde.FormatHordeAnnouncement(vent, ent.Owner);

        if (prototype.TryComp<GreytideVirusRuleComponent>(out var virusComp, _componentFactory))
            _greytide.FormatVirusAnnouncement(ent.Owner, virusComp);

        base.Added(ent, ref args);
    }
}
