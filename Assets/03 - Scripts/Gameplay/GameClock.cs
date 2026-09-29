using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Fait s'écouler le compte à rebours partagé. Quand il atteint zéro, les
    /// tourelles se taisent d'elles-mêmes : le chronomètre n'en connaît aucune.
    /// </summary>
    public class GameClock : MonoBehaviour
    {
        [SerializeField, Tooltip("Le temps restant, en secondes, dans un asset partagé.")]
        private IntVariable timeLeft;

        private float carry;

        public bool IsRunOver => timeLeft == null || timeLeft.Value <= 0;

        private void Update()
        {
            if (timeLeft == null || timeLeft.Value <= 0) return;

            carry += Time.deltaTime;
            while (carry >= 1f && timeLeft.Value > 0)
            {
                carry -= 1f;
                timeLeft.Value = timeLeft.Value - 1;
            }
        }
    }
}
