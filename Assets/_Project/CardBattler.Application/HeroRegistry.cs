using System.Collections.Generic;
using System.Linq;
using CardBattler.Core;

namespace CardBattler.Application
{
    public sealed class HeroRegistry : IHeroRegistry
    {
        private readonly Dictionary<HeroId, Hero> _heroes = new();
        private readonly List<HeroId> _order = new();

        public void Add(Hero hero)
        {
            _heroes[hero.Id] = hero;
            _order.Add(hero.Id);
        }

        public Hero Get(HeroId id) => _heroes[id];
        public IReadOnlyList<HeroId> All => _order;

        public IReadOnlyList<HeroId> Alive(Team team) =>
            _order.Where(id => _heroes[id].IsAlive && _heroes[id].Team == team).ToList();
    }
}
