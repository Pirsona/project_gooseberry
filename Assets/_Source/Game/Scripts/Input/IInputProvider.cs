using System;
using UnityEngine;

public interface IInputProvider
{
    event Action OnPointerDown;
    event Action OnPointerUp;
    
    Vector2 GetPointerPosition();

    void Cleanup();
}
