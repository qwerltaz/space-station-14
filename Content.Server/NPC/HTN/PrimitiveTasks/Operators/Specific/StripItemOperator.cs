using Content.Shared.DoAfter;
using Content.Shared.Interaction;
using Content.Shared.Strip;

namespace Content.Server.NPC.HTN.PrimitiveTasks.Operators.Specific;

/// <summary>
/// Starts a strip DoAfter to take an item from the target's hand or inventory slot,
/// then tracks the DoAfter until it finishes or is cancelled. Mirrors the DoAfter
/// tracking pattern used by <see cref="Interactions.InteractWithOperator"/>.
/// </summary>
public sealed partial class StripItemOperator : HTNOperator
{
    [Dependency] private IEntityManager _entManager = default!;
    [Dependency] private SharedDoAfterSystem _doAfterSystem = default!;
    [Dependency] private SharedInteractionSystem _interactionSystem = default!;
    [Dependency] private SharedStrippableSystem _strippableSystem = default!;

    /// <summary>
    /// Blackboard key containing the mob to strip.
    /// </summary>
    [DataField]
    public string TargetKey = "StripTarget";

    /// <summary>
    /// Blackboard key containing the inventory slot or hand name to strip from.
    /// </summary>
    [DataField]
    public string SlotKey = "StripSlot";

    /// <summary>
    /// Blackboard key (bool) for whether the strip target is a hand rather than an inventory slot.
    /// </summary>
    [DataField]
    public string HandKey = "StripIsHand";

    private string CurrentDoAfter = "CurrentStripDoAfter";

    // Ensure that CurrentDoAfter doesn't exist as we enter this operator,
    // the code currently relies on the result of a TryGetValue.
    public override void Startup(NPCBlackboard blackboard)
    {
        blackboard.Remove<ushort>(CurrentDoAfter);
    }

    public override void TaskShutdown(NPCBlackboard blackboard, HTNOperatorStatus status)
    {
        blackboard.Remove<ushort>(CurrentDoAfter);
    }

    public override HTNOperatorStatus Update(NPCBlackboard blackboard, float frameTime)
    {
        var owner = blackboard.GetValue<EntityUid>(NPCBlackboard.Owner);

        // Handle an ongoing strip DoAfter.
        if (blackboard.TryGetValue<ushort>(CurrentDoAfter, out var doAfterId, _entManager))
        {
            var status = _doAfterSystem.GetStatus(owner, doAfterId, null);
            return status switch
            {
                DoAfterStatus.Running => HTNOperatorStatus.Continuing,
                DoAfterStatus.Finished => HTNOperatorStatus.Finished,
                _ => HTNOperatorStatus.Failed
            };
        }

        if (!blackboard.TryGetValue<EntityUid>(TargetKey, out var target, _entManager) ||
            !blackboard.TryGetValue<string>(SlotKey, out var slot, _entManager) ||
            !blackboard.TryGetValue<bool>(HandKey, out var isHand, _entManager))
        {
            return HTNOperatorStatus.Failed;
        }

        if (_entManager.Deleted(target) ||
            !_entManager.TryGetComponent<TransformComponent>(target, out var targetXform) ||
            !_interactionSystem.InRangeUnobstructed(owner, target, SharedInteractionSystem.InteractionRange))
        {
            return HTNOperatorStatus.Failed;
        }

        // Store the DoAfter's next id before starting so we can detect the started DoAfter.
        ushort nextId = 0;

        if (_entManager.TryGetComponent<DoAfterComponent>(owner, out var doAfterComp))
            nextId = doAfterComp.NextId;

        if (!_strippableSystem.TryStartStripRemove(owner, target, slot, isHand))
            return HTNOperatorStatus.Failed;

        if (doAfterComp != null)
        {
            blackboard.SetValue(CurrentDoAfter, nextId);
            return HTNOperatorStatus.Continuing;
        }

        return HTNOperatorStatus.Failed;
    }
}
