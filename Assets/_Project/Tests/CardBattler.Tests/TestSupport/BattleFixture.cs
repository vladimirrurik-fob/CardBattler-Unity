using CardBattler.Application;
using CardBattler.Application.Abilities;
using CardBattler.Core;

namespace CardBattler.Tests.TestSupport
{
    /// <summary>
    /// Shared builder for all logic tests: wires the real EventBus, HeroRegistry,
    /// CombatService, AbilitySystem and TurnManager with a seeded FakeRng and an
    /// EventRecorder. Heroes are spawned with sequential ids; Player first then
    /// Enemy (call Spawn once per team).
    /// </summary>
    public sealed class BattleFixture
    {
        public readonly EventBus Bus = new();
        public readonly HeroRegistry Registry = new();
        public readonly FakeRng Rng = new();
        public EventRecorder Recorder;
        public CombatService Combat;
        public TurnManager Turns;
        public AbilitySystem Abilities;

        public BattleFixture Build()
        {
            Recorder = new EventRecorder(Bus);
            Combat = new CombatService(Bus, Registry);
            Abilities = new AbilitySystem(Bus, Registry, Combat, Rng);
            Turns = new TurnManager(Bus, Registry);
            return this;
        }

        // Spawn heroes for a team with sequential ids continuing from the current count.
        public BattleFixture Spawn(Team team, params HeroType[] types)
        {
            HeroFactory.Spawn(Registry, Bus, team, types, idBase: Registry.All.Count + 1);
            return this;
        }
    }
}
