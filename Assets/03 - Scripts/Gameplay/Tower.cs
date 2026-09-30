using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Turrets
{
    /// <summary>
    /// Une cible. Elle s'inscrit d'elle-même dans la liste des cibles debout, et
    /// retient sa destruction dans un asset pour la retrouver au retour de la boutique.
    /// </summary>
    public class Tower : MonoBehaviour
    {
        // L'objet de scène disparaît au changement de scène ; cette clé, sérialisée
        // avec la scène, le retrouve. Remplie toute seule : rien à assigner à la main,
        // rien à oublier. Repliée dans l'Inspector, visible en mode Debug.
        [SerializeField, HideInInspector] private string _key;

        [Header("Listes partagées")] [SerializeField]
        private TowerSet _standingTowers;

        [Header("Récompense")] [SerializeField, Tooltip("Le même asset que celui où les tourelles puisent pour recharger.")]
        private IntVariable _gold;

        [SerializeField, Min(0), Tooltip("Or versé à la destruction.")]
        private int _reward = 30;

        [Header("Réglages")] [SerializeField, Min(1)]
        private int _maxHealth = 60;

        [SerializeField, Tooltip("Joué à la destruction ; détaché pour survivre à la disparition de la cible.")]
        private ParticleSystem _collapseEffect;

        [Header("State")] [SerializeField]
        private TowerState _state;

        public TowerState State => _state;
        public int MaxHealth => _maxHealth;

        private void OnValidate()
        {
            // if (_state == null)
            // {
            //     _state = ScriptableObject.CreateInstance<TowerState>();
            //     AssetDatabase.CreateAsset(_state, $"Assets/08 - Settings/ScriptableObjects/TowerStates/{gameObject.name}.asset");
            //     AssetDatabase.SaveAssets();
            // }

        }

        // La cible entre et sort de la liste toute seule : personne n'a besoin
        // d'un FindObjectsByType, et les cibles apparues en cours de partie comptent.
        private void OnEnable()
        {

            // if (_state == null)
            // {
            //     _state = ScriptableObject.CreateInstance<TowerState>();
            //     AssetDatabase.CreateAsset(_state, $"Assets/08 - Settings/ScriptableObjects/TowerStates/{gameObject.name}.asset");
            //     AssetDatabase.SaveAssets();
            // }

            if (_standingTowers != null) _standingTowers.Add(_state);
            if (_state.IsDead) Collapse(false);
        }

        private void OnDisable()
        {
            if (_standingTowers != null) _standingTowers.Remove(_state);
        }

        private void Start()
        {
            _state.Health = _maxHealth;

            if (string.IsNullOrEmpty(_key))
            {
                Debug.LogWarning($"{name} : aucune clé, sa destruction ne survivra pas au changement de scène.", this);
                return;
            }

        }

        public void TakeDamage(int amount)
        {
            if (_state.IsDead) return;

            _state.Health = Mathf.Max(0, _state.Health - amount);
            if (_state.Health > 0) return;

            // La cible verse l'or dans le même asset que celui où les tourelles
            // puisent pour recharger : ni l'une ni les autres ne se connaissent.
            if (_gold != null)
            {
                _gold.Add(_reward);
            }

            Collapse(true);
        }

        private void Collapse(bool playEffect)
        {
            _state.Health = 0;
            _state.IsDead = true;

            if (playEffect && _collapseEffect != null)
            {
                // Détaché avant de désactiver la cible, sinon l'effet s'éteint avec elle.
                _collapseEffect.transform.SetParent(null, worldPositionStays: true);
                _collapseEffect.Play();
            }

            gameObject.SetActive(false); // OnDisable retire la cible de la liste.
        }

#if UNITY_EDITOR
        [ContextMenu("Créer l'état manquant")]
        private void CreateMissingState()
        {
            if (_state != null)
            {
                Debug.Log($"{name} a déjà un état.", this);
                return;
            }

            const string folder = "Assets/08 - Settings/ScriptableObjects/TowerStates";
            if (!AssetDatabase.IsValidFolder(folder))
            {
                Debug.LogError($"Dossier absent : {folder}", this);
                return;
            }

            var state = ScriptableObject.CreateInstance<TowerState>();
            AssetDatabase.CreateAsset(state, AssetDatabase.GenerateUniqueAssetPath($"{folder}/{name}.asset"));

            Undo.RecordObject(this, "Créer l'état de la cible");
            _state = state;
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }
#endif
    }
}
