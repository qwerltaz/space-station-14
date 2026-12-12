using Content.Shared.Alert;
using Content.Shared.StatusEffectNew.Components;
using Robust.Shared.Prototypes;

namespace Content.Shared.StatusEffectNew;

/// <summary>
/// Handles displaying status effects that should show an alert, optionally with a duration.
/// </summary>
public sealed partial class StatusEffectAlertSystem : EntitySystem
{
    [Dependency] private AlertsSystem _alerts = default!;

    [Dependency] private StatusEffectsSystem _statusEffects = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StatusEffectAlertComponent, StatusEffectAppliedEvent>(OnStatusEffectApplied);
        SubscribeLocalEvent<StatusEffectAlertComponent, StatusEffectRemovedEvent>(OnStatusEffectRemoved);
        SubscribeLocalEvent<StatusEffectAlertComponent, StatusEffectEndTimeUpdatedEvent>(OnEndTimeUpdated);
    }

    private void OnStatusEffectApplied(Entity<StatusEffectAlertComponent> ent, ref StatusEffectAppliedEvent args)
    {
        RefreshAlert(args.Target, ent.Comp.Alert);
    }

    private void OnStatusEffectRemoved(Entity<StatusEffectAlertComponent> ent, ref StatusEffectRemovedEvent args)
    {
        RefreshAlert(args.Target, ent.Comp.Alert);
    }

    private void OnEndTimeUpdated(Entity<StatusEffectAlertComponent> ent, ref StatusEffectEndTimeUpdatedEvent args)
    {
        RefreshAlert(args.Target, ent.Comp.Alert);
    }

    /// <summary>
    /// Recomputes the alert from every active status effect that uses the same alert.
    /// This keeps the alert visible while at least one such effect remains, and only shows
    /// a duration when all of them are temporary.
    /// </summary>
    private void RefreshAlert(EntityUid target, ProtoId<AlertPrototype> alert)
    {
        TimeSpan? endTime = null;
        var showDuration = true;
        var found = false;

        if (_statusEffects.TryEffectsWithComp<StatusEffectAlertComponent>(target, out var effects))
        {
            foreach (var effect in effects)
            {
                if (effect.Comp1.Alert != alert)
                    continue;

                found = true;

                if (!effect.Comp1.ShowDuration || effect.Comp2.EndEffectTime is not { } effectEnd)
                {
                    showDuration = false;
                    endTime = null;
                    break;
                }

                if (endTime is null || effectEnd > endTime.Value)
                    endTime = effectEnd;
            }
        }

        if (!found)
        {
            _alerts.ClearAlert(target, alert);
            return;
        }

        _alerts.UpdateAlert(target, alert, cooldown: showDuration ? endTime : null);
    }
}
