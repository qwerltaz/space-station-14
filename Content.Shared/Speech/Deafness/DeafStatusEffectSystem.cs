using Content.Shared.Popups;
using Content.Shared.Speech.Components;
using Content.Shared.StatusEffectNew;

namespace Content.Shared.Speech.Deafness;

public sealed partial class DeafStatusEffectSystem : EntitySystem
{
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private StatusEffectsSystem _statusEffects = default!;

    [SubscribeLocalEvent]
    private void OnApplied(Entity<DeafStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {
        EnsureComp<DeafComponent>(args.Target);

        if (ent.Comp.ShowPopup)
            _popup.PopupEntity(Loc.GetString("deaf-status-effect-applied"), args.Target, args.Target, PopupType.Large);
    }

    [SubscribeLocalEvent]
    private void OnRemoved(Entity<DeafStatusEffectComponent> ent, ref StatusEffectRemovedEvent args)
    {
        if (_statusEffects.TryEffectsWithComp<DeafStatusEffectComponent>(args.Target, out var effects))
        {
            foreach (var effect in effects)
            {
                if (effect.Comp2.Applied)
                    return;
            }
        }

        RemComp<DeafComponent>(args.Target);
    }
}
