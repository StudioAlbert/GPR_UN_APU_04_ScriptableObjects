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
        [SerializeField] private IntVariable _gold;
        [SerializeField] private IntVariable _timeLeft;
        [SerializeField] private TowerIdSet _destroyedTowers;
        [SerializeField] private TurretProfileVariable _equipped;
        [SerializeField] private string _gameSceneName = "Game";

        /// <summary>Repart de l'état réglé dans les assets, cibles comprises.</summary>
        public void RestartRun()
        {
            if (_gold != null) _gold.ResetToInitial();
            if (_timeLeft != null) _timeLeft.ResetToInitial();
            if (_destroyedTowers != null) _destroyedTowers.Clear();
            if (_equipped != null) _equipped.ResetToInitial();

            SceneManager.LoadScene(_gameSceneName);
        }

        public void GoToScene(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}
