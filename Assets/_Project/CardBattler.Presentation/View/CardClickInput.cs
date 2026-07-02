using CardBattler.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CardBattler.Presentation
{
    /// <summary>
    /// Click handler on a card. Publishes a neutral CardClickedEvent; the Application
    /// layer's PlayerInputController decides (based on whose turn it is) whether to act.
    /// The View never needs to know the turn rules.
    /// </summary>
    [RequireComponent(typeof(CardView))]
    public sealed class CardClickInput : MonoBehaviour, IPointerClickHandler
    {
        private CardView _view;
        private IEventBus _bus;

        public void Construct(IEventBus bus)
        {
            _bus = bus;
            _view = GetComponent<CardView>();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_bus == null) return;
            _bus.Publish(new CardClickedEvent { Id = _view.Id });
        }
    }
}
