namespace CardBattler.Core
{
    public sealed class Hero
    {
        public HeroId Id;
        public Team Team;
        public HeroType Type;
        public int MaxHp;
        public int Hp;
        public int Attack;
        public StatusEffects Status;

        public bool IsAlive => Hp > 0;
    }
}
