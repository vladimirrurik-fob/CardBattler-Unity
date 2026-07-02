using System.Collections.Generic;

namespace CardBattler.Core
{
    public interface IHeroRegistry
    {
        Hero Get(HeroId id);
        IReadOnlyList<HeroId> All { get; }
        IReadOnlyList<HeroId> Alive(Team team);
    }
}
