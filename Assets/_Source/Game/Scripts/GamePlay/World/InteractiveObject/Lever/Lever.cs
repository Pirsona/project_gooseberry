using System;
using UnityEngine;

public class Lever : MonoBehaviour
{
    [SerializeField] private LeverTrigger _trigger;
    [SerializeField] private LeverVisual _visual;

    private bool _activate = false;

    public event Action<bool> StateChanged;
    
    private void OnEnable()
    {
        _trigger.CarExitLever += SetActivate;
    }

    private void OnDisable()
    {
        _trigger.CarExitLever -= SetActivate;
    }
    
    private void SetActivate()
    {
        if (_activate)
        {
            Deactivate();
        }
        else
        {
            Activate();
        }
    }

    private void Activate()
    {
        _activate = true;
        StateChanged?.Invoke(_activate);
        _visual.SetOn();
    }

    private void Deactivate()
    {
        _activate = false;
        StateChanged?.Invoke(_activate);
        _visual.SetOff();
    }
}