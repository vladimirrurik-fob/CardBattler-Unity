using CardBattler.Core;

namespace CardBattler.Application
{
    /// <summary>
    /// On an Enemy hero's turn, auto-attacks a random alive Player hero, then
    /// ends the turn. Invoked by the presentation layer / a controller when a
    /// TurnStarted fires for an Enemy hero.
    /// </summary>
    public sealed class EnemyAi
    {
        private readonly IHeroRegistry _registry;
        private readonly IRngService _rng;
        private readonly CombatService _combat;
        private readonly TurnManager _turns;

        public EnemyAi(IHeroRegistry registry, IRngService rng, CombatService combat, TurnManager turns)
        {
            _registry = registry;
            _rng = rng;
            _combat = combat;
            _turns = turns;
        }

        public void OnEnemyTurn(HeroId activeEnemy)
        {
            var targets = _registry.Alive(Team.Player);
            if (targets.Count == 0) return;
            var target = _rng.Pick(targets);
            _combat.ResolveAttack(activeEnemy, target);
            _turns.EndTurn();
        }
    }
}
