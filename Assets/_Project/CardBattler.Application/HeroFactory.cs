using CardBattler.Core;

namespace CardBattler.Application
{
    public static class HeroFactory
    {
        public static void Spawn(HeroRegistry registry, IEventBus bus, Team team, HeroType[] types, int idBase)
        {
            for (int i = 0; i < types.Length; i++)
            {
                var def = HeroDefs.Get(types[i]);
                var hero = new Hero
                {
                    Id = new HeroId(idBase + i),
                    Team = team,
                    Type = types[i],
                    MaxHp = def.MaxHp,
                    Hp = def.MaxHp,
                    Attack = def.Attack,
                };
                registry.Add(hero);
                bus.Publish(new HeroSpawnedEvent
                {
                    Id = hero.Id,
                    Team = team,
                    Type = types[i],
                    MaxHp = def.MaxHp,
                    Attack = def.Attack
                });
            }
        }
    }
}
