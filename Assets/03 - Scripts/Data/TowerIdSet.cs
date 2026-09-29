using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Les cibles détruites, retenues par leur <see cref="TowerId"/>.
    /// C'est ce qui survit au passage Jeu → Boutique → Jeu : la liste ne contient
    /// que des assets, jamais des objets de scène.
    /// </summary>
    [CreateAssetMenu(menuName = "Turrets/Shared/Tower Id Set (détruites)", fileName = "DestroyedTowers")]
    public class TowerIdSet : RuntimeSet<TowerId>
    {
    }
}
