using System.Collections.Generic;
using CardBattler.Core;

namespace CardBattler.Tests.TestSupport
{
    public sealed class EventRecorder
    {
        public readonly List<HeroId> Deaths = new();
        public readonly List<(HeroId target, int amount, int newHp)> Damage = new();
        public readonly List<(HeroId attacker, HeroId target, int dealt)> Landed = new();
        public readonly List<HeroId> Turns = new();
        public readonly List<Team> BattleEnded = new();
        public readonly List<StatusAppliedEvent> StatusApplied = new();
        public readonly List<HeroHealedEvent> Healed = new();
        public readonly List<TurnSkippedEvent> TurnSkipped = new();

        public EventRecorder(IEventBus bus)
        {
            bus.Subscribe<HeroDiedEvent>(e => Deaths.Add(e.Id));
            bus.Subscribe<DamageTakenEvent>(e => Damage.Add((e.Target, e.Amount, e.NewHp)));
            bus.Subscribe<AttackLandedEvent>(e => Landed.Add((e.Attacker, e.Target, e.DamageDealt)));
            bus.Subscribe<TurnStartedEvent>(e => Turns.Add(e.Id));
            bus.Subscribe<TurnSkippedEvent>(e => TurnSkipped.Add(e));
            bus.Subscribe<BattleEndedEvent>(e => BattleEnded.Add(e.Winner));
            bus.Subscribe<StatusAppliedEvent>(e => StatusApplied.Add(e));
            bus.Subscribe<HeroHealedEvent>(e => Healed.Add(e));
        }
    }
}
