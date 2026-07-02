namespace CardBattler.Core
{
    public sealed class AttackContext
    {
        public HeroId Attacker;
        public HeroId Target;
        public int Damage;
        public bool SuppressCounter;          // Huntress
        public HeroId? RedirectedTarget;      // DumbOrc
    }
}
