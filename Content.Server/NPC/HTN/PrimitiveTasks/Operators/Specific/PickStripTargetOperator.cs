using System.Threading;
using System.Threading.Tasks;
using Content.Server.NPC.Pathfinding;
using Content.Shared.Hands.Components;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Interaction;
using Content.Shared.Inventory;
using Content.Shared.Inventory.VirtualItem;
using Content.Shared.Mobs.Systems;
using Content.Shared.NPC.Systems;
using Content.Shared.Strip.Components;
using Robust.Shared.Containers;

namespace Content.Server.NPC.HTN.PrimitiveTasks.Operators.Specific;

/// <summary>
/// Picks a nearby alive, non-friendly mob that has an item in an
/// inventory slot or a hand and stores the target, slot / hand name, and a path to it
/// on the blackboard for <see cref="StripItemOperator"/> to use.
/// </summary>
public sealed partial class PickStripTargetOperator : HTNOperator
{
    [Dependency] private IEntityManager _entManager = default!;
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private PathfindingSystem _pathfinding = default!;
    [Dependency] private InventorySystem _inventory = default!;
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private SharedHandsSystem _hands = default!;
    [Dependency] private NpcFactionSystem _npcFaction = default!;
    [Dependency] private MobStateSystem _mobState = default!;

    /// <summary>
    /// Range (key) to search for nearby mobs.
    /// </summary>
    [DataField]
    public string RangeKey = "VisionRadius";

    /// <summary>
    /// Blackboard key for the mob to strip.
    /// </summary>
    [DataField]
    public string TargetKey = "StripTarget";

    /// <summary>
    /// Blackboard key for the inventory slot or hand name to strip from.
    /// </summary>
    [DataField]
    public string SlotKey = "StripSlot";

    /// <summary>
    /// Blackboard key for whether the strip target is a hand rather than an inventory slot.
    /// </summary>
    [DataField]
    public string HandKey = "StripIsHand";

    /// <summary>
    /// Blackboard key for the entity coordinates to move to.
    /// </summary>
    [DataField]
    public string TargetMoveKey = "TargetCoordinates";

    public override async Task<(bool Valid, Dictionary<string, object>? Effects)> Plan(NPCBlackboard blackboard,
        CancellationToken cancelToken)
    {
        var owner = blackboard.GetValue<EntityUid>(NPCBlackboard.Owner);

        if (!blackboard.TryGetValue<float>(RangeKey, out var range, _entManager))
            return (false, null);

        foreach (var target in _lookup.GetEntitiesInRange(owner, range, LookupFlags.Uncontained & ~LookupFlags.Sensors))
        {
            if (target == owner)
                continue;

            if (!_mobState.IsAlive(target))
                continue;

            if (!_entManager.HasComponent<StrippableComponent>(target))
                continue;

            if (_npcFaction.IsEntityFriendly(owner, target))
                continue;

            if (!TryFindStealable(target, out var slot, out var isHand))
                continue;

            var path = await _pathfinding.GetPath(owner, target, SharedInteractionSystem.InteractionRange, cancelToken);

            if (path.Result == PathResult.NoPath)
                continue;

            return (true, new Dictionary<string, object>()
            {
                { TargetKey, target },
                { SlotKey, slot },
                { HandKey, isHand },
                { TargetMoveKey, _entManager.GetComponent<TransformComponent>(target).Coordinates },
                { NPCBlackboard.PathfindKey, path },
            });
        }

        return (false, null);
    }

    /// <summary>
    /// Checks whether the target has something in a hand or inventory slot that can be stripped.
    /// Note: reachability is intentionally not checked here since the NPC may still be moving
    /// towards the target; <see cref="StripItemOperator"/> validates range when it starts the strip.
    /// </summary>
    private bool TryFindStealable(EntityUid target, out string slot, out bool isHand)
    {
        // Prefer held items first since those are the most obvious "grab".
        if (_entManager.TryGetComponent<HandsComponent>(target, out var hands))
        {
            foreach (var (handName, _) in hands.Hands)
            {
                if (!_hands.TryGetHeldItem(target, handName, out var held, true))
                    continue;

                slot = handName;
                isHand = true;
                return true;
            }
        }

        var inventoryEntities = _inventory.GetHandOrInventoryEntities(target);
        inventoryEntities = inventoryEntities.Shuffle();
        foreach (var inventoryEntity in inventoryEntities)
        {
            if (!_inventory.TryGetContainingSlot(inventoryEntity, out var slotDefinition)
                || !_inventory.TryGetSlotContainer(target, slotDefinition.Name, out var containerSlot, out _))
                continue;

            if (containerSlot.ContainedEntity is not { Valid: true } item)
                continue;

            if (_entManager.HasComponent<VirtualItemComponent>(item))
                continue;

            if (!_container.CanRemove(item, containerSlot))
                continue;

            slot = containerSlot.ID;
            isHand = false;
            return true;
        }

        slot = string.Empty;
        isHand = false;
        return false;
    }
}
