using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    /// <summary>
    /// Creates and registers the matching ability for every spawned hero.
    /// Polymorphism (one IAbility interface, many impls) + Low Coupling
    /// (each ability knows only its owner + bus + abstractions).
    /// </summary>
    public sealed class AbilitySystem
    {
        private readonly IEventBus _bus;
        private readonly IHeroRegistry _registry;
        private readonly AbilityDeps _deps;

        public AbilitySystem(IEventBus bus, IHeroRegistry registry, CombatService combat, IRngService rng)
        {
            _bus = bus;
            _registry = registry;
            _deps = new AbilityDeps(combat, rng, registry);
        }

        public void RegisterAll()
        {
            foreach (var id in _registry.All)
            {
                var hero = _registry.Get(id);
                var ability = Create(hero);
                ability?.Register(_bus);
            }
        }

        private IAbility Create(Hero hero) => hero.Type switch
        {
            HeroType.Devourer => new DevourerAbility(hero, _deps),
            HeroType.Huntress  => new HuntressAbility(hero, _deps),
            HeroType.DumbOrc   => new DumbOrcAbility(hero, _deps),
            HeroType.LordVamp  => new LordVampAbility(hero, _deps),
            HeroType.Paladin   => new PaladinAbility(hero, _deps),
            HeroType.IceMage   => new IceMageAbility(hero, _deps),
            HeroType.Meditator => new MeditatorAbility(hero, _deps),
            HeroType.Electro   => new ElectroAbility(hero, _deps),
            _ => null,
        };
    }
}
