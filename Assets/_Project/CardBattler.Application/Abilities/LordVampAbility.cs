using System;
using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// 50% chance to lifesteal: when the owner lands an attack dealing damage,
    /// heal the owner by the damage dealt.
    /// </summary>
    public sealed class LordVampAbility : IAbility
    {
        private readonly Hero _owner;
        private readonly IRngService _rng;
        private readonly CombatService _combat;

        public LordVampAbility(Hero owner, AbilityDeps d)
        {
            _owner = owner;
            _rng = d.Rng;
            _combat = d.Combat;
        }

        public void Register(IEventBus bus)
        {
            Action<AttackLandedEvent> h = e =>
            {
                if (!e.Attacker.Equals(_owner.Id) || e.DamageDealt <= 0) return;
                if (_rng.Chance(0.5))
                    _combat.Heal(_owner.Id, e.DamageDealt);
            };
            bus.Subscribe(h);
        }
    }
}
