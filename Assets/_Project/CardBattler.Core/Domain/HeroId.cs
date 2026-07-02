using System;

namespace CardBattler.Core
{
    public readonly struct HeroId : IEquatable<HeroId>
    {
        public readonly int Value;
        public HeroId(int value) { Value = value; }

        public bool Equals(HeroId other) => Value == other.Value;
        public override bool Equals(object obj) => obj is HeroId other && Equals(other);
        public override int GetHashCode() => Value;
        public static bool operator ==(HeroId a, HeroId b) => a.Value == b.Value;
        public static bool operator !=(HeroId a, HeroId b) => a.Value != b.Value;

        public override string ToString() => $"Hero#{Value}";
    }
}
