using UnityEngine;

namespace Turrets
{
    [CreateAssetMenu(fileName = "TowerState", menuName = "Turrets/Shared/Tower State", order = 0)]
    public class TowerState : ScriptableObject
    {
        public int MaxHealth = 60;
        public int Health;
        public bool IsDead;
        
        public void Reset()
        {
            Health = MaxHealth;
            IsDead = false;
        }
        //
        // // Appelé au chargement de l'asset (et à chaque rechargement de domaine,
        // // donc à l'entrée en Play mode) : la cible ne démarre jamais à zéro PV,
        // // ce qui la faisait tomber au premier impact en versant sa prime.
        // private void OnEnable() => Reset();
        
    }
    
}

