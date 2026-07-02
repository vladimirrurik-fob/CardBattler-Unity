using CardBattler.Application;
using CardBattler.Application.Abilities;
using CardBattler.Core;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CardBattler.Presentation
{
    /// <summary>
    /// VContainer composition root (the only "wiring" MonoBehaviour). Registers the
    /// logic singletons, the battle configuration, the entry point, and the two view
    /// components that the bootstrap needs. Everything else (CardView instances) is
    /// created by <see cref="BattleSceneView"/> and receives its dependencies by hand.
    /// </summary>
    public sealed class BattleLifetimeScope : LifetimeScope
    {
        [Header("Teams")]
        [SerializeField] private HeroType[] _playerTeam =
            { HeroType.Paladin, HeroType.Huntress, HeroType.Meditator };
        [SerializeField] private HeroType[] _enemyTeam =
            { HeroType.Devourer, HeroType.DumbOrc, HeroType.Electro };

        protected override void Configure(IContainerBuilder builder)
        {
            // Logic (Application layer) — singletons.
            builder.Register<IEventBus, EventBus>(Lifetime.Singleton);
            builder.Register<IRngService, UnityRngService>(Lifetime.Singleton);
            builder.Register<HeroRegistry>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<CombatService>(Lifetime.Singleton);
            builder.Register<AbilitySystem>(Lifetime.Singleton);
            builder.Register<TurnManager>(Lifetime.Singleton);
            builder.Register<EnemyAi>(Lifetime.Singleton);
            builder.Register<PlayerInputController>(Lifetime.Singleton);

            // Configuration + entry point.
            builder.RegisterInstance(new BattleConfig(_playerTeam, _enemyTeam));
            builder.RegisterEntryPoint<BattleBootstrap>();

            // View components resolved from the scene (the bootstrap initializes them).
            builder.RegisterComponentInHierarchy<BattleSceneView>();
            builder.RegisterComponentInHierarchy<AttackAnimator>();
        }
    }
}
