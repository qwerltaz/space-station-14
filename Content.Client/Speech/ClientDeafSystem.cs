using Content.Shared.Speech.Components;
using Content.Shared.Speech.Deafness;
using Content.Shared.Speech.EntitySystems;
using Content.Shared.StatusEffectNew;
using Robust.Client.Audio;
using Robust.Client.Player;
using Robust.Shared;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Components;
using Robust.Shared.Configuration;
using Robust.Shared.Player;

namespace Content.Client.Speech;

public sealed partial class ClientDeafSystem : DeafSystem
{
    private const float DeafVolumeMultiplier = 0.1f;
    private const float FadeDuration = 2.5f;
    private const float TinnitusVolume = 1f;
    private const string TinnitusSoundPath = "/Audio/Effects/RingtoneNotes/a.ogg";

    [Dependency] private IAudioManager _audio = default!;
    [Dependency] private AudioSystem _audioSystem = default!;
    [Dependency] private IConfigurationManager _configuration = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private StatusEffectsSystem _statusEffects = default!;

    private bool _isDeaf;
    private float _masterVolume = 1f;
    private float _currentAttenuation = 1f;
    private float _fadeStartAttenuation = 1f;
    private float _fadeTargetAttenuation = 1f;
    private float _fadeProgress;
    private Entity<AudioComponent>? _tinnitusStream;
    private bool _deafStatusNeedsUpdate;

    public override void Initialize()
    {
        base.Initialize();

        Subs.CVar(_configuration, CVars.AudioMasterVolume, OnMasterVolumeChanged, true);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_deafStatusNeedsUpdate && _player.LocalEntity is { } localEntity)
        {
            _deafStatusNeedsUpdate = false;
            UpdateDeafStatus(localEntity);
        }

        if (_fadeProgress < 1f)
        {
            _fadeProgress = MathF.Min(1f, _fadeProgress + frameTime / FadeDuration);
            _currentAttenuation = _fadeStartAttenuation *
                                  MathF.Pow(_fadeTargetAttenuation / _fadeStartAttenuation, _fadeProgress);
            ApplyMasterGain();
            UpdateTinnitusVolume();
        }
        else if (_isDeaf && MathF.Abs(_audio.BaseGain - _masterVolume * _currentAttenuation) > 0.0001f)
        {
            ApplyMasterGain();
        }
    }

    [SubscribeLocalEvent]
    private void OnStatusEffectApplied(ref StatusEffectAppliedEvent args)
    {
        MarkDeafStatusForUpdate(args.Target);
    }

    [SubscribeLocalEvent]
    private void OnStatusEffectRemoved(ref StatusEffectRemovedEvent args)
    {
        MarkDeafStatusForUpdate(args.Target);
    }

    [SubscribeLocalEvent]
    private void OnPlayerAttached(LocalPlayerAttachedEvent args)
    {
        _deafStatusNeedsUpdate = true;
    }

    [SubscribeLocalEvent]
    private void OnPlayerDetached(LocalPlayerDetachedEvent args)
    {
        _deafStatusNeedsUpdate = false;
        SetDeaf(false);
    }

    private void OnMasterVolumeChanged(float value)
    {
        _masterVolume = value;
        ApplyMasterGain();
    }

    private void SetDeaf(bool deaf)
    {
        if (_isDeaf == deaf)
            return;

        _isDeaf = deaf;
        _fadeStartAttenuation = _currentAttenuation;
        _fadeTargetAttenuation = deaf ? DeafVolumeMultiplier : 1f;
        _fadeProgress = 0f;

        if (deaf)
            StartTinnitus();
        else
            StopTinnitus();

        ApplyMasterGain();
        UpdateTinnitusVolume();
    }

    private void UpdateDeafStatus(EntityUid target)
    {
        if (_player.LocalEntity != target)
            return;

        var deaf = false;
        if (_statusEffects.TryEffectsWithComp<DeafStatusEffectComponent>(target, out var effects))
        {
            foreach (var effect in effects)
            {
                if (!effect.Comp2.Applied)
                    continue;

                deaf = true;
                break;
            }
        }

        SetDeaf(deaf);
    }

    private void MarkDeafStatusForUpdate(EntityUid target)
    {
        if (_player.LocalEntity == target)
            _deafStatusNeedsUpdate = true;
    }

    private void ApplyMasterGain()
    {
        _audio.SetMasterGain(_masterVolume * _currentAttenuation);
    }

    private void StartTinnitus()
    {
        var sound = new SoundPathSpecifier(
            TinnitusSoundPath,
            AudioParams.Default.WithLoop(true).WithVolume(TinnitusVolume).WithPitchScale(10.0f));
        _tinnitusStream = _audioSystem.PlayGlobal(sound, Filter.Local(), false);
    }

    private void StopTinnitus()
    {
        _audioSystem.Stop(_tinnitusStream);
        _tinnitusStream = null;
    }

    private void UpdateTinnitusVolume()
    {
        if (!_isDeaf || _tinnitusStream == null || _masterVolume <= 0f)
            return;

        var compensation = 10f * MathF.Log10(1f / _currentAttenuation);
        _audioSystem.SetVolume(_tinnitusStream, TinnitusVolume + compensation);
    }
}
