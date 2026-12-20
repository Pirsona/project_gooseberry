using System;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private PressurePlateView _pressurePlateView;
    
    public event Action PlatePress;
    public event Action PlateUnpress;
    
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Car car))
        {
            Press();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Car car))
        {
            
            Unpress();
        }
            
    }

    private void Press()
    {
        PlatePress?.Invoke();
        _pressurePlateView.Down();
    }
    
    private void Unpress()
    {
        PlateUnpress?.Invoke();
        _pressurePlateView.Up();
    }
}
