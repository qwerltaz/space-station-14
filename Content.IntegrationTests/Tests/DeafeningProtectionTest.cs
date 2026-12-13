#nullable enable
using Content.IntegrationTests.Fixtures;
using Content.IntegrationTests.Fixtures.Attributes;
using Content.Server.Speech.EntitySystems;
using Content.Shared.Inventory;
using Content.Shared.Screech;
using Content.Shared.Speech.Deafness;
using Content.Shared.StatusEffectNew;

namespace Content.IntegrationTests.Tests;

[TestFixture]
public sealed class DeafeningProtectionTest : GameTest
{
    [SidedDependency(Side.Server)] private InventorySystem _sInventory = null!;
    [SidedDependency(Side.Server)] private StatusEffectsSystem _sStatus = null!;
    [SidedDependency(Side.Server)] private ServerDeafStatusEffectSystem _sDeafness = null!;

    public override PoolSettings PoolSettings => new() { Connected = false };

    [Test]
    public async Task HeadphonesProtectFromDeafening()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var coordinates = testMap.GridCoords;

        await server.WaitAssertion(() =>
        {
            var target = SSpawnAtPosition("MobHuman", coordinates);

            var attempt = new DeafeningAttemptEvent(target, null);
            SEntMan.EventBus.RaiseLocalEvent(target, ref attempt);

            Assert.Multiple(() =>
            {
                Assert.That(attempt.Cancelled, Is.False);
                Assert.That(_sDeafness.TryAddDeafness(target, TimeSpan.FromSeconds(10)), Is.True);
                Assert.That(_sStatus.HasEffectComp<DeafStatusEffectComponent>(target), Is.True);
            });
        });

        foreach (var slot in new[] { "head", "ears", "neck" })
        {
            await server.WaitAssertion(() =>
            {
                var target = SSpawnAtPosition("MobHuman", coordinates);
                var headphones = SSpawnAtPosition("ClothingMultipleHeadphones", coordinates);
                Assert.That(_sInventory.TryEquip(target, headphones, slot), Is.True, $"Failed to equip headphones in the {slot} slot.");

                var deafeningAttempt = new DeafeningAttemptEvent(target, null);
                SEntMan.EventBus.RaiseLocalEvent(target, ref deafeningAttempt);

                var screechAttempt = new ScreechEffectAttemptEvent(target);
                SEntMan.EventBus.RaiseLocalEvent(target, ref screechAttempt);

                Assert.Multiple(() =>
                {
                    Assert.That(deafeningAttempt.Cancelled, Is.True, $"DeafeningAttemptEvent was not cancelled by headphones in the {slot} slot.");
                    Assert.That(screechAttempt.Cancelled, Is.True, $"ScreechEffectAttemptEvent was not cancelled by headphones in the {slot} slot.");
                    Assert.That(_sDeafness.TryAddDeafness(target, TimeSpan.FromSeconds(10)), Is.False, $"Target was deafened despite headphones in the {slot} slot.");
                    Assert.That(_sStatus.HasEffectComp<DeafStatusEffectComponent>(target), Is.False, $"Target has the deaf status effect despite headphones in the {slot} slot.");
                });
            });
        }
    }

    [Test]
    public async Task CyborgsCannotBeDeafened()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var coordinates = testMap.GridCoords;

        await server.WaitAssertion(() =>
        {
            var borg = SSpawnAtPosition("BorgChassisSelectable", coordinates);

            Assert.Multiple(() =>
            {
                Assert.That(_sDeafness.TryAddDeafness(borg, TimeSpan.FromSeconds(10)), Is.False, "Cyborg was deafened.");
                Assert.That(_sStatus.HasEffectComp<DeafStatusEffectComponent>(borg), Is.False, "Cyborg has the deaf status effect.");
            });
        });
    }
}
