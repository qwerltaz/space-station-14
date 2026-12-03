using Content.Shared.Research.Prototypes;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared.Lathe;

[Serializable, NetSerializable]
public sealed class LatheUpdateState(
    List<ProtoId<LatheRecipePrototype>> recipes,
    LatheRecipeBatch[] queue,
    ProtoId<LatheRecipePrototype>? currentlyProducing = null,
    UniformPrinterSettings?[]? savedUniformOutfits = null)
    : BoundUserInterfaceState
{
    public List<ProtoId<LatheRecipePrototype>> Recipes = recipes;

    public LatheRecipeBatch[] Queue = queue;

    public ProtoId<LatheRecipePrototype>? CurrentlyProducing = currentlyProducing;

    public UniformPrinterSettings?[]? SavedUniformOutfits = savedUniformOutfits;
}

/// <summary>
///     Sent to the server to sync material storage and the recipe queue.
/// </summary>
[Serializable, NetSerializable]
public sealed class LatheSyncRequestMessage : BoundUserInterfaceMessage
{

}

/// <summary>
///     Sent to the server when a client queues a new recipe.
/// </summary>
[Serializable, NetSerializable]
public sealed class LatheQueueRecipeMessage : BoundUserInterfaceMessage
{
    public readonly string ID;
    public readonly int Quantity;
    public LatheQueueRecipeMessage(string id, int quantity)
    {
        ID = id;
        Quantity = quantity;
    }
}

[Serializable, NetSerializable]
public sealed class UniformPrinterSettings(
    UniformTopStyle topStyle,
    UniformPattern topPattern,
    UniformBottomStyle bottomStyle,
    Color topColor,
    Color topPatternColor,
    Color bottomColor)
    : IEquatable<UniformPrinterSettings>
{
    public readonly UniformTopStyle TopStyle = topStyle;
    public readonly UniformPattern TopPattern = topPattern;
    public readonly UniformBottomStyle BottomStyle = bottomStyle;
    public readonly Color TopColor = topColor;
    public readonly Color TopPatternColor = topPatternColor;
    public readonly Color BottomColor = bottomColor;

    public bool Equals(UniformPrinterSettings? other)
    {
        return other is not null &&
               TopStyle == other.TopStyle &&
               TopPattern == other.TopPattern &&
               BottomStyle == other.BottomStyle &&
               TopColor.Equals(other.TopColor) &&
               TopPatternColor.Equals(other.TopPatternColor) &&
               BottomColor.Equals(other.BottomColor);
    }

    public override bool Equals(object? obj)
    {
        return obj is UniformPrinterSettings other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(TopStyle, TopPattern, BottomStyle, TopColor, TopPatternColor, BottomColor);
    }
}

[Serializable, NetSerializable]
public enum UniformTopStyle : byte
{
    None,
    Sleeveless,
    Standard,
    Bra,
    Shirt,
}

[Serializable, NetSerializable]
public enum UniformBottomStyle : byte
{
    Pants,
    Shorts,
    Skirt,
    LongSkirt,
}

[Serializable, NetSerializable]
public enum UniformPattern : byte
{
    None,
    Pattern1,
    Pattern2,
    Pattern3,
    Pattern4,
    Pattern5,
    Pattern6,
    Pattern7,
    Pattern8,
    Pattern9,
    Pattern10,
}

[Serializable, NetSerializable]
public sealed class UniformPrinterPrintMessage(UniformPrinterSettings settings) : BoundUserInterfaceMessage
{
    public UniformPrinterSettings Settings = settings;
}

[Serializable, NetSerializable]
public sealed class UniformPrinterSaveOutfitMessage(int slot, UniformPrinterSettings settings) : BoundUserInterfaceMessage
{
    public int Slot = slot;
    public UniformPrinterSettings Settings = settings;
}

/// <summary>
///     Sent to the server to remove a batch from the queue.
/// </summary>
[Serializable, NetSerializable]
public sealed class LatheDeleteRequestMessage(int index) : BoundUserInterfaceMessage
{
    public int Index = index;
}

/// <summary>
///     Sent to the server to move the position of a batch in the queue.
/// </summary>
[Serializable, NetSerializable]
public sealed class LatheMoveRequestMessage(int index, int change) : BoundUserInterfaceMessage
{
    public int Index = index;
    public int Change = change;
}

/// <summary>
///     Sent to the server to stop producing the current item.
/// </summary>
[Serializable, NetSerializable]
public sealed class LatheAbortFabricationMessage() : BoundUserInterfaceMessage
{
}

[NetSerializable, Serializable]
public enum LatheUiKey
{
    Key,
}
