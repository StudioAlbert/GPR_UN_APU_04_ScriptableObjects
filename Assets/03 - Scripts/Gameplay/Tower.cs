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

        [Header("Listes partagées")]
        [SerializeField] private TowerSet _standingTowers;
        
        [Header("Récompense")]
        [SerializeField, Tooltip("Le même asset que celui où les tourelles puisent pour recharger.")]
        private IntVariable _gold;
        [SerializeField, Min(0), Tooltip("Or versé à la destruction.")]
        private int _reward = 30;

        [Header("Réglages")]
        [SerializeField, Min(1)] private int _maxHealth = 60;
        [SerializeField, Tooltip("Joué à la destruction ; détaché pour survivre à la disparition de la cible.")]
        private ParticleSystem _collapseEffect;

        private int _health;

        public string Key => _key;
        public int Health => _health;
        public int MaxHealth => _maxHealth;
        public bool IsStanding => _health > 0;

        // La cible entre et sort de la liste toute seule : personne n'a besoin
        // d'un FindObjectsByType, et les cibles apparues en cours de partie comptent.
        private void OnEnable()
        {
            if (_standingTowers != null) _standingTowers.Add(this);
        }

        private void OnDisable()
        {
            if (_standingTowers != null) _standingTowers.Remove(this);
        }

        private void Start()
        {
            _health = _maxHealth;

            if (string.IsNullOrEmpty(_key))
            {
                Debug.LogWarning($"{name} : aucune clé, sa destruction ne survivra pas au changement de scène.", this);
                return;
            }

            // Déjà détruite avant de passer par la boutique ? On repart dans cet état.
            // if (_destroyedTowers != null && _destroyedTowers.Contains(_key))
            // {
            //     Collapse(playEffect: false);
            // }
        }

        public void TakeDamage(int amount)
        {
            if (!IsStanding) return;

            _health = Mathf.Max(0, _health - amount);
            if (_health > 0) return;

            // if (_destroyedTowers != null && !string.IsNullOrEmpty(_key))
            // {
            //     _destroyedTowers.Add(_key);
            // }

            // La cible verse l'or dans le même asset que celui où les tourelles
            // puisent pour recharger : ni l'une ni les autres ne se connaissent.
            if (_gold != null)
            {
                _gold.Add(_reward);
            }

            Collapse(playEffect: true);
        }

        private void Collapse(bool playEffect)
        {
            _health = 0;

            if (playEffect && _collapseEffect != null)
            {
                // Détaché avant de désactiver la cible, sinon l'effet s'éteint avec elle.
                _collapseEffect.transform.SetParent(null, worldPositionStays: true);
                _collapseEffect.Play();
            }

            gameObject.SetActive(false);   // OnDisable retire la cible de la liste.
        }

#if UNITY_EDITOR
        /// <summary>
        /// La clé se remplit à l'ouverture de la scène et à chaque passage dans
        /// l'Inspector. Deux pièges à éviter, d'où les deux cas ci-dessous.
        /// </summary>
        private void OnValidate()
        {
            // 1. Le prefab ne porte pas de clé : partagée par toutes ses instances,
            //    elle les confondrait. On la vide s'il en a hérité une.
            if (PrefabUtility.IsPartOfPrefabAsset(this) || PrefabStageUtility.GetPrefabStage(gameObject) != null)
            {
                if (string.IsNullOrEmpty(_key)) return;

                _key = string.Empty;
                EditorUtility.SetDirty(this);
                return;
            }

            // 2. Dupliquer une cible (Ctrl+D) copie aussi sa clé : il en faut une neuve.
            if (string.IsNullOrEmpty(_key) || HasTwin())
            {
                _key = System.Guid.NewGuid().ToString("N");
                EditorUtility.SetDirty(this);
            }
        }

        private bool HasTwin()
        {
            foreach (var other in FindObjectsByType<Tower>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (other != this && other._key == _key) return true;
            }

            return false;
        }
#endif
    }
}
