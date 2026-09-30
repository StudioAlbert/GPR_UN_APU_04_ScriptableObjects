using UnityEngine;

namespace Turrets
{
    [CreateAssetMenu(fileName = "TowerState", menuName = "Turrets/Shared/Tower State", order = 0)]
    public class TowerState : ScriptableObject
    {
        private int _health;
        private bool _isDead;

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
            _health = 0;
            _isDead = false;
        }
    }
    
}

