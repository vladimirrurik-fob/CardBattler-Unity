using CardBattler.Application;
using CardBattler.Core;
using NUnit.Framework;

namespace CardBattler.Tests
{
    public class EnemyAiTests
    {
        [Test]
        public void EnemyTurnAttacksRandomPlayerHero()
        {
            var f = new TestSupport.BattleFixture();
            // Player: Huntress(1), Paladin(2). Enemy: Devourer(3).
            // (Huntress first so index-0 pick avoids Paladin's Divine Shield.)
            f.Spawn(Team.Player, HeroType.Huntress, HeroType.Paladin).Spawn(Team.Enemy, HeroType.Devourer).Build();
            f.Abilities.RegisterAll();
            var ai = new EnemyAi(f.Registry, f.Rng, f.Combat, f.Turns);
            f.Rng.Ints(0); // Pick first player hero (Huntress, id1)
            ai.OnEnemyTurn(new HeroId(3));   // Devourer(id3) is active
            Assert.AreEqual(25 - 3, f.Registry.Get(new HeroId(1)).Hp); // Huntress took 3
        }

        [Test]
        public void EnemyTurnEndsTheTurnAfterAttacking()
        {
            var f = new TestSupport.BattleFixture();
            f.Spawn(Team.Player, HeroType.Paladin, HeroType.Huntress).Spawn(Team.Enemy, HeroType.Devourer).Build();
            f.Abilities.RegisterAll();
            var ai = new EnemyAi(f.Registry, f.Rng, f.Combat, f.Turns);
            f.Turns.StartNextTurn(); // hero1 (Player)
            f.Rng.Ints(0);
            // Simulate the turn advancing to the enemy and the AI acting:
            f.Turns.EndTurn();       // -> hero2 (Player)
            f.Turns.EndTurn();       // -> hero3 (Enemy, Devourer)
            ai.OnEnemyTurn(new HeroId(3));
            // After AI ends the turn, the active hero should have advanced past hero3.
            Assert.AreNotEqual(new HeroId(3), f.Turns.ActiveHero);
        }
    }
}
