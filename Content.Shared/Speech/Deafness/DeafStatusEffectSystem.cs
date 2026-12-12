using Content.Shared.Inventory;
using Content.Shared.Popups;
using Content.Shared.Screech;
using Content.Shared.StatusEffectNew;
using Robust.Shared.Prototypes;

namespace Content.Shared.Speech.Deafness;

public abstract partial class DeafStatusEffectSystem : EntitySystem
{
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private StatusEffectsSystem _statusEffectsSystem = default!;

    private static readonly EntProtoId DeafStatusEffect = "DeafStatusEffect";

    public override void Initialize()
    {
        base.Initialize();

        Subs.SubscribeWithRelay<NoiseProtectionComponent, DeafeningAttemptEvent>(OnNoiseProtectionAttempt, held: false);
    }

    [SubscribeLocalEvent]
    protected virtual void OnApplied(Entity<DeafStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {
        if (ent.Comp.ShowPopup)
            _popup.PopupEntity(Loc.GetString("deaf-status-effect-applied"), args.Target, args.Target, PopupType.Large);
    }

    private void OnNoiseProtectionAttempt(Entity<NoiseProtectionComponent> ent, ref DeafeningAttemptEvent args)
    {
        args.Cancelled = true;
    }

    /// <summary>
    /// Checks whether the target can currently be deafened. This respects noise protection
    /// (such as headphones) and any other deafening immunity, and checks that the deafness
    /// status effect can be added.
    /// </summary>
    public bool CanDeafen(EntityUid target, EntityUid? source = null)
    {
        if (IsDeafeningCancelled(target, source))
            return false;

        return _statusEffectsSystem.CanAddStatusEffect(target, DeafStatusEffect);
    }

    /// <summary>
    /// Attempts to deafen the target for the given duration. The attempt is canceled by
    /// noise protection or any other deafening immunity.
    /// </summary>
    /// <returns>True if the target was deafened or was already deaf.</returns>
    public bool TryAddDeafness(EntityUid target, TimeSpan? duration, EntityUid? source = null)
    {
        if (IsDeafeningCancelled(target, source))
            return false;

        return _statusEffectsSystem.TryAddStatusEffectDuration(target, DeafStatusEffect, duration);
    }

    private bool IsDeafeningCancelled(EntityUid target, EntityUid? source)
    {
        var attempt = new DeafeningAttemptEvent(target, source);
        RaiseLocalEvent(target, ref attempt);

        return attempt.Cancelled;
    }
}
