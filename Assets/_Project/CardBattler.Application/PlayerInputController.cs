using CardBattler.Core;

namespace CardBattler.Application
{
    /// <summary>
    /// Interprets neutral CardClickedEvents from the View and orchestrates a
    /// player attack when it is the Player's turn and an enemy card was clicked.
    /// Keeps the View ignorant of turn rules.
    /// </summary>
    public sealed class PlayerInputController
    {
        private readonly IEventBus _bus;
        private readonly IHeroRegistry _registry;
        private readonly CombatService _combat;
        private readonly TurnManager _turns;

        public PlayerInputController(IEventBus bus, IHeroRegistry registry, CombatService combat, TurnManager turns)
        {
            _bus = bus;
            _registry = registry;
            _combat = combat;
            _turns = turns;
        }

        public void Enable() => _bus.Subscribe<CardClickedEvent>(OnClick);

        public void Disable() => _bus.Unsubscribe<CardClickedEvent>(OnClick);

        private void OnClick(CardClickedEvent e)
        {
            if (!_turns.ActiveHero.HasValue) return;
            var active = _registry.Get(_turns.ActiveHero.Value);
            if (active.Team != Team.Player) return;            // not the player's turn
            var clicked = _registry.Get(e.Id);
            if (clicked.Team != Team.Enemy || !clicked.IsAlive) return;
            _combat.ResolveAttack(active.Id, e.Id);
            _turns.EndTurn();
        }
    }
}
