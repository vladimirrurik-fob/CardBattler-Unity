using System;
using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// At the end of the owner's own turn, deals 3 damage to a random alive
    /// enemy hero.
    /// </summary>
    public sealed class DevourerAbility : IAbility
    {
        private readonly Hero _owner;
        private readonly IHeroRegistry _registry;
        private readonly CombatService _combat;
        private readonly IRngService _rng;

        public DevourerAbility(Hero owner, AbilityDeps d)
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
                if (!e.Id.Equals(_owner.Id)) return;
                var foes = _registry.Alive(_owner.Team == Team.Player ? Team.Enemy : Team.Player);
                if (foes.Count == 0) return;
                _combat.ApplyDamage(_owner.Id, _rng.Pick(foes), 3);
            };
            bus.Subscribe(h);
        }
    }
}
