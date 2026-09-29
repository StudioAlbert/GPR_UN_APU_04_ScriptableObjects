using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Le profil actuellement équipé. La boutique l'écrit, les tourelles le lisent :
    /// une donnée partagée peut être une référence, pas seulement un nombre.
    /// </summary>
    [CreateAssetMenu(menuName = "Turrets/Shared/Equipped Profile", fileName = "EquippedProfile")]
    public class TurretProfileVariable : ScriptableObject
    {
        [SerializeField] private TurretProfile initialValue;

        [System.NonSerialized] private TurretProfile runtimeValue;

        public TurretProfile Value
        {
            get => runtimeValue != null ? runtimeValue : initialValue;
            set => runtimeValue = value;
        }

        public void ResetToInitial() => runtimeValue = initialValue;

        private void OnEnable() => ResetToInitial();
    }
}
