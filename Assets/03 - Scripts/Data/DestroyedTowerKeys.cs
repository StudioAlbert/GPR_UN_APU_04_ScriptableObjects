using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Les cibles détruites, retenues par leur clé.
    /// C'est ce qui survit au passage Jeu → Boutique → Jeu : la liste ne contient
    /// que des chaînes, jamais des objets de scène — ceux-là sont détruits avec
    /// leur scène, et ceux de la scène rechargée sont de nouvelles instances.
    /// </summary>
    [CreateAssetMenu(menuName = "Turrets/Shared/Destroyed Tower Keys (détruites)", fileName = "DestroyedTowers")]
    public class DestroyedTowerKeys : RuntimeSet<string>
    {
    }
}
