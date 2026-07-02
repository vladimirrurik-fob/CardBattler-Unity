namespace CardBattler.Core
{
    public sealed class DamageContext
    {
        public HeroId Source;
        public HeroId Target;
        public int Amount;
        public bool Negated;                  // Paladin Divine Shield
    }
}
