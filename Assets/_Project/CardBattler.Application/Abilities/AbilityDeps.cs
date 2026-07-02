using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    public readonly struct AbilityDeps
    {
        public readonly CombatService Combat;
        public readonly IRngService Rng;
        public readonly IHeroRegistry Registry;

        public AbilityDeps(CombatService combat, IRngService rng, IHeroRegistry registry)
        {
            Combat = combat;
            Rng = rng;
            Registry = registry;
        }
    }
}
