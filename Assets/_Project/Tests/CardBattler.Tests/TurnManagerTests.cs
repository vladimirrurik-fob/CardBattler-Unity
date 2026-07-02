using CardBattler.Core;
using NUnit.Framework;

namespace CardBattler.Tests
{
    public class TurnManagerTests
    {
        [Test]
        public void StartNextTurnPublishesForFirstAliveHero()
        {
            var f = new TestSupport.BattleFixture();
            f.Spawn(Team.Player, HeroType.Paladin, HeroType.Huntress)
             .Spawn(Team.Enemy, HeroType.Devourer).Build();
            f.Turns.StartNextTurn();
            Assert.AreEqual(new HeroId(1), f.Recorder.Turns[0]);
        }

        [Test]
        public void EndTurnAdvancesToNextAliveHero()
        {
            var f = new TestSupport.BattleFixture();
            f.Spawn(Team.Player, HeroType.Paladin, HeroType.Huntress)
             .Spawn(Team.Enemy, HeroType.Devourer).Build();
            f.Turns.StartNextTurn();   // hero1
            f.Turns.EndTurn();
            Assert.AreEqual(new HeroId(2), f.Recorder.Turns[1]); // order: 1(P),2(P),3(E)
        }

        [Test]
        public void FrozenHeroSkipsItsTurn()
        {
            var f = new TestSupport.BattleFixture();
            // Spawn an enemy too so CheckWinner does not end the battle immediately.
            f.Spawn(Team.Player, HeroType.Paladin, HeroType.Huntress)
             .Spawn(Team.Enemy, HeroType.Devourer).Build();
            f.Registry.Get(new HeroId(1)).Status.Frozen = true;
            f.Turns.StartNextTurn();
            // hero1 frozen -> skip, then hero2 takes the turn
            Assert.IsTrue(f.Recorder.Turns.Contains(new HeroId(2)));
            Assert.IsFalse(f.Registry.Get(new HeroId(1)).Status.Frozen); // cleared
            // a TurnSkipped + StatusCleared(Frozen) were published for hero1
            Assert.AreEqual(1, f.Recorder.TurnSkipped.Count);
            Assert.AreEqual(new HeroId(1), f.Recorder.TurnSkipped[0].Id);
        }

        [Test]
        public void BattleEndsWhenTeamWiped()
        {
            var f = new TestSupport.BattleFixture();
            f.Spawn(Team.Player, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Devourer).Build();
            // kill both teams; next StartNextTurn must publish BattleEnded.
            f.Registry.Get(new HeroId(1)).Hp = 0;
            f.Registry.Get(new HeroId(2)).Hp = 0;
            f.Turns.StartNextTurn();
            Assert.IsNotEmpty(f.Recorder.BattleEnded);
        }
    }
}
