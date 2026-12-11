using Content.Shared.Audio;
using Content.Shared.StatusEffect;
using Content.Shared.Xenoarchaeology.Artifact.XAE.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;

namespace Content.Shared.Xenoarchaeology.Artifact.XAE;

/// <summary>
/// System for xeno artifact effects that deafen nearby entities for a duration.
/// </summary>
public sealed partial class XAEDeafeningSystem : BaseXAESystem<XAEDeafeningComponent>
{
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private StatusEffectNew.StatusEffectsSystem _statusEffects = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private INetManager _net = default!;

    private static readonly ProtoId<StatusEffectPrototype> DeafStatusEffect = "DeafStatusEffect";

    protected override void OnActivated(Entity<XAEDeafeningComponent> ent, ref XenoArtifactNodeActivatedEvent args)
    {
        var entitiesInRange = _lookup.GetEntitiesInRange(args.Artifact.Owner, ent.Comp.Radius);

        foreach (var target in entitiesInRange)
        {
            _statusEffects.TryAddStatusEffectDuration(target, DeafStatusEffect.Id, ent.Comp.Duration);
        }

        if (_net.IsServer)
            _audio.PlayPvs(ent.Comp.EffectSound, args.Artifact);
    }
}
