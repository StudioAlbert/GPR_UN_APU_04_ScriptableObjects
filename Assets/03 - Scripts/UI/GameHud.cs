using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Turrets
{
    /// <summary>
    /// Le présentateur du HUD : il lit les assets partagés et écrit dans l'interface.
    /// Le modèle, ce sont les ScriptableObjects ; la vue, le fichier UXML ; aucun des
    /// deux ne connaît l'autre.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class GameHud : MonoBehaviour
    {
        [Header("Modèle — les assets partagés")]
        [SerializeField] private IntVariable gold;
        [SerializeField] private IntVariable timeLeft;
        [SerializeField] private TowerSet standingTowers;
        [SerializeField] private TowerIdSet destroyedTowers;

        [Header("Ce que le HUD observe")]
        [SerializeField] private Turret[] turrets;
        [SerializeField] private RunController run;
        [SerializeField] private string shopSceneName = "Shop";
        [SerializeField, Min(1)] private int urgentBelowSeconds = 10;

        private Label goldLabel;
        private Label timeLabel;
        private Label standingLabel;
        private Label destroyedLabel;
        private VisualElement overPanel;
        private Label overLine;
        private readonly List<TurretRow> rows = new();

        /// <summary>Une ligne d'interface par tourelle, construite une fois.</summary>
        private readonly struct TurretRow
        {
            public readonly Turret Turret;
            public readonly Label Ammo;

            public TurretRow(Turret turret, Label ammo)
            {
                Turret = turret;
                Ammo = ammo;
            }
        }

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            goldLabel = root.Q<Label>("gold");
            timeLabel = root.Q<Label>("time");
            standingLabel = root.Q<Label>("standing");
            destroyedLabel = root.Q<Label>("destroyed");
            overPanel = root.Q<VisualElement>("over");
            overLine = root.Q<Label>("over-line");

            BuildTurretRows(root.Q<VisualElement>("turrets"));

            var shop = root.Q<Button>("shop");
            if (shop != null) shop.clicked += () => run?.GoToScene(shopSceneName);

            foreach (var name in new[] { "restart", "over-restart" })
            {
                var button = root.Q<Button>(name);
                if (button != null) button.clicked += () => run?.RestartRun();
            }

            Refresh();
        }

        private void BuildTurretRows(VisualElement holder)
        {
            rows.Clear();
            if (holder == null) return;

            holder.Clear();
            foreach (var turret in turrets)
            {
                if (turret == null || turret.Profile == null) continue;

                var row = new VisualElement();
                row.AddToClassList("turret");

                var swatch = new VisualElement();
                swatch.AddToClassList("turret__swatch");
                swatch.style.backgroundColor = turret.Profile.Accent;
                row.Add(swatch);

                var name = new Label(turret.Profile.DisplayName);
                name.AddToClassList("turret__name");
                row.Add(name);

                var ammo = new Label();
                ammo.AddToClassList("turret__ammo");
                row.Add(ammo);

                holder.Add(row);
                rows.Add(new TurretRow(turret, ammo));
            }
        }

        // Le HUD relit les données à chaque image. C'est simple, et cela suffit ici ;
        // se faire prévenir au lieu de relire est le sujet d'APU-05.
        private void Update() => Refresh();

        private void Refresh()
        {
            if (gold != null && goldLabel != null) goldLabel.text = gold.Value.ToString();

            if (timeLeft != null && timeLabel != null)
            {
                timeLabel.text = timeLeft.Value.ToString();
                timeLabel.EnableInClassList("stat__value--urgent", timeLeft.Value <= urgentBelowSeconds);
            }

            if (standingTowers != null && standingLabel != null)
            {
                standingLabel.text = standingTowers.Count.ToString();
            }

            if (destroyedTowers != null && destroyedLabel != null)
            {
                destroyedLabel.text = destroyedTowers.Count.ToString();
            }

            foreach (var row in rows)
            {
                RefreshAmmo(row);
            }

            var isOver = timeLeft != null && timeLeft.Value <= 0;
            if (overPanel != null) overPanel.EnableInClassList("hidden", !isOver);
            if (isOver && overLine != null && destroyedTowers != null)
            {
                overLine.text = $"{destroyedTowers.Count} cible(s) détruite(s).";
            }
        }

        private static void RefreshAmmo(TurretRow row)
        {
            if (row.Ammo == null) return;

            var reloading = row.Turret.IsReloading;
            var broke = row.Turret.IsOutOfGold;

            row.Ammo.text = reloading ? "rechargement…"
                : broke ? "plus d'or"
                : $"{row.Turret.Ammo} / {row.Turret.MagazineSize}";

            row.Ammo.EnableInClassList("turret__ammo--reloading", reloading);
            row.Ammo.EnableInClassList("turret__ammo--broke", broke);
        }
    }
}
