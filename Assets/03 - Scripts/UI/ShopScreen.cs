using UnityEngine;
using UnityEngine.UIElements;

namespace Turrets
{
    /// <summary>
    /// La boutique. Elle ne connaît aucune tourelle : elle écrit dans les mêmes
    /// assets que le jeu, et c'est tout ce qu'il faut pour que l'achat se voie
    /// dans la scène suivante.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class ShopScreen : MonoBehaviour
    {
        [Header("Modèle — les assets partagés")]
        [SerializeField] private IntVariable _gold;
        [SerializeField] private IntVariable _timeLeft;
        [SerializeField] private TowerIdSet _destroyedTowers;
        [SerializeField] private TurretProfileVariable _equipped;

        [Header("Catalogue")]
        [SerializeField, Tooltip("Les profils dans l'ordre, du niveau 1 au dernier.")]
        private TurretProfile[] _ladder;

        [Header("Navigation")]
        [SerializeField] private RunController _run;
        [SerializeField] private string _gameSceneName = "Game";

        private Label _goldLabel;
        private Label _timeLabel;
        private Label _destroyedLabel;
        private Label _equippedLabel;
        private Label _offerLabel;
        private Label _noteLabel;
        private Button _buyButton;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            _goldLabel = root.Q<Label>("gold");
            _timeLabel = root.Q<Label>("time");
            _destroyedLabel = root.Q<Label>("destroyed");
            _equippedLabel = root.Q<Label>("equipped");
            _offerLabel = root.Q<Label>("offer");
            _noteLabel = root.Q<Label>("note");

            _buyButton = root.Q<Button>("buy");
            if (_buyButton != null) _buyButton.clicked += Buy;

            var back = root.Q<Button>("back");
            if (back != null) back.clicked += () => _run?.GoToScene(_gameSceneName);

            Refresh();
        }

        /// <summary>Le profil qui suit celui équipé, ou <c>null</c> si c'est le dernier.</summary>
        private TurretProfile NextProfile
        {
            get
            {
                if (_ladder == null || _equipped == null) return null;

                var index = System.Array.IndexOf(_ladder, _equipped.Value);
                return index >= 0 && index + 1 < _ladder.Length ? _ladder[index + 1] : null;
            }
        }

        private void Buy()
        {
            var next = NextProfile;
            if (next == null || _gold == null) return;

            if (!_gold.TrySpend(next.UpgradeCost))
            {
                Note($"Il manque {next.UpgradeCost - _gold.Value} or.");
                Refresh();
                return;
            }
 
            _equipped.Value = next;
            Note($"{next.DisplayName} équipé.");
            Refresh();
        }

        private void Note(string message)
        {
            if (_noteLabel != null) _noteLabel.text = message;
        }

        private void Refresh()
        {
            if (_gold != null && _goldLabel != null) _goldLabel.text = _gold.Value.ToString();
            if (_timeLeft != null && _timeLabel != null) _timeLabel.text = _timeLeft.Value.ToString();
            if (_destroyedTowers != null && _destroyedLabel != null)
            {
                _destroyedLabel.text = _destroyedTowers.Count.ToString();
            }

            if (_equippedLabel != null && _equipped != null && _equipped.Value != null)
            {
                var current = _equipped.Value;
                _equippedLabel.text =
                    $"Équipé : {current.DisplayName} — {current.Damage} dégâts, " +
                    $"{current.ShootingRate:0.#} tir/s, chargeur de {current.MagazineSize}.";
            }

            var next = NextProfile;
            if (_offerLabel != null)
            {
                _offerLabel.text = next != null
                    ? $"À vendre : {next.DisplayName} — {next.Damage} dégâts, " +
                      $"{next.ShootingRate:0.#} tir/s, chargeur de {next.MagazineSize}. " +
                      $"Prix : {next.UpgradeCost} or."
                    : "Dernier profil déjà équipé.";
            }

            if (_buyButton != null)
            {
                _buyButton.SetEnabled(next != null && _gold != null && _gold.Value >= next.UpgradeCost);
            }
        }
    }
}
