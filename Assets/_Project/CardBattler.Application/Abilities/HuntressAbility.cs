using System;
using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// Suppresses counter-damage when the owner attacks (the target never hits back).
    /// </summary>
    public sealed class HuntressAbility : IAbility
    {
        private readonly Hero _owner;

        public HuntressAbility(Hero owner, AbilityDeps d)
        {
            _owner = owner;
        }

        public void Register(IEventBus bus)
        {
            Action<BeforeAttackResolvedEvent> h = e =>
            {
                if (e.Context.Attacker.Equals(_owner.Id))
                    e.Context.SuppressCounter = true;
            };
            bus.Subscribe(h);
        }
    }
}
