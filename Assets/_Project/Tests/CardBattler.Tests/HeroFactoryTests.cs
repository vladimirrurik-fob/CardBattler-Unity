using CardBattler.Application;
using CardBattler.Core;
using NUnit.Framework;

namespace CardBattler.Tests
{
    public class HeroFactoryTests
    {
        [Test]
        public void SpawnAssignsTeamStatsAndPublishesSpawnedEvent()
        {
            var reg = new HeroRegistry();
            var bus = new EventBus();
            int spawned = 0;
            bus.Subscribe<HeroSpawnedEvent>(e => spawned++);

            HeroFactory.Spawn(reg, bus, Team.Player, new[] { HeroType.Paladin }, idBase: 1);

            Assert.AreEqual(1, spawned);
            var hero = reg.Get(new HeroId(1));
            Assert.AreEqual(Team.Player, hero.Team);
            Assert.AreEqual(30, hero.MaxHp);
            Assert.AreEqual(30, hero.Hp);
            Assert.AreEqual(30, hero.Attack);
        }
    }
}
