using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private PressurePlateView _pressurePlateView;

    
    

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
        _pressurePlateView.Down();
    }
    
    private void Unpress()
    {
        _pressurePlateView.Up();
    }
}
