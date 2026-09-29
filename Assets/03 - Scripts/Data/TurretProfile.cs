using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Toutes les caractéristiques d'une tourelle, dans un asset.
    /// Une variante (Niveau 1, 2, 3...) = un fichier de plus, zéro ligne de code.
    /// </summary>
    [CreateAssetMenu(menuName = "Turrets/Turret Profile", fileName = "TurretProfile")]
    public class TurretProfile : ScriptableObject
    {
        [Header("Identité")]
        [SerializeField] private string displayName = "Tourelle";
        [SerializeField] private Color accent = Color.white;

        [Header("Tir")]
        [SerializeField, Min(0.1f)] private float shotsPerSecond = 2f;
        [SerializeField, Min(1)] private int damage = 10;
        [SerializeField, Min(1f)] private float range = 40f;

        [Header("Munitions")]
        [SerializeField, Min(1)] private int magazineSize = 12;
        [SerializeField, Min(0.1f)] private float reloadDuration = 1.5f;
        [SerializeField, Min(0)] private int reloadCost = 5;

        [Header("Achat")]
        [SerializeField, Min(0)] private int upgradeCost = 40;

        public string DisplayName => displayName;
        public Color Accent => accent;

        /// <summary>Délai entre deux tirs, déduit de la cadence.</summary>
        public float ShotInterval => 1f / shotsPerSecond;
        public float ShotsPerSecond => shotsPerSecond;
        public int Damage => damage;
        public float Range => range;

        public int MagazineSize => magazineSize;
        public float ReloadDuration => reloadDuration;
        public int ReloadCost => reloadCost;

        /// <summary>Prix payé dans la boutique pour passer à ce profil.</summary>
        public int UpgradeCost => upgradeCost;
    }
}
