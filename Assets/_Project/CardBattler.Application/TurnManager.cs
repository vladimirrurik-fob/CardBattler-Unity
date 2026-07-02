using CardBattler.Core;

namespace CardBattler.Application
{
    /// <summary>
    /// Drives the ordered turn loop. On StartNextTurn it advances the cursor over
    /// dead and frozen heroes (a frozen alive hero publishes TurnSkipped +
    /// StatusCleared(Frozen), clears the flag, and does NOT take a turn), then
    /// publishes TurnStarted for the next eligible hero. When a team has no alive
    /// heroes it publishes BattleEnded and stops.
    /// </summary>
    public sealed class TurnManager
    {
        private readonly IEventBus _bus;
        private readonly IHeroRegistry _registry;
        private int _cursor = -1;

        public TurnManager(IEventBus bus, IHeroRegistry registry)
        {
            _bus = bus;
            _registry = registry;
        }

        public HeroId? ActiveHero { get; private set; }

        public void StartNextTurn()
        {
            var order = _registry.All;
            Team? winner = CheckWinner();
            if (winner.HasValue)
            {
                _bus.Publish(new BattleEndedEvent { Winner = winner.Value });
                ActiveHero = null;
                return;
            }

            // Walk the whole order at most once per call; frozen/dead are skipped.
            for (int i = 0; i < order.Count; i++)
            {
                _cursor = (_cursor + 1) % order.Count;
                var id = order[_cursor];
                var hero = _registry.Get(id);
                if (!hero.IsAlive) continue;

                if (hero.Status.Frozen)
                {
                    hero.Status.Frozen = false;
                    _bus.Publish(new TurnSkippedEvent { Id = id, Reason = "Frozen" });
                    _bus.Publish(new StatusClearedEvent { Id = id, Kind = StatusKind.Frozen });
                    continue;   // frozen hero's turn is forfeit; keep advancing
                }

                ActiveHero = id;
                _bus.Publish(new TurnStartedEvent { Id = id });
                return;
            }

            // If we fell through (everyone dead/frozen in one pass), re-check winner.
            winner = CheckWinner();
            if (winner.HasValue)
            {
                _bus.Publish(new BattleEndedEvent { Winner = winner.Value });
                ActiveHero = null;
            }
        }

        public void EndTurn()
        {
            if (ActiveHero.HasValue)
                _bus.Publish(new TurnEndedEvent { Id = ActiveHero.Value });
            StartNextTurn();
        }

        private Team? CheckWinner()
        {
            bool playerAlive = _registry.Alive(Team.Player).Count > 0;
            bool enemyAlive = _registry.Alive(Team.Enemy).Count > 0;
            if (!playerAlive) return Team.Enemy;
            if (!enemyAlive) return Team.Player;
            return null;
        }
    }
}
