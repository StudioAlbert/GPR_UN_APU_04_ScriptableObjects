using System.Collections.Generic;
using UnityEngine;

namespace Turrets
{
    /// <summary>
    /// Une liste tenue à jour par ceux qui y entrent et en sortent, au lieu d'être
    /// reconstruite par un <c>FindObjectsByType</c> au démarrage.
    /// </summary>
    /// <remarks>
    /// La classe est générique et abstraite : Unity ne sait créer un asset que
    /// depuis une classe concrète, d'où <see cref="TowerSet"/> et
    /// <see cref="DestroyedTowerKeys"/> qui n'ajoutent rien d'autre qu'un nom.
    /// </remarks>
    public abstract class RuntimeSet<T> : ScriptableObject
    {
        // Jamais sérialisé : le contenu est celui de la partie en cours.
        [System.NonSerialized] private readonly List<T> items = new();

        public IReadOnlyList<T> Items => items;
        public int Count => items.Count;

        public void Add(T item)
        {
            if (item == null || items.Contains(item)) return;

            items.Add(item);
        }

        public void Remove(T item) => items.Remove(item);

        public bool Contains(T item) => items.Contains(item);

        public void Clear() => items.Clear();
    }
}
