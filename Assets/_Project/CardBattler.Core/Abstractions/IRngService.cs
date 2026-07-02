using System.Collections.Generic;

namespace CardBattler.Core
{
    public interface IRngService
    {
        int Range(int minInclusive, int maxExclusive);
        bool Chance(double probability);
        HeroId Pick(IReadOnlyList<HeroId> ids);
    }
}
