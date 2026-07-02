using CardBattler.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardBattler.Presentation
{
    /// <summary>
    /// Pure view for a single hero card. Holds no game state — it only reflects events
    /// published by the Application layer (filtered by this card's HeroId). Created by
    /// <see cref="BattleSceneView"/> on HeroSpawned; receives the bus by hand via Init.
    /// </summary>
    public sealed class CardView : MonoBehaviour
    {
        [SerializeField] private Image _border;
        [SerializeField] private Image _portrait;   // hero artwork (per-card avatar)
        [SerializeField] private Text _nameLabel;
        [SerializeField] private Text _hpLabel;
        [SerializeField] private Text _atkLabel;
        [SerializeField] private Image _activeFrame;   // green; shown while this hero's turn
        [SerializeField] private GameObject _frozenIcon;
        [SerializeField] private GameObject _shieldIcon;
        [SerializeField] private Color _playerColor = new(0.2f, 0.45f, 1f);
        [SerializeField] private Color _enemyColor = new(1f, 0.28f, 0.28f);

        public HeroId Id { get; private set; }
        private CanvasGroup _canvasGroup;

        public void Init(HeroId id, Team team, HeroType type, int hp, int atk, IEventBus bus, Sprite portrait)
        {
            Id = id;
            _canvasGroup = GetComponent<CanvasGroup>();
            _nameLabel.text = type.ToString();
            _hpLabel.text = hp.ToString();
            _atkLabel.text = atk.ToString();
            if (_portrait != null) _portrait.sprite = portrait;
            _border.color = team == Team.Player ? _playerColor : _enemyColor;
            _activeFrame.gameObject.SetActive(false);
            _frozenIcon.SetActive(false);
            _shieldIcon.SetActive(false);

            bus.Subscribe<TurnStartedEvent>(OnTurnStarted);
            bus.Subscribe<DamageTakenEvent>(e => { if (e.Target.Equals(Id)) _hpLabel.text = e.NewHp.ToString(); });
            bus.Subscribe<HeroHealedEvent>(e => { if (e.Target.Equals(Id)) _hpLabel.text = e.NewHp.ToString(); });
            bus.Subscribe<HeroDiedEvent>(e => { if (e.Id.Equals(Id)) Die(); });
            bus.Subscribe<StatusAppliedEvent>(OnStatusApplied);
            bus.Subscribe<StatusClearedEvent>(OnStatusCleared);

            // Forward the bus to the click handler so it can publish CardClickedEvent.
            GetComponent<CardClickInput>()?.Construct(bus);
        }

        private void OnTurnStarted(TurnStartedEvent e) =>
            _activeFrame.gameObject.SetActive(e.Id.Equals(Id));

        private void OnStatusApplied(StatusAppliedEvent e)
        {
            if (!e.Id.Equals(Id)) return;
            if (e.Kind == StatusKind.Frozen) _frozenIcon.SetActive(true);
            else _shieldIcon.SetActive(true);
        }

        private void OnStatusCleared(StatusClearedEvent e)
        {
            if (!e.Id.Equals(Id)) return;
            if (e.Kind == StatusKind.Frozen) _frozenIcon.SetActive(false);
            else _shieldIcon.SetActive(false);
        }

        private void Die()
        {
            _border.color = Color.gray;
            if (_canvasGroup != null) _canvasGroup.alpha = 0.5f;
        }
    }
}
