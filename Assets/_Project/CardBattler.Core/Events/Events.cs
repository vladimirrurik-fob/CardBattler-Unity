namespace CardBattler.Core
{
    public enum StatusKind { Frozen, Shield }

    // --- Notification events (Application -> View): past-tense facts ---

    public sealed class HeroSpawnedEvent    : IEvent { public HeroId Id; public Team Team; public HeroType Type; public int MaxHp; public int Attack; }
    public sealed class TurnStartedEvent    : IEvent { public HeroId Id; }
    public sealed class TurnEndedEvent      : IEvent { public HeroId Id; }
    public sealed class TurnSkippedEvent    : IEvent { public HeroId Id; public string Reason; }
    public sealed class AttackDeclaredEvent : IEvent { public HeroId Attacker; public HeroId Target; }
    public sealed class AttackLandedEvent   : IEvent { public HeroId Attacker; public HeroId Target; public int DamageDealt; }
    public sealed class DamageTakenEvent    : IEvent { public HeroId Target; public int Amount; public int NewHp; }
    public sealed class HeroHealedEvent     : IEvent { public HeroId Target; public int Amount; public int NewHp; }
    public sealed class StatusAppliedEvent  : IEvent { public HeroId Id; public StatusKind Kind; }
    public sealed class StatusClearedEvent  : IEvent { public HeroId Id; public StatusKind Kind; }
    public sealed class HeroDiedEvent       : IEvent { public HeroId Id; }
    public sealed class BattleEndedEvent    : IEvent { public Team Winner; }

    // --- Interceptable (resolution-context) events: handlers mutate the context ---

    public sealed class BeforeAttackResolvedEvent : IEvent { public AttackContext Context; }
    public sealed class BeforeDamageResolvedEvent : IEvent { public DamageContext Context; }

    // --- Input / trigger events (View / TurnManager -> Application) ---

    public sealed class CardClickedEvent    : IEvent { public HeroId Id; }
}
