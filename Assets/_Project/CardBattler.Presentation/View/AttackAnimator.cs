using System.Collections.Generic;
using CardBattler.Core;
using DG.Tweening;
using UnityEngine;

namespace CardBattler.Presentation
{
    /// <summary>
    /// View-only attack animation (DOTween). On AttackDeclaredEvent the attacker lunges
    /// toward its target (DOMove out-and-back) and the target shakes (DOShakePosition).
    /// Lives entirely in the View — combat resolves instantly in the Application layer;
    /// the animation is decoupled and plays over the following frames (the
    /// logic/rendering separation the spec wants; animation "via DOTween" per the spec).
    /// </summary>
    public sealed class AttackAnimator : MonoBehaviour
    {
        private readonly Dictionary<HeroId, RectTransform> _cards = new();
        private IEventBus _bus;

        public void Initialize(IEventBus bus)
        {
            _bus = bus;
            _bus.Subscribe<AttackDeclaredEvent>(OnAttack);
        }

        public void Register(HeroId id, RectTransform card) => _cards[id] = card;

        private void OnAttack(AttackDeclaredEvent e)
        {
            if (!_cards.TryGetValue(e.Attacker, out var attacker) || !_cards.TryGetValue(e.Target, out var target))
                return;

            // Lunge halfway to the target and back.
            attacker.DOMove(target.position, 0.12f)
                .SetLoops(2, LoopType.Yoyo)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject);

            // Hit reaction on the target.
            target.DOShakePosition(0.20f, 14f)
                .SetEase(Ease.OutQuad)
                .SetLink(target.gameObject);
        }
    }
}
