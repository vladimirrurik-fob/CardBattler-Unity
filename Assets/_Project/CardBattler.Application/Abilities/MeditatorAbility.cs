using System;
using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// At the end of any Player-team hero's turn, heals a random alive Player
    /// ally (including possibly the ended hero itself) by 1.
    /// </summary>
    public sealed class MeditatorAbility : IAbility
    {
        private readonly Hero _owner;
        private readonly IHeroRegistry _registry;
        private readonly CombatService _combat;
        private readonly IRngService _rng;

        public MeditatorAbility(Hero owner, AbilityDeps d)
        {
            _owner = owner;
            _registry = d.Registry;
            _combat = d.Combat;
            _rng = d.Rng;
        }

        public void Register(IEventBus bus)
        {
            Action<TurnEndedEvent> h = e =>
            {
                // Fires at the end of any Player-team hero's turn.
                var ended = _registry.Get(e.Id);
                if (ended.Team != Team.Player) return;
                var allies = _registry.Alive(Team.Player);
                if (allies.Count == 0) return;
                _combat.Heal(_rng.Pick(allies), 1);
            };
            bus.Subscribe(h);
        }
    }
}
