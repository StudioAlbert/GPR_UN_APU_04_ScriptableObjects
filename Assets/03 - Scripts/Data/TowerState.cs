using UnityEngine;

namespace Turrets
{
    [CreateAssetMenu(fileName = "TowerState", menuName = "Turrets/Shared/Tower State", order = 0)]
    public class TowerState : ScriptableObject
    {
        private int _health;
        private bool _isDead;
        
        [Header("Réglages")] [SerializeField, Min(1)]
        private int _maxHealth = 60;
        
        public int Health
        {
            get => _health;
            set => _health = value;
        }
        
        public bool IsDead
        {
            get => _isDead;
            set => _isDead = value;
        }

        public void Reset()
        {
            _health = _maxHealth;
            _isDead = false;
        }

        // Appelé au chargement de l'asset (et à chaque rechargement de domaine,
        // donc à l'entrée en Play mode) : la cible ne démarre jamais à zéro PV,
        // ce qui la faisait tomber au premier impact en versant sa prime.
        private void OnEnable() => Reset();
    }
    
}

