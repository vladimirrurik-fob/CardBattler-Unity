using CardBattler.Core;
using NUnit.Framework;

namespace CardBattler.Tests
{
    public class AbilityTests
    {
        private TestSupport.BattleFixture F() => new TestSupport.BattleFixture();

        [Test]
        public void PaladinDivineShieldNegatesFirstHitThenBreaks()
        {
            var f = F();
            f.Spawn(Team.Player, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Devourer).Build();
            f.Abilities.RegisterAll();
            var p = new HeroId(1);
            // Devourer(3 atk) hits Paladin(30, shield): negated.
            f.Combat.ApplyDamage(new HeroId(2), p, 3);
            Assert.AreEqual(30, f.Registry.Get(p).Hp);              // no damage
            Assert.IsFalse(f.Registry.Get(p).Status.DivineShield);  // shield consumed
            // Second hit lands.
            f.Combat.ApplyDamage(new HeroId(2), p, 3);
            Assert.AreEqual(27, f.Registry.Get(p).Hp);
        }

        [Test]
        public void HuntressSuppressesCounterDamage()
        {
            var f = F();
            // Huntress(25/10) attacks Electro(35/7). No counter (but Electro retaliation still applies).
            f.Spawn(Team.Player, HeroType.Huntress).Spawn(Team.Enemy, HeroType.Electro).Build();
            f.Abilities.RegisterAll();
            f.Combat.ResolveAttack(new HeroId(1), new HeroId(2));
            // Huntress took no COUNTER damage from the attack resolution, but Electro's
            // retaliation (1 to every other hero) still hit Huntress.
            Assert.AreEqual(25 - 1, f.Registry.Get(new HeroId(1)).Hp);   // only retaliation 1
            Assert.AreEqual(35 - 10, f.Registry.Get(new HeroId(2)).Hp);  // 35-10
        }

        [Test]
        public void DumbOrc50PercentRedirectsToOtherTarget()
        {
            var f = F();
            // Player: Orc(1). Enemy: Electro(2), Huntress(3).
            // Orc attacks declared target Electro(2); with 50% redirect it lands on the OTHER
            // enemy (Huntress(3)) instead.
            f.Spawn(Team.Player, HeroType.DumbOrc).Spawn(Team.Enemy, HeroType.Electro, HeroType.Huntress).Build();
            f.Abilities.RegisterAll();
            f.Rng.Chances(true);   // 50% -> redirect
            f.Rng.Ints(0);         // Pick index 0 of "others" = [Huntress(3)] -> id3
            f.Combat.ResolveAttack(new HeroId(1), new HeroId(2)); // Orc attacks Electro(2)
            // Redirected to Huntress(3); Electro(2) untouched.
            Assert.AreEqual(25 - 8, f.Registry.Get(new HeroId(3)).Hp); // Huntress took the 8
            Assert.AreEqual(35, f.Registry.Get(new HeroId(2)).Hp);     // Electro untouched
        }

        [Test]
        public void IceMageFreezesTargetOnAttack()
        {
            var f = F();
            f.Spawn(Team.Player, HeroType.IceMage).Spawn(Team.Enemy, HeroType.Electro).Build();
            f.Abilities.RegisterAll();
            f.Combat.ResolveAttack(new HeroId(1), new HeroId(2));
            Assert.IsTrue(f.Registry.Get(new HeroId(2)).Status.Frozen);
        }

        [Test]
        public void LordVampHealsByDamageDealtOn50Percent()
        {
            var f = F();
            // Vamp(22/6) attacks DumbOrc(32/8). Set DumbOrc HP to 6 so Vamp kills it (no counter),
            // isolating the lifesteal. Vamp lifesteals the 6 dealt.
            f.Spawn(Team.Player, HeroType.LordVamp).Spawn(Team.Enemy, HeroType.DumbOrc).Build();
            f.Abilities.RegisterAll();
            f.Registry.Get(new HeroId(1)).Hp = 10;            // Vamp at 10
            f.Registry.Get(new HeroId(2)).Hp = 6;             // DumbOrc at 6 -> will die, no counter
            f.Rng.Chances(true);                               // 50% lifesteal
            f.Combat.ResolveAttack(new HeroId(1), new HeroId(2)); // dealt 6 (kill)
            Assert.AreEqual(10 + 6, f.Registry.Get(new HeroId(1)).Hp); // healed by damage dealt
        }

        [Test]
        public void ElectroRetaliatesOneToEveryoneWhenHit()
        {
            var f = F();
            // Player Huntress(1), Paladin(2). Enemy Electro(3). Huntress hits Electro -> all others take 1.
            f.Spawn(Team.Player, HeroType.Huntress, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Electro).Build();
            f.Abilities.RegisterAll();
            f.Combat.ApplyDamage(new HeroId(1), new HeroId(3), 5); // Huntress(1) hits Electro(3)
            Assert.AreEqual(35 - 5, f.Registry.Get(new HeroId(3)).Hp); // Electro 30
            // Electro retaliates 1 to everyone else alive (Huntress(1), Paladin(2)):
            Assert.AreEqual(25 - 1, f.Registry.Get(new HeroId(1)).Hp); // Huntress took 1
            // Paladin(2) has Divine Shield -> the 1 retaliation is negated, shield consumed.
            Assert.AreEqual(30, f.Registry.Get(new HeroId(2)).Hp);     // hp unchanged (negated)
            Assert.IsFalse(f.Registry.Get(new HeroId(2)).Status.DivineShield); // shield consumed
        }

        [Test]
        public void DevourerDeals3ToRandomEnemyOnEndOfOwnTurn()
        {
            var f = F();
            // Devourer(1) on Enemy; Player has Paladin(2), Huntress(3).
            f.Spawn(Team.Enemy, HeroType.Devourer).Spawn(Team.Player, HeroType.Paladin, HeroType.Huntress).Build();
            f.Abilities.RegisterAll();
            f.Rng.Ints(1); // Pick index 1 of Player alive [Paladin(2), Huntress(3)] -> Huntress(id3)
            f.Bus.Publish(new TurnEndedEvent { Id = new HeroId(1) }); // Devourer's turn ended
            Assert.AreEqual(25 - 3, f.Registry.Get(new HeroId(3)).Hp); // Huntress took 3
            Assert.AreEqual(30, f.Registry.Get(new HeroId(2)).Hp);     // Paladin untouched
        }

        [Test]
        public void MeditatorHealsRandomPlayerAlly1AtEndOfPlayerTurn()
        {
            var f = F();
            // Meditator(1) + hurt Paladin(2) on Player; Devourer(3) Enemy.
            f.Spawn(Team.Player, HeroType.Meditator, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Devourer).Build();
            f.Abilities.RegisterAll();
            f.Registry.Get(new HeroId(2)).Hp = 10;        // Paladin at 10
            f.Registry.Get(new HeroId(1)).Hp = 20;        // Meditator at 20 (full is 25)
            // Player alive = [Meditator(1), Paladin(2)]; FakeRng.Ints(1) -> index 1 -> Paladin(2)
            f.Rng.Ints(1);
            f.Bus.Publish(new TurnEndedEvent { Id = new HeroId(1) }); // Meditator's (Player) turn ended
            Assert.AreEqual(11, f.Registry.Get(new HeroId(2)).Hp);    // Paladin healed 1
            Assert.AreEqual(20, f.Registry.Get(new HeroId(1)).Hp);    // Meditator untouched
        }

        [Test]
        public void MeditatorDoesNotFireOnEnemyTurnEnd()
        {
            var f = F();
            f.Spawn(Team.Player, HeroType.Meditator, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Devourer).Build();
            f.Abilities.RegisterAll();
            f.Registry.Get(new HeroId(2)).Hp = 10;
            f.Bus.Publish(new TurnEndedEvent { Id = new HeroId(3) }); // Devourer (Enemy) turn ended
            Assert.AreEqual(10, f.Registry.Get(new HeroId(2)).Hp);    // no heal
        }
    }
}
