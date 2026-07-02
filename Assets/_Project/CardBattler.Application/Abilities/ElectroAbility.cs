using System;
using System.Linq;
using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// When the owner takes damage, retaliates 1 to every OTHER alive hero
    /// (both teams). Retaliation routes through CombatService.ApplyDamage, so it
    /// is recursive on the bus (can trigger more retaliation / shields) but is
    /// bounded by HP decreasing; the EventBus snapshots handlers so re-entrant
    /// publish is safe.
    /// </summary>
    public sealed class ElectroAbility : IAbility
    {
        private readonly Hero _owner;
        private readonly IHeroRegistry _registry;
        private readonly CombatService _combat;

        public ElectroAbility(Hero owner, AbilityDeps d)
        {
            _owner = owner;
            _registry = d.Registry;
            _combat = d.Combat;
        }

        public void Register(IEventBus bus)
        {
            Action<DamageTakenEvent> h = e =>
            {
                if (!e.Target.Equals(_owner.Id)) return;
                foreach (var id in _registry.All
                             .Where(i => !i.Equals(_owner.Id) && _registry.Get(i).IsAlive)
                             .ToList())
                {
                    _combat.ApplyDamage(_owner.Id, id, 1);
                }
            };
            bus.Subscribe(h);
        }
    }
}
