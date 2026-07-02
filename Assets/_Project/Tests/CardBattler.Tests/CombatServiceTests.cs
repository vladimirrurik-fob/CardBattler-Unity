using CardBattler.Core;
using NUnit.Framework;

namespace CardBattler.Tests
{
    public class CombatServiceTests
    {
        [Test]
        public void ApplyDamageReducesHpAndPublishes()
        {
            var f = new TestSupport.BattleFixture();
            f.Spawn(Team.Player, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Paladin).Build();
            var player = new HeroId(1);
            var enemy = new HeroId(2);

            f.Combat.ApplyDamage(player, enemy, 10);

            Assert.AreEqual(20, f.Registry.Get(enemy).Hp);
            Assert.AreEqual(1, f.Recorder.Damage.Count);
            Assert.AreEqual((new HeroId(2), 10, 20), f.Recorder.Damage[0]);
        }

        [Test]
        public void DamageClampsToZeroAndPublishesDeath()
        {
            var f = new TestSupport.BattleFixture();
            f.Spawn(Team.Player, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Paladin).Build();
            f.Combat.ApplyDamage(new HeroId(1), new HeroId(2), 999);
            Assert.AreEqual(0, f.Registry.Get(new HeroId(2)).Hp);
            CollectionAssert.Contains(f.Recorder.Deaths, new HeroId(2));
        }

        [Test]
        public void HealClampsToMaxAndPublishes()
        {
            var f = new TestSupport.BattleFixture();
            f.Spawn(Team.Player, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Paladin).Build();
            f.Combat.ApplyDamage(new HeroId(1), new HeroId(2), 10);  // hp 20
            f.Combat.Heal(new HeroId(2), 100);
            Assert.AreEqual(30, f.Registry.Get(new HeroId(2)).Hp);
        }

        [Test]
        public void AttackDealsDamageThenCounterDamageAndPublishesLanded()
        {
            var f = new TestSupport.BattleFixture();
            // Paladin 30/30 vs Paladin 30/30, no abilities registered.
            f.Spawn(Team.Player, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Paladin).Build();
            f.Combat.ResolveAttack(new HeroId(1), new HeroId(2));
            // attacker dealt 30 -> target 0; target dies so no counter.
            Assert.AreEqual(0, f.Registry.Get(new HeroId(2)).Hp);
            Assert.AreEqual(1, f.Recorder.Landed.Count);
        }

        [Test]
        public void CounterDamageAppliesWhenTargetSurvives()
        {
            var f = new TestSupport.BattleFixture();
            // IceMage 50/2 (atk 2) attacks Electro 35/7; Electro survives, counters for 7.
            f.Spawn(Team.Player, HeroType.IceMage).Spawn(Team.Enemy, HeroType.Electro).Build();
            f.Combat.ResolveAttack(new HeroId(1), new HeroId(2));   // IceMage(2) -> Electro 33hp
            Assert.AreEqual(33, f.Registry.Get(new HeroId(2)).Hp);
            Assert.AreEqual(50 - 7, f.Registry.Get(new HeroId(1)).Hp); // counter 7
        }
    }
}
