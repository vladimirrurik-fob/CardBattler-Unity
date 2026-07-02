using System.Collections.Generic;

namespace CardBattler.Core
{
    public static class HeroDefs
    {
        private static readonly Dictionary<HeroType, HeroDef> _defs = new()
        {
            { HeroType.Devourer, new HeroDef(HeroType.Devourer, 50, 3) },
            { HeroType.Huntress,  new HeroDef(HeroType.Huntress,  25, 10) },
            { HeroType.DumbOrc,   new HeroDef(HeroType.DumbOrc,   32, 8) },
            { HeroType.LordVamp,  new HeroDef(HeroType.LordVamp,  22, 6) },
            { HeroType.Paladin,   new HeroDef(HeroType.Paladin,   30, 30) },
            { HeroType.IceMage,   new HeroDef(HeroType.IceMage,   50, 2) },
            { HeroType.Meditator, new HeroDef(HeroType.Meditator, 25, 4) },
            { HeroType.Electro,   new HeroDef(HeroType.Electro,   35, 7) },
        };

        public static HeroDef Get(HeroType t) => _defs[t];
    }
}
