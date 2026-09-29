using UnityEngine;
using UnityEngine.SceneManagement;

namespace Turrets
{
    /// <summary>
    /// Le seul endroit qui remet les données partagées à zéro. Passer par la
    /// boutique ne relance pas la partie ; recommencer, oui — et c'est explicite.
    /// </summary>
    public class RunController : MonoBehaviour
    {
        [SerializeField] private IntVariable gold;
        [SerializeField] private IntVariable timeLeft;
        [SerializeField] private TowerIdSet destroyedTowers;
        [SerializeField] private TurretProfileVariable equipped;
        [SerializeField] private string gameSceneName = "Game";

        /// <summary>Repart de l'état réglé dans les assets, cibles comprises.</summary>
        public void RestartRun()
        {
            if (gold != null) gold.ResetToInitial();
            if (timeLeft != null) timeLeft.ResetToInitial();
            if (destroyedTowers != null) destroyedTowers.Clear();
            if (equipped != null) equipped.ResetToInitial();

            SceneManager.LoadScene(gameSceneName);
        }

        public void GoToScene(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}
