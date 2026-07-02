using System.Collections.Generic;
using CardBattler.Core;
using UnityEngine;

namespace CardBattler.Presentation
{
    /// <summary>IRngService backed by UnityEngine.Random. (Tests inject a seeded FakeRng.)</summary>
    public sealed class UnityRngService : IRngService
    {
        public int Range(int min, int max) => Random.Range(min, max);
        public bool Chance(double probability) => Random.value < probability;
        public HeroId Pick(IReadOnlyList<HeroId> ids) => ids[Random.Range(0, ids.Count)];
    }
}
