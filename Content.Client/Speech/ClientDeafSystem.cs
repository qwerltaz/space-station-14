using Content.Shared.Speech.Components;
using Content.Shared.Speech.EntitySystems;
using Robust.Client.Audio;
using Robust.Client.Player;
using Robust.Shared;
using Robust.Shared.Configuration;
using Robust.Shared.Player;

namespace Content.Client.Speech;

public sealed partial class ClientDeafSystem : DeafSystem
{
    [Dependency] private IAudioManager _audio = default!;
    [Dependency] private IConfigurationManager _configuration = default!;
    [Dependency] private IPlayerManager _player = default!;

    private bool _isDeaf;

    public override void Initialize()
    {
        base.Initialize();

        Subs.CVar(_configuration, CVars.AudioMasterVolume, OnMasterVolumeChanged, true);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_isDeaf && _audio.BaseGain != 0f)
            _audio.SetMasterGain(0f);
    }

    [SubscribeLocalEvent]
    private void OnDeafInit(EntityUid uid, DeafComponent component, ComponentInit args)
    {
        if (_player.LocalEntity == uid)
            SetDeaf(true);
    }

    protected override void OnShutdown(Entity<DeafComponent> ent, ref ComponentShutdown args)
    {
        base.OnShutdown(ent, ref args);

        if (_player.LocalEntity == ent.Owner)
            SetDeaf(false);
    }

    [SubscribeLocalEvent]
    private void OnPlayerAttached(LocalPlayerAttachedEvent args)
    {
        SetDeaf(HasComp<DeafComponent>(args.Entity));
    }

    [SubscribeLocalEvent]
    private void OnPlayerDetached(LocalPlayerDetachedEvent args)
    {
        SetDeaf(false);
    }

    private void OnMasterVolumeChanged(float value)
    {
        _audio.SetMasterGain(_isDeaf ? 0f : value);
    }

    private void SetDeaf(bool deaf)
    {
        _isDeaf = deaf;
        _audio.SetMasterGain(deaf ? 0f : _configuration.GetCVar(CVars.AudioMasterVolume));
    }
}
