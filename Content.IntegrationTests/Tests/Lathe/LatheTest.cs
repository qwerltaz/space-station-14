#nullable enable
using System.Collections.Generic;
using Content.IntegrationTests.Fixtures;
using Content.IntegrationTests.Fixtures.Attributes;
using Content.IntegrationTests.Utility;
using Content.Server.Lathe.Components;
using Content.Server.Power.Components;
using Content.Server.Power.EntitySystems;
using Content.Shared.Lathe;
using Content.Shared.Materials;
using Content.Shared.Research.Prototypes;
using Content.Shared.Sprite;
using Content.Shared.Whitelist;
using Robust.Client.GameObjects;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Lathe;

public sealed class LatheTest : GameTest
{
    [SidedDependency(Side.Server)] private EntityWhitelistSystem _sWhitelistSystem = null!;
    [SidedDependency(Side.Server)] private SharedLatheSystem _sLatheSystem = null!;
    [SidedDependency(Side.Server)] private SharedMaterialStorageSystem _sMaterialStorage = null!;
    [SidedDependency(Side.Server)] private PowerReceiverSystem _sPowerReceiverSystem = null!;

    private static readonly string[] LatheProtos = GameDataScrounger.EntitiesWithComponent("Lathe");
    private static readonly string[] MaterialEntityProtos = GameDataScrounger.EntitiesWithComponent("PhysicalComposition");
    private static readonly string[] LatheRecipes = GameDataScrounger.PrototypesOfKind<LatheRecipePrototype>();

    private static readonly EntProtoId RandomUniformPrototype = "ClothingUniformRandomStandard";
    private static readonly ProtoId<LatheRecipePrototype> CustomUniformRecipe = "ClothingUniformCustom";
    private static readonly ProtoId<MaterialPrototype> ClothMaterial = "Cloth";

    [Test]
    public async Task UniformPrinterAppearanceUsesValidSpriteStates()
    {
        var client = Pair.Client;

        await client.WaitAssertion(() =>
        {
            var uniform = client.EntMan.Spawn(RandomUniformPrototype);
            try
            {
                var sprite = client.EntMan.GetComponent<SpriteComponent>(uniform);
                var rsi = sprite.BaseRSI;
                Assert.That(rsi, Is.Not.Null, "ClothingUniformRandomStandard did not load its procedural sprite RSI.");

                foreach (var top in Enum.GetValues<UniformTopStyle>())
                foreach (var pattern in Enum.GetValues<UniformPattern>())
                foreach (var bottom in Enum.GetValues<UniformBottomStyle>())
                {
                    var settings = new UniformPrinterSettings(
                        top,
                        pattern,
                        bottom,
                        Color.White,
                        Color.White,
                        Color.White);
                    var expectedValid = top == UniformTopStyle.None
                        ? pattern == UniformPattern.None
                        : (int)pattern <= UniformPrinterAppearance.GetTopPatternCount(top);
                    var valid = UniformPrinterAppearance.TryGetLayerStates(
                        settings,
                        out var torso,
                        out var leg,
                        out var decor,
                        out var overlay);

                    Assert.That(valid,
                        Is.EqualTo(expectedValid),
                        $"Unexpected validity for {top}/{pattern}/{bottom}.");
                    if (!valid)
                        continue;

                    Assert.That(rsi.TryGetState(torso, out _),
                        $"Uniform printer produced missing torso state '{torso}' for {top}/{pattern}/{bottom}.");
                    Assert.That(rsi.TryGetState(leg, out _),
                        $"Uniform printer produced missing leg state '{leg}' for {top}/{pattern}/{bottom}.");
                    Assert.That(rsi.TryGetState(decor, out _),
                        $"Uniform printer produced missing decor state '{decor}' for {top}/{pattern}/{bottom}.");
                    Assert.That(rsi.TryGetState(overlay, out _),
                        $"Uniform printer produced missing overlay state '{overlay}' for {top}/{pattern}/{bottom}.");
                }

                // Keep a concrete regression check for a known mapping.
                var sleeveless = new UniformPrinterSettings(
                    UniformTopStyle.Sleeveless,
                    UniformPattern.Pattern10,
                    UniformBottomStyle.LongSkirt,
                    Color.White,
                    Color.White,
                    Color.White);

                using (Assert.EnterMultipleScope())
                {
                    Assert.That(UniformPrinterAppearance.TryGetLayerStates(
                            sleeveless,
                            out var torso,
                            out var leg,
                            out var decor,
                            out var overlay),
                        Is.True);
                    Assert.That(torso, Is.EqualTo("base_torso_armless"));
                    Assert.That(leg, Is.EqualTo("base_leg_skirt_long"));
                    Assert.That(decor, Is.EqualTo("decor_torso_armless10"));
                    Assert.That(overlay, Is.EqualTo(UniformPrinterAppearance.NoLayerState));
                }
            }
            finally
            {
                client.EntMan.DeleteEntity(uniform);
            }
        });
    }

    [Test]
    public void UniformPrinterAppearanceRejectsInvalidOptionsAndColors()
    {
        var settings = new UniformPrinterSettings(
            UniformTopStyle.Bra,
            UniformPattern.Pattern6,
            UniformBottomStyle.Pants,
            Color.White,
            Color.White,
            Color.White);

        Assert.That(UniformPrinterAppearance.TryGetLayerStates(settings, out _, out _, out _, out _), Is.False);

        settings = new UniformPrinterSettings(
            UniformTopStyle.Standard,
            UniformPattern.Pattern1,
            UniformBottomStyle.Pants,
            new Color(2f, 0f, 0f),
            Color.White,
            Color.White);

        Assert.That(UniformPrinterAppearance.HasValidColors(settings), Is.False);
    }

    [Test]
    public void UniformPrinterSavedOutfitStoresSelectedSettings()
    {
        var savedOutfit = new UniformPrinterSavedOutfit();
        Assert.That(savedOutfit.GetSettings(), Is.Null);

        var settings = new UniformPrinterSettings(
            UniformTopStyle.Shirt,
            UniformPattern.Pattern3,
            UniformBottomStyle.Skirt,
            Color.Red,
            Color.Green,
            Color.Blue);

        savedOutfit.Save(settings);

        Assert.That(savedOutfit.GetSettings(), Is.EqualTo(settings));
    }

    [Test]
    [Description("Queues a custom uniform with UniformPrinterPrintMessage and verifies the printed sprite selection.")]
    public async Task UniformPrinterPrintMessageProducesRequestedUniform()
    {
        await CreateTestMap();

        const int initialCloth = 1000;
        EntityUid printer = default;
        EntityCoordinates printerCoords = default;
        var topColor = new Color(1f, 0.25f, 0.5f);
        var patternColor = new Color(0.25f, 1f, 0.5f);
        var bottomColor = new Color(0.5f, 0.25f, 1f);
        var settings = new UniformPrinterSettings(
            UniformTopStyle.Shirt,
            UniformPattern.Pattern2,
            UniformBottomStyle.Pants,
            topColor,
            patternColor,
            bottomColor);

        await Server.WaitPost(() =>
        {
            printer = SSpawnAtPosition("UniformPrinter", TestMap!.GridCoords);
            printerCoords = SComp<TransformComponent>(printer).Coordinates;

            var power = SComp<ApcPowerReceiverComponent>(printer);
            _sPowerReceiverSystem.SetNeedsPower(printer, false);
            power.Powered = true;

            _sMaterialStorage.TryChangeMaterialAmount(printer, ClothMaterial, initialCloth);
        });

        await Server.WaitAssertion(() =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(STryComp<LatheComponent>(printer, out _), Is.True);
                Assert.That(STryComp<UniformPrinterComponent>(printer, out var uniformPrinter)
                            && uniformPrinter.CustomUniformRecipe == CustomUniformRecipe,
                    Is.True);
            }

            Assert.That(_sPowerReceiverSystem.IsPowered(printer), Is.True);
            Assert.That(_sMaterialStorage.GetMaterialAmount(printer, ClothMaterial), Is.EqualTo(initialCloth));
        });

        await Server.WaitPost(() =>
        {
            var message = new UniformPrinterPrintMessage(settings) { Actor = EntityUid.Invalid };
            SEntMan.EventBus.RaiseLocalEvent(printer, message);
        });

        await Server.WaitAssertion(() =>
        {
            var lathe = SComp<LatheComponent>(printer);
            Assert.That(lathe.CurrentRecipe, Is.EqualTo(CustomUniformRecipe));
            Assert.That(lathe.Queue, Is.Empty);
            Assert.That(STryComp<LatheProducingComponent>(printer, out var producing)
                        && Equals(producing.UniformSettings, settings),
                Is.True);
        });

        await RunSeconds(5f);

        await Server.WaitAssertion(() =>
        {
            var lathe = SComp<LatheComponent>(printer);
            Assert.That(lathe.CurrentRecipe, Is.Null);
            Assert.That(lathe.Queue, Is.Empty);
            var recipe = SProtoMan.Index(CustomUniformRecipe);
            var expectedCloth = initialCloth - recipe.Materials[ClothMaterial];
            Assert.That(_sMaterialStorage.GetMaterialAmount(printer, ClothMaterial), Is.EqualTo(expectedCloth));

            EntityUid? printed = null;
            var query = SEntMan.EntityQueryEnumerator<TransformComponent, RandomSpriteComponent>();
            while (query.MoveNext(out var uid, out var transform, out _))
            {
                if (transform.Coordinates == printerCoords)
                {
                    Assert.That(printed, Is.Null, "Uniform printer produced more than one uniform.");
                    printed = uid;
                }
            }

            Assert.That(printed, Is.Not.Null, "Uniform printer did not produce a uniform.");
            var sprite = SComp<RandomSpriteComponent>(printed!.Value);
            Assert.That(sprite.Selected.Keys,
                Is.EquivalentTo(new[]
                {
                    UniformPrinterAppearance.TorsoLayer,
                    UniformPrinterAppearance.LegLayer,
                    UniformPrinterAppearance.DecorLayer,
                    UniformPrinterAppearance.OverlayLayer,
                }));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(sprite.Selected[UniformPrinterAppearance.TorsoLayer],
                    Is.EqualTo((UniformPrinterAppearance.NoLayerState, topColor)));
                Assert.That(sprite.Selected[UniformPrinterAppearance.LegLayer],
                    Is.EqualTo(("base_leg_standard", bottomColor)));
                Assert.That(sprite.Selected[UniformPrinterAppearance.DecorLayer],
                    Is.EqualTo(("base_torso_shirt", topColor)));
                Assert.That(sprite.Selected[UniformPrinterAppearance.OverlayLayer],
                    Is.EqualTo(("decor_torso_shirt2", patternColor)));
            }
        });
    }

    [Test]
    [TestCaseSource(nameof(LatheProtos))]
    [Description("Checks a lathe can accept ingredients containing the materials required for its recipes.")]
    [RunOnSide(Side.Server)]
    public async Task TestLatheRecipeIngredientsFitLathe(string latheProtoId)
    {
        var latheProto = SProtoMan.Index(latheProtoId);

        Assert.That(latheProto.TryComp<LatheComponent>(out var latheComp, SEntMan.ComponentFactory));
        Assert.That(latheProto.TryComp<MaterialStorageComponent>(out var storageComp, SEntMan.ComponentFactory));

        // Test which material-containing entities are accepted by this lathe
        var acceptedMaterials = new HashSet<ProtoId<MaterialPrototype>>();
        foreach (var materialProtoId in MaterialEntityProtos)
        {
            if (_sWhitelistSystem.IsWhitelistFail(storageComp!.Whitelist, materialProtoId))
                continue;

            Assert.That(SProtoMan.Index(materialProtoId).TryComp<PhysicalCompositionComponent>(out var compositionComponent, SEntMan.ComponentFactory));

            // Mark the lathe as accepting each material in the entity
            foreach (var (material, _) in compositionComponent!.MaterialComposition)
            {
                acceptedMaterials.Add(material);
            }
        }

        // Collect all possible recipes assigned to this lathe
        var recipes = new HashSet<ProtoId<LatheRecipePrototype>>();
        _sLatheSystem.AddRecipesFromPacks(recipes, latheComp!.StaticPacks);
        _sLatheSystem.AddRecipesFromPacks(recipes, latheComp.DynamicPacks);
        if (latheProto.TryComp<EmagLatheRecipesComponent>(out var emagRecipesComp, SEntMan.ComponentFactory))
        {
            _sLatheSystem.AddRecipesFromPacks(recipes, emagRecipesComp.EmagStaticPacks);
            _sLatheSystem.AddRecipesFromPacks(recipes, emagRecipesComp.EmagDynamicPacks);
        }

        using (Assert.EnterMultipleScope())
        {
            // Check each recipe assigned to this lathe
            foreach (var recipeId in recipes)
            {
                var recipeProto = SProtoMan.Index(recipeId);

                // Track the total material volume of the recipe
                var totalQuantity = 0;
                // Check each material called for by the recipe
                foreach (var (materialId, quantity) in recipeProto.Materials)
                {
                    Assert.That(SProtoMan.HasIndex(materialId), $"Material '{materialId}' does not exist");
                    // Make sure the material is accepted by the lathe
                    Assert.That(acceptedMaterials, Does.Contain(materialId), $"Lathe {latheProto.ID} has recipe {recipeId} but does not accept any materials containing {materialId}");
                    totalQuantity += quantity;
                }
                // Make sure the recipe doesn't call for more material than the lathe can hold
                if (storageComp!.StorageLimit != null)
                    Assert.That(totalQuantity, Is.LessThanOrEqualTo(storageComp.StorageLimit), $"Lathe {latheProto.ID} has recipe {recipeId} which calls for {totalQuantity} units of materials but can only hold {storageComp.StorageLimit}");
            }
        }
    }

    [TestCaseSource(nameof(LatheRecipes))]
    [Description($"Checks that all recipes produce either a {nameof(LatheRecipePrototype.Result)} entity or {nameof(LatheRecipePrototype.ResultReagents)}.")]
    public async Task AllLatheRecipesValidTest(string recipeProtoId)
    {
        var recipe = SProtoMan.Index<LatheRecipePrototype>(recipeProtoId);
        if (recipe.Result == null)
            Assert.That(recipe.ResultReagents, Is.Not.Null, $"Recipe '{recipe.ID}' has no result or result reagents.");
    }
}
