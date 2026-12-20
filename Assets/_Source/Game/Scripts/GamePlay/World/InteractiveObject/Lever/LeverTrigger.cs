using System;
using UnityEngine;

public class LeverTrigger : MonoBehaviour
{
    public event Action CarExitLever;
    
    private void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out Car car))
        {
            CarExitLever?.Invoke();
        }
    }
}