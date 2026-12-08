using Content.Shared.StatusEffectNew;
using Content.Shared.Xenoarchaeology.Artifact.XAE.Components;

namespace Content.Shared.Xenoarchaeology.Artifact.XAE;

/// <summary>
/// System for xeno artifact effects that deafen nearby entities for a duration.
/// </summary>
public sealed partial class XAEDeafeningSystem : BaseXAESystem<XAEDeafeningComponent>
{
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private StatusEffectsSystem _statusEffects = default!;

    protected override void OnActivated(Entity<XAEDeafeningComponent> ent, ref XenoArtifactNodeActivatedEvent args)
    {
        var entitiesInRange = _lookup.GetEntitiesInRange(args.Artifact.Owner, ent.Comp.Radius);

        foreach (var target in entitiesInRange)
        {
            _statusEffects.TryAddStatusEffectDuration(target, "StatusEffectDeaf", ent.Comp.Duration);
        }
    }
}
