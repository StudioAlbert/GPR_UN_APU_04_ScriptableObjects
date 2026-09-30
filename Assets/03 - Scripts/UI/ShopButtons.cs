using System;
using Turrets;
using UnityEngine;
using UnityEngine.UIElements;

public class ShopButtons : MonoBehaviour
{
    [Header("Navigation")]
    
    [SerializeField] private RunController _run;
    [SerializeField] private string _gameSceneName = "Game";

    private Button _buyButton;
    
    private void OnEnable()
    {
        
        var root = GetComponent<UIDocument>().rootVisualElement;
        
        _buyButton = root.Q<Button>("buy");
        // if (_buyButton != null) _buyButton.clicked += Buy;

        var back = root.Q<Button>("back");
        if (back != null) back.clicked += () => _run?.GoToScene(_gameSceneName);
        
    }

    private void Buy()
    {
        throw new NotImplementedException();
    }
}