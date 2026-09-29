using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// L'identité d'une cible, sous forme d'asset. Un objet de scène disparaît au
    /// changement de scène ; cet asset, non — c'est lui qu'on peut retenir.
    /// </summary>
    [CreateAssetMenu(menuName = "Turrets/Shared/Tower Id", fileName = "TowerId")]
    public class TowerId : ScriptableObject
    {
        [SerializeField] private string displayName = "Cible";

        public string DisplayName => displayName;
    }
}
