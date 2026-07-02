using CardBattler.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardBattler.Presentation
{
    /// <summary>
    /// View of the whole board. <see cref="Initialize"/> is called by the bootstrap with
    /// the bus before any HeroSpawned is published (deterministic ordering), so this view
    /// never misses the initial spawn. On spawn it instantiates a CardView into the right
    /// team row and registers its transform with the animator; on battle end it shows the
    /// winner panel.
    /// </summary>
    public sealed class BattleSceneView : MonoBehaviour
    {
        [SerializeField] private CardView _cardPrefab;
        [SerializeField] private RectTransform _playerRow;
        [SerializeField] private RectTransform _enemyRow;
        [SerializeField] private GameObject _winnerPanel;
        [SerializeField] private Text _winnerLabel;
        // Hero artwork, indexed by HeroType enum value (0..7).
        [SerializeField] private Sprite[] _portraits;

        private IEventBus _bus;
        private AttackAnimator _animator;

        public void Initialize(IEventBus bus, AttackAnimator animator)
        {
            _bus = bus;
            _animator = animator;
            _animator.Initialize(_bus);
            _bus.Subscribe<HeroSpawnedEvent>(OnSpawn);
            _bus.Subscribe<BattleEndedEvent>(OnEnd);
        }

        private void OnSpawn(HeroSpawnedEvent e)
        {
            var row = e.Team == Team.Player ? _playerRow : _enemyRow;
            var card = Instantiate(_cardPrefab, row);
            var portrait = _portraits != null && (int)e.Type < _portraits.Length ? _portraits[(int)e.Type] : null;
            card.Init(e.Id, e.Team, e.Type, e.MaxHp, e.Attack, _bus, portrait);
            _animator.Register(e.Id, (RectTransform)card.transform);
        }

        private void OnEnd(BattleEndedEvent e)
        {
            if (_winnerPanel != null) _winnerPanel.SetActive(true);
            if (_winnerLabel != null)
                _winnerLabel.text = (e.Winner == Team.Player ? "Player" : "Enemy") + " Wins!";
        }
    }
}
