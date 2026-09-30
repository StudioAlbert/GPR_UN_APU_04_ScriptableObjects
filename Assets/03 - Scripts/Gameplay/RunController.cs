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
        [SerializeField] private string _gameSceneName = "Game";
        [SerializeField] private TowerSet _standingTowers;
        
        /// <summary>Repart de l'état réglé dans les assets, cibles comprises.</summary>
        public void RestartRun()
        {
            if (_gold != null) _gold.ResetToInitial();
            if (_timeLeft != null) _timeLeft.ResetToInitial();
            if (_standingTowers != null) _standingTowers.Clear();

            SceneManager.LoadScene(_gameSceneName);
        }

        public void GoToScene(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}
