using System;
using CardBattler.Application;
using CardBattler.Application.Abilities;
using CardBattler.Core;
using UnityEngine;
using VContainer.Unity;

namespace CardBattler.Presentation
{
    /// <summary>
    /// Composition root logic (an IStartable resolved by VContainer). Order matters and is
    /// deterministic: (1) initialize the view with the bus + animator (so it subscribes),
    /// (2) spawn both teams — HeroSpawned is now received, (3) register abilities, enable
    /// player input, wire enemy AI to enemy turns, (4) start the first turn.
    /// </summary>
    public sealed class BattleBootstrap : IStartable
    {
        private readonly HeroRegistry _registry;
        private readonly IEventBus _bus;
        private readonly AbilitySystem _abilities;
        private readonly TurnManager _turns;
        private readonly PlayerInputController _input;
        private readonly EnemyAi _enemyAi;
        private readonly BattleConfig _config;
        private readonly BattleSceneView _sceneView;
        private readonly AttackAnimator _animator;

        public BattleBootstrap(
            HeroRegistry registry,
            IEventBus bus,
            AbilitySystem abilities,
            TurnManager turns,
            PlayerInputController input,
            EnemyAi enemyAi,
            BattleConfig config,
            BattleSceneView sceneView,
            AttackAnimator animator)
        {
            _registry = registry;
            _bus = bus;
            _abilities = abilities;
            _turns = turns;
            _input = input;
            _enemyAi = enemyAi;
            _config = config;
            _sceneView = sceneView;
            _animator = animator;
        }

        public void Start()
        {
            _sceneView.Initialize(_bus, _animator);

            HeroFactory.Spawn(_registry, _bus, Team.Player, _config.PlayerTeam, idBase: 1);
            HeroFactory.Spawn(_registry, _bus, Team.Enemy, _config.EnemyTeam, idBase: 1 + _config.PlayerTeam.Length);
            _abilities.RegisterAll();

            _input.Enable();
            _bus.Subscribe<TurnStartedEvent>(OnTurnStarted);

            _turns.StartNextTurn();
        }

        private void OnTurnStarted(TurnStartedEvent e)
        {
            // Enemy heroes act automatically; Player heroes wait for a card click.
            if (_registry.Get(e.Id).Team == Team.Enemy)
                _enemyAi.OnEnemyTurn(e.Id);
        }
    }
}
