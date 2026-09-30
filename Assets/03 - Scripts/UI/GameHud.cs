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
        [SerializeField] private IntVariable _gold;
        [SerializeField] private IntVariable _timeLeft;
        [SerializeField] private TowerSet _standingTowers;
        [SerializeField] private DestroyedTowerKeys _destroyedTowers;

        [Header("Ce que le HUD observe")]
        [SerializeField] private Turret[] _turrets;
        [SerializeField] private RunController _run;
        [SerializeField] private string _shopSceneName = "Shop";
        [SerializeField, Min(1)] private int _urgentBelowSeconds = 10;

        private Label _goldLabel;
        private Label _timeLabel;
        private Label _standingLabel;
        private Label _destroyedLabel;
        private VisualElement _overPanel;
        private Label _overLine;
        private readonly List<TurretRow> _rows = new();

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

            _goldLabel = root.Q<Label>("gold");
            _timeLabel = root.Q<Label>("time");
            _standingLabel = root.Q<Label>("standing");
            _destroyedLabel = root.Q<Label>("destroyed");
            _overPanel = root.Q<VisualElement>("over");
            _overLine = root.Q<Label>("over-line");

            BuildTurretRows(root.Q<VisualElement>("turrets"));

            var shop = root.Q<Button>("shop");
            if (shop != null) shop.clicked += () => _run?.GoToScene(_shopSceneName);

            foreach (var name in new[] { "restart", "over-restart" })
            {
                var button = root.Q<Button>(name);
                if (button != null) button.clicked += () => _run?.RestartRun();
            }

            Refresh();
        }

        private void BuildTurretRows(VisualElement holder)
        {
            _rows.Clear();
            if (holder == null) return;

            holder.Clear();
            foreach (var turret in _turrets)
            {
                if (turret == null || turret.Profile == null) continue;

                var row = new VisualElement();
                row.AddToClassList("turret");

                var swatch = new VisualElement();
                swatch.AddToClassList("turret__swatch");
                swatch.style.backgroundColor = turret.Profile.Color;
                row.Add(swatch);

                var name = new Label(turret.Profile.DisplayName);
                name.AddToClassList("turret__name");
                row.Add(name);

                var ammo = new Label();
                ammo.AddToClassList("turret__ammo");
                row.Add(ammo);

                holder.Add(row);
                _rows.Add(new TurretRow(turret, ammo));
            }
        }

        // Le HUD relit les données à chaque image. C'est simple, et cela suffit ici ;
        // se faire prévenir au lieu de relire est le sujet d'APU-05.
        private void Update() => Refresh();

        private void Refresh()
        {
            if (_gold != null && _goldLabel != null) _goldLabel.text = _gold.Value.ToString();

            if (_timeLeft != null && _timeLabel != null)
            {
                _timeLabel.text = _timeLeft.Value.ToString();
                _timeLabel.EnableInClassList("stat__value--urgent", _timeLeft.Value <= _urgentBelowSeconds);
            }

            if (_standingTowers != null && _standingLabel != null)
            {
                _standingLabel.text = _standingTowers.Count.ToString();
            }

            if (_destroyedTowers != null && _destroyedLabel != null)
            {
                _destroyedLabel.text = _destroyedTowers.Count.ToString();
            }

            foreach (var row in _rows)
            {
                RefreshAmmo(row);
            }

            var isOver = _timeLeft != null && _timeLeft.Value <= 0;
            if (_overPanel != null) _overPanel.EnableInClassList("hidden", !isOver);
            if (isOver && _overLine != null && _destroyedTowers != null)
            {
                _overLine.text = $"{_destroyedTowers.Count} cible(s) détruite(s).";
            }
        }

        private void RefreshAmmo(TurretRow row)
        {
            if (row.Ammo == null) return;

            var reloading = row.Turret.IsReloading;
            var broke = _gold != null && _gold.Value < row.Turret.Profile.ReloadCost;

            row.Ammo.text = reloading ? "rechargement…"
                : broke ? "plus d'or"
                : $"{row.Turret.Ammo} / {row.Turret.MagazineSize}";

            row.Ammo.EnableInClassList("turret__ammo--reloading", reloading);
            row.Ammo.EnableInClassList("turret__ammo--broke", broke);
        }
    }
}
