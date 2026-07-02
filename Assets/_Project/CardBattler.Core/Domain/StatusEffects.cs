namespace CardBattler.Core
{
    public struct StatusEffects
    {
        public bool Frozen;        // skip next own turn, then clear
        public bool DivineShield;  // negate next incoming damage, then clear
    }
}
