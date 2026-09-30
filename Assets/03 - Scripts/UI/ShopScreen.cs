using UnityEngine;
using UnityEngine.UIElements;

namespace Turrets
{
    /// <summary>
    /// La boutique. Elle ne connaît aucune tourelle : elle écrit dans les mêmes
    /// assets que le jeu, et c'est tout ce qu'il faut pour que l'achat se voie
    /// dans la scène suivante.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class ShopScreen : MonoBehaviour
    {
        [Header("Modèle — les assets partagés")]
        [SerializeField] private IntVariable _gold;
        [SerializeField] private IntVariable _timeLeft;

        private Label _goldLabel;
        private Label _timeLabel;
        private Label _offerLabel;
        private Label _noteLabel;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            _goldLabel = root.Q<Label>("gold");
            _timeLabel = root.Q<Label>("time");
            _offerLabel = root.Q<Label>("offer");
            _noteLabel = root.Q<Label>("note");

            Refresh();
        }

        
        private void Note(string message)
        {
            if (_noteLabel != null) _noteLabel.text = message;
        }

        private void Refresh()
        {
            if (_gold != null && _goldLabel != null) _goldLabel.text = _gold.Value.ToString();
            if (_timeLeft != null && _timeLabel != null) _timeLabel.text = _timeLeft.Value.ToString();
            
        }
    }
}
