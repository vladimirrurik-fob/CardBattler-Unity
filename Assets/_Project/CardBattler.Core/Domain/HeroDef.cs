namespace CardBattler.Core
{
    public readonly struct HeroDef
    {
        public readonly HeroType Type;
        public readonly int MaxHp;
        public readonly int Attack;

        public HeroDef(HeroType type, int maxHp, int attack)
        {
            Type = type;
            MaxHp = maxHp;
            Attack = attack;
        }
    }
}
