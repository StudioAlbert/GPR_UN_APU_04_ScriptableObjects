using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Une cible. Elle s'inscrit d'elle-même dans la liste des cibles debout, et
    /// retient sa destruction dans un asset pour la retrouver au retour de la boutique.
    /// </summary>
    public class Tower : MonoBehaviour
    {
        [Header("Identité partagée")]
        [SerializeField, Tooltip("L'asset qui identifie cette cible d'une scène à l'autre.")]
        private TowerId _id;

        [Header("Listes partagées")]
        [SerializeField] private TowerSet _standingTowers;
        [SerializeField] private TowerIdSet _destroyedTowers;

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

        public TowerId Id => _id;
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

            // Déjà détruite avant de passer par la boutique ? On repart dans cet état.
            if (_destroyedTowers != null && _id != null && _destroyedTowers.Contains(_id))
            {
                Collapse(playEffect: false);
            }
        }

        public void TakeDamage(int amount)
        {
            if (!IsStanding) return;

            _health = Mathf.Max(0, _health - amount);
            if (_health > 0) return;

            if (_destroyedTowers != null && _id != null)
            {
                _destroyedTowers.Add(_id);
            }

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
    }
}
