using CardBattler.Core;

namespace CardBattler.Application
{
    /// <summary>
    /// Single choke point for all HP mutation (Information Expert).
    /// Abilities and AI never touch Hero.Hp directly; they route through here
    /// so every change publishes the right events and respects interceptors.
    /// </summary>
    public sealed class CombatService
    {
        private readonly IEventBus _bus;
        private readonly IHeroRegistry _registry;

        public CombatService(IEventBus bus, IHeroRegistry registry)
        {
            _bus = bus;
            _registry = registry;
        }

        public int ApplyDamage(HeroId source, HeroId target, int amount)
        {
            var dctx = new DamageContext { Source = source, Target = target, Amount = amount };
            _bus.Publish(new BeforeDamageResolvedEvent { Context = dctx });
            if (dctx.Negated) return 0;

            var hero = _registry.Get(target);
            int dealt = System.Math.Min(dctx.Amount, hero.Hp);
            hero.Hp -= dealt;
            _bus.Publish(new DamageTakenEvent { Target = target, Amount = dealt, NewHp = hero.Hp });
            if (!hero.IsAlive) _bus.Publish(new HeroDiedEvent { Id = target });
            return dealt;
        }

        public void Heal(HeroId target, int amount)
        {
            var hero = _registry.Get(target);
            int healed = System.Math.Min(amount, hero.MaxHp - hero.Hp);
            if (healed <= 0) return;
            hero.Hp += healed;
            _bus.Publish(new HeroHealedEvent { Target = target, Amount = healed, NewHp = hero.Hp });
        }

        public void ResolveAttack(HeroId attackerId, HeroId targetId)
        {
            var attacker = _registry.Get(attackerId);
            var actx = new AttackContext { Attacker = attackerId, Target = targetId, Damage = attacker.Attack };
            _bus.Publish(new BeforeAttackResolvedEvent { Context = actx });

            HeroId resolvedTarget = actx.RedirectedTarget ?? actx.Target;
            _bus.Publish(new AttackDeclaredEvent { Attacker = attackerId, Target = resolvedTarget });

            int dealt = ApplyDamage(attackerId, resolvedTarget, actx.Damage);
            _bus.Publish(new AttackLandedEvent { Attacker = attackerId, Target = resolvedTarget, DamageDealt = dealt });

            if (!actx.SuppressCounter)
            {
                var target = _registry.Get(resolvedTarget);
                if (target.IsAlive)
                    ApplyDamage(resolvedTarget, attackerId, target.Attack);
            }
        }
    }
}
