using UnityEngine;
using UnityEngine.InputSystem;

public class Clicker : MonoBehaviour
{
    [SerializeField] private GameObject _pointerFeedback;

    private Vector3 _pointerPosition;
    private GameObject _objectPointed;
    private bool _touched;
    private bool _leftButtonPressed;
    private bool _leftButtonReleased;
    private Camera _mainCamera;

    public Vector3 PointerPosition => _pointerPosition;
    public GameObject ObjectPointed => _objectPointed;
    public bool LeftButtonPressed => _leftButtonPressed;
    public bool LeftButtonReleased => _leftButtonReleased;

    public bool Touched => _touched;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        var ray = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        _touched = Physics.Raycast(ray, out var hit);
        if (_touched)
        {
            _pointerPosition = hit.point;
            _objectPointed = hit.collider.gameObject;
        }
        else
        {
            _objectPointed = null;
        }
        
        _leftButtonPressed = Mouse.current.leftButton.isPressed;
        _leftButtonReleased = Mouse.current.leftButton.wasReleasedThisFrame;
        
        // Feedback ----------------------------------------------------------
        _pointerFeedback.transform.position = _pointerPosition;
        _pointerFeedback.SetActive(_touched);
        
    }
}