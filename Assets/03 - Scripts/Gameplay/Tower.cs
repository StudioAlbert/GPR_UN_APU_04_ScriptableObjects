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
        private TowerId id;

        [Header("Listes partagées")]
        [SerializeField] private TowerSet _standingTowers;
        [SerializeField] private TowerIdSet _destroyedTowers;

        [Header("Récompense")]
        [SerializeField, Tooltip("Le même asset que celui où les tourelles puisent pour recharger.")]
        private IntVariable gold;
        [SerializeField, Min(0), Tooltip("Or versé à la destruction.")]
        private int reward = 30;

        [Header("Réglages")]
        [SerializeField, Min(1)] private int maxHealth = 60;
        [SerializeField, Tooltip("Joué à la destruction ; détaché pour survivre à la disparition de la cible.")]
        private ParticleSystem collapseEffect;

        private int health;

        public TowerId Id => id;
        public int Health => health;
        public int MaxHealth => maxHealth;
        public bool IsStanding => health > 0;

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
            health = maxHealth;

            // Déjà détruite avant de passer par la boutique ? On repart dans cet état.
            if (_destroyedTowers != null && id != null && _destroyedTowers.Contains(id))
            {
                Collapse(playEffect: false);
            }
        }

        public void TakeDamage(int amount)
        {
            if (!IsStanding) return;

            health = Mathf.Max(0, health - amount);
            if (health > 0) return;

            if (_destroyedTowers != null && id != null)
            {
                _destroyedTowers.Add(id);
            }

            // La cible verse l'or dans le même asset que celui où les tourelles
            // puisent pour recharger : ni l'une ni les autres ne se connaissent.
            if (gold != null)
            {
                gold.Add(reward);
            }

            Collapse(playEffect: true);
        }

        private void Collapse(bool playEffect)
        {
            health = 0;

            if (playEffect && collapseEffect != null)
            {
                // Détaché avant de désactiver la cible, sinon l'effet s'éteint avec elle.
                collapseEffect.transform.SetParent(null, worldPositionStays: true);
                collapseEffect.Play();
            }

            gameObject.SetActive(false);   // OnDisable retire la cible de la liste.
        }
    }
}
