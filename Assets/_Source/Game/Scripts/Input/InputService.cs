using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class InputService : IInputProvider
{
    public event Action OnPointerDown;
    public event Action OnPointerUp;
    
    private readonly GameInput _gameInput;

    public InputService()
    {
        _gameInput = new GameInput();
        
        _gameInput.Enable();
        _gameInput.Gameplay.PointerContact.started += HandlePointerDown;
        _gameInput.Gameplay.PointerContact.canceled += HandlePointerUp;
    }
    
    private void HandlePointerDown(InputAction.CallbackContext ctx)
    {
        OnPointerDown?.Invoke();
    }

    private void HandlePointerUp(InputAction.CallbackContext ctx)
    {
        OnPointerUp?.Invoke();
    }

    public Vector2 GetPointerPosition()
    {
        return _gameInput.Gameplay.PointerPosition.ReadValue<Vector2>();
    }
    
    public void Cleanup()
    {
        _gameInput.Gameplay.PointerContact.started -= HandlePointerDown;
        _gameInput.Gameplay.PointerContact.canceled -= HandlePointerUp;
        _gameInput.Disable();
    }
}