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
        [SerializeField] private IntVariable gold;
        [SerializeField] private IntVariable timeLeft;
        [SerializeField] private TowerIdSet destroyedTowers;
        [SerializeField] private TurretProfileVariable equipped;

        [Header("Catalogue")]
        [SerializeField, Tooltip("Les profils dans l'ordre, du niveau 1 au dernier.")]
        private TurretProfile[] ladder;

        [Header("Navigation")]
        [SerializeField] private RunController run;
        [SerializeField] private string gameSceneName = "Game";

        private Label goldLabel;
        private Label timeLabel;
        private Label destroyedLabel;
        private Label equippedLabel;
        private Label offerLabel;
        private Label noteLabel;
        private Button buyButton;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            goldLabel = root.Q<Label>("gold");
            timeLabel = root.Q<Label>("time");
            destroyedLabel = root.Q<Label>("destroyed");
            equippedLabel = root.Q<Label>("equipped");
            offerLabel = root.Q<Label>("offer");
            noteLabel = root.Q<Label>("note");

            buyButton = root.Q<Button>("buy");
            if (buyButton != null) buyButton.clicked += Buy;

            var back = root.Q<Button>("back");
            if (back != null) back.clicked += () => run?.GoToScene(gameSceneName);

            Refresh();
        }

        /// <summary>Le profil qui suit celui équipé, ou <c>null</c> si c'est le dernier.</summary>
        private TurretProfile NextProfile
        {
            get
            {
                if (ladder == null || equipped == null) return null;

                var index = System.Array.IndexOf(ladder, equipped.Value);
                return index >= 0 && index + 1 < ladder.Length ? ladder[index + 1] : null;
            }
        }

        private void Buy()
        {
            var next = NextProfile;
            if (next == null || gold == null) return;

            if (!gold.TrySpend(next.UpgradeCost))
            {
                Note($"Il manque {next.UpgradeCost - gold.Value} or.");
                Refresh();
                return;
            }

            equipped.Value = next;
            Note($"{next.DisplayName} équipé.");
            Refresh();
        }

        private void Note(string message)
        {
            if (noteLabel != null) noteLabel.text = message;
        }

        private void Refresh()
        {
            if (gold != null && goldLabel != null) goldLabel.text = gold.Value.ToString();
            if (timeLeft != null && timeLabel != null) timeLabel.text = timeLeft.Value.ToString();
            if (destroyedTowers != null && destroyedLabel != null)
            {
                destroyedLabel.text = destroyedTowers.Count.ToString();
            }

            if (equippedLabel != null && equipped != null && equipped.Value != null)
            {
                var current = equipped.Value;
                equippedLabel.text =
                    $"Équipé : {current.DisplayName} — {current.Damage} dégâts, " +
                    $"{current.ShotsPerSecond:0.#} tir/s, chargeur de {current.MagazineSize}.";
            }

            var next = NextProfile;
            if (offerLabel != null)
            {
                offerLabel.text = next != null
                    ? $"À vendre : {next.DisplayName} — {next.Damage} dégâts, " +
                      $"{next.ShotsPerSecond:0.#} tir/s, chargeur de {next.MagazineSize}. " +
                      $"Prix : {next.UpgradeCost} or."
                    : "Dernier profil déjà équipé.";
            }

            if (buyButton != null)
            {
                buyButton.SetEnabled(next != null && gold != null && gold.Value >= next.UpgradeCost);
            }
        }
    }
}
