using Content.Shared.Popups;
using Content.Shared.Speech.Components;
using Content.Shared.StatusEffectNew;

namespace Content.Shared.Speech.Deafness;

public abstract partial class DeafStatusEffectSystem : EntitySystem
{
    [Dependency] private SharedPopupSystem _popup = default!;

    [SubscribeLocalEvent]
    protected virtual void OnApplied(Entity<DeafStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {

        if (ent.Comp.ShowPopup)
            _popup.PopupEntity(Loc.GetString("deaf-status-effect-applied"), args.Target, args.Target, PopupType.Large);
    }
}
