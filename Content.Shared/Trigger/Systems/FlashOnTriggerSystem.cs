using Content.Shared.Flash;
using Content.Shared.StatusEffectNew;
using Content.Shared.Trigger.Components.Effects;

namespace Content.Shared.Trigger.Systems;

public sealed partial class FlashOnTriggerSystem : XOnTriggerSystem<FlashOnTriggerComponent>
{
    [Dependency] private SharedFlashSystem _flash = default!;
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private StatusEffectsSystem _statusEffects = default!;

    protected override void OnTrigger(Entity<FlashOnTriggerComponent> ent, EntityUid target, ref TriggerEvent args)
    {
        _flash.FlashArea(target, args.User, ent.Comp.Range, ent.Comp.Duration, probability: ent.Comp.Probability);

        if (ent.Comp.DeafDuration is { } deafDuration)
        {
            HashSet<EntityUid> entitiesInRange = [];
            _lookup.GetEntitiesInRange(Transform(target).Coordinates, ent.Comp.Range, entitiesInRange);

            foreach (var entity in entitiesInRange)
            {
                _statusEffects.TryAddStatusEffectDuration(entity, "StatusEffectDeaf", deafDuration);
            }
        }

        args.Handled = true;
    }
}
