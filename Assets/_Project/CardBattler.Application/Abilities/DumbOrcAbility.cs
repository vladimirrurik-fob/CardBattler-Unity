using System;
using System.Linq;
using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// 50% chance to redirect the attack to a random OTHER alive hero on the
    /// opposing team (not the declared target). Redirects only if at least one
    /// other valid target exists.
    /// </summary>
    public sealed class DumbOrcAbility : IAbility
    {
        private readonly Hero _owner;
        private readonly IRngService _rng;
        private readonly IHeroRegistry _registry;

        public DumbOrcAbility(Hero owner, AbilityDeps d)
        {
            _owner = owner;
            _rng = d.Rng;
            _registry = d.Registry;
        }

        public void Register(IEventBus bus)
        {
            Action<BeforeAttackResolvedEvent> h = e =>
            {
                if (!e.Context.Attacker.Equals(_owner.Id)) return;
                var enemyTeam = _owner.Team == Team.Player ? Team.Enemy : Team.Player;
                var others = _registry.Alive(enemyTeam)
                                      .Where(id => !id.Equals(e.Context.Target))
                                      .ToList();
                if (others.Count > 0 && _rng.Chance(0.5))
                    e.Context.RedirectedTarget = _rng.Pick(others);
            };
            bus.Subscribe(h);
        }
    }
}
