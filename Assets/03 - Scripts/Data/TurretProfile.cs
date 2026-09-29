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
        [SerializeField] private string _displayName = "Tourelle";
        [SerializeField] private Color _color = Color.white;

        [Header("Tir")]
        [SerializeField, Min(0.1f)] private float _shootingRate = 2f;
        [SerializeField, Min(1)] private int _damage = 10;
        [SerializeField, Min(1f)] private float _range = 40f;

        [Header("Munitions")]
        [SerializeField, Min(1)] private int _magazineSize = 12;
        [SerializeField, Min(0.1f)] private float _reloadDuration = 1.5f;
        [SerializeField, Min(0)] private int _reloadCost = 5;

        [Header("Achat")]
        [SerializeField, Min(0)] private int _upgradeCost = 40;

        public string DisplayName => _displayName;
        public Color Color => _color;

        /// <summary>Délai entre deux tirs, déduit de la cadence.</summary>
        public float ShotInterval => 1f / _shootingRate;
        public float ShootingRate => _shootingRate;
        public int Damage => _damage;
        public float Range => _range;

        public int MagazineSize => _magazineSize;
        public float ReloadDuration => _reloadDuration;
        public int ReloadCost => _reloadCost;

        /// <summary>Prix payé dans la boutique pour passer à ce profil.</summary>
        public int UpgradeCost => _upgradeCost;
    }
}
