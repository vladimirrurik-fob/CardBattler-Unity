using System;
using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// Divine Shield: on spawn, gains a shield that negates the next incoming
    /// damage event targeting the owner, then is consumed.
    /// </summary>
    public sealed class PaladinAbility : IAbility
    {
        private readonly Hero _owner;

        public PaladinAbility(Hero owner, AbilityDeps d)
        {
            _owner = owner;
        }

        public void Register(IEventBus bus)
        {
            _owner.Status.DivineShield = true;
            bus.Publish(new StatusAppliedEvent { Id = _owner.Id, Kind = StatusKind.Shield });

            Action<BeforeDamageResolvedEvent> h = e =>
            {
                if (e.Context.Target.Equals(_owner.Id) && _owner.Status.DivineShield)
                {
                    e.Context.Negated = true;
                    _owner.Status.DivineShield = false;
                    bus.Publish(new StatusClearedEvent { Id = _owner.Id, Kind = StatusKind.Shield });
                }
            };
            bus.Subscribe(h);
        }
    }
}
