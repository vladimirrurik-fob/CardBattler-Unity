using System;
using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// When the owner lands an attack, the surviving target becomes Frozen
    /// (skips its next turn).
    /// </summary>
    public sealed class IceMageAbility : IAbility
    {
        private readonly Hero _owner;
        private readonly IHeroRegistry _registry;

        public IceMageAbility(Hero owner, AbilityDeps d)
        {
            _owner = owner;
            _registry = d.Registry;
        }

        public void Register(IEventBus bus)
        {
            Action<AttackLandedEvent> h = e =>
            {
                if (!e.Attacker.Equals(_owner.Id)) return;
                var target = _registry.Get(e.Target);
                if (!target.IsAlive) return;
                target.Status.Frozen = true;
                bus.Publish(new StatusAppliedEvent { Id = e.Target, Kind = StatusKind.Frozen });
            };
            bus.Subscribe(h);
        }
    }
}
