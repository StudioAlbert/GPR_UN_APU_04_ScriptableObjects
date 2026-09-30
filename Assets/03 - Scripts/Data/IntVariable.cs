using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Un entier partagé par tous ceux qui référencent l'asset : l'or, le chronomètre.
    /// Celui qui écrit et celui qui lit ne se connaissent pas.
    /// </summary>
    /// <remarks>
    /// <see cref="_initialValue"/> est la valeur du designer, sérialisée dans l'asset.
    /// La valeur de jeu ne l'est pas : elle n'est jamais écrite sur le disque, et
    /// l'asset ne devient donc pas une sauvegarde déguisée.
    /// </remarks>
    [CreateAssetMenu(menuName = "Turrets/Shared/Int Variable", fileName = "IntVariable")]
    public class IntVariable : ScriptableObject
    {
        [SerializeField] private int _initialValue;
        [SerializeField, Tooltip("Valeur plancher, pour empêcher un solde négatif.")]
        private int _minimum = 0;

        [System.NonSerialized] private int _runtimeValue;

        public int Value
        {
            get => _runtimeValue;
            set => _runtimeValue = Mathf.Max(_minimum, value);
        }

        public int InitialValue => _initialValue;

        /// <summary>Remet la valeur de jeu à celle réglée dans l'asset.</summary>
        public void ResetToInitial() => _runtimeValue = _initialValue;

        /// <summary>Retire <paramref name="amount"/> si le solde le permet.</summary>
        public bool TrySpend(int amount)
        {
            if (_runtimeValue < amount) return false;

            Value = _runtimeValue - amount;
            return true;
        }

        public void Add(int amount) => Value = _runtimeValue + amount;

        // Appelé au chargement de l'asset (et à chaque rechargement de domaine,
        // donc à l'entrée en Play mode) : la partie ne démarre jamais avec le
        // reliquat de la précédente.
        private void OnEnable() => ResetToInitial();
    }
}
