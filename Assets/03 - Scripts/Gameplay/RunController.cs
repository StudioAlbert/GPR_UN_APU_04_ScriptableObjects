using System;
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
            
            
            // Include : une cible morte s'est desactivee en tombant, et c'est
            // precisement son etat qu'il faut remettre a zero.
            var towers = FindObjectsByType<Tower>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var tower in towers)
            {
                if (tower.State != null) tower.State.Reset();
                tower.gameObject.SetActive(true);
            }

            if(SceneManager.GetActiveScene().name != _gameSceneName)
            {
                SceneManager.LoadScene(_gameSceneName);
            }

        }

        public void GoToScene(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}
