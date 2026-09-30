using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Les cibles encore debout dans la scène. Chacune s'y inscrit dans
    /// <c>OnEnable</c> et s'en retire dans <c>OnDisable</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Turrets/Shared/Tower Set (debout)", fileName = "StandingTowers")]
    public class TowerSet : RuntimeSet<TowerState>
    {
    }
}
