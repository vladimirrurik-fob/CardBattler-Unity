using CardBattler.Core;

namespace CardBattler.Application.Abilities
{
    public interface IAbility
    {
        void Register(IEventBus bus);
    }
}
