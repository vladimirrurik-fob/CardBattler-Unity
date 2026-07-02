using CardBattler.Core;

namespace CardBattler.Presentation
{
    /// <summary>Static battle setup: which hero types each team fields.
    /// Registered as a VContainer instance and read by <see cref="BattleBootstrap"/>.</summary>
    public sealed class BattleConfig
    {
        public readonly HeroType[] PlayerTeam;
        public readonly HeroType[] EnemyTeam;

        public BattleConfig(HeroType[] playerTeam, HeroType[] enemyTeam)
        {
            PlayerTeam = playerTeam;
            EnemyTeam = enemyTeam;
        }
    }
}
