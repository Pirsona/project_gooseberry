using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverDoorController : MonoBehaviour
{
    [SerializeField] private Door _door;
    [SerializeField] private Lever _lever;

    private void OnEnable()
    {
        _lever.StateChanged += ChangeDoorState;
    }

    private void OnDisable()
    {
        _lever.StateChanged -= ChangeDoorState;
    }

private void ChangeDoorState(bool isActivate)
    {
        if (isActivate)
        {
            _door.Open();
        }
        else
        {
            _door.Close();
        }
    }
}
