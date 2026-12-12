using Content.Shared.Examine;
using Content.Shared.Random.Helpers;
using Content.Shared.Speech.Deafness;
using Content.Shared.Xenoarchaeology.Artifact.XAE.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Network;
using Robust.Shared.Timing;

namespace Content.Shared.Xenoarchaeology.Artifact.XAE;

/// <summary>
/// System for xeno artifact effects that deafen nearby entities for a duration.
/// </summary>
public sealed partial class XAEDeafeningSystem : BaseXAESystem<XAEDeafeningComponent>
{
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private DeafStatusEffectSystem _deafness = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private ExamineSystemShared _examine = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private INetManager _net = default!;

    protected override void OnActivated(Entity<XAEDeafeningComponent> ent, ref XenoArtifactNodeActivatedEvent args)
    {
        var entitiesInRange = _lookup.GetEntitiesInRange(args.Artifact.Owner, ent.Comp.Radius);

        foreach (var target in entitiesInRange)
        {
            if (!SharedRandomExtensions.PredictedProb(_timing, ent.Comp.Probability, GetNetEntity(target)))
                continue;

            if (!_examine.InRangeUnOccluded(target, args.Artifact.Owner, ent.Comp.Radius))
                continue;

            _deafness.TryAddDeafness(target, ent.Comp.Duration, args.Artifact);
        }

        if (_net.IsServer)
            _audio.PlayPvs(ent.Comp.EffectSound, args.Artifact);
    }
}
