using System.Collections.Generic;
using CardBattler.Core;

namespace CardBattler.Tests.TestSupport
{
    public sealed class FakeRng : IRngService
    {
        private readonly Queue<int> _ints = new();
        private readonly Queue<bool> _chances = new();

        public FakeRng Ints(params int[] v) { foreach (var x in v) _ints.Enqueue(x); return this; }
        public FakeRng Chances(params bool[] v) { foreach (var x in v) _chances.Enqueue(x); return this; }

        public int Range(int min, int max) => _ints.Dequeue();
        public bool Chance(double p) => _chances.Dequeue();
        // Falls back to the first element when unseeded — several tests don't care which
        // candidate is picked, only that the right *kind* of effect happens.
        public HeroId Pick(IReadOnlyList<HeroId> ids) => ids[_ints.Count > 0 ? _ints.Dequeue() : 0];
    }
}
