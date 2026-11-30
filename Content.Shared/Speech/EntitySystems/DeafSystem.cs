using Content.Shared.Alert;
using Content.Shared.Speech.Components;

namespace Content.Shared.Speech.EntitySystems;

public abstract partial class DeafSystem : EntitySystem
{
    [Dependency] private AlertsSystem _alerts = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<DeafComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<DeafComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnStartup(Entity<DeafComponent> ent, ref ComponentStartup args)
    {
        _alerts.ShowAlert(ent.Owner, ent.Comp.DeafAlert);
    }

    protected virtual void OnShutdown(Entity<DeafComponent> ent, ref ComponentShutdown args)
    {
        _alerts.ClearAlert(ent.Owner, ent.Comp.DeafAlert);
    }
}
