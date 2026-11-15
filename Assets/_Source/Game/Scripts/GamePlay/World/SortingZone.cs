using System;
using System.Collections.Generic;
using UnityEngine;

public class SortingZone : MonoBehaviour
{
    [SerializeField] private CargoType _zoneType;
    
    public event Action<Cargo> CargoDelivered;

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out CarCargoHolder holder))
        {
            if (holder.AllowedType == _zoneType)
            {
              List<Cargo> unloadCargo = holder.UnloadAllCArgo();

              foreach (Cargo item in unloadCargo)
              {
                  CargoDelivered?.Invoke(item);
                  Destroy(item.gameObject);
                  Debug.Log("Доставлен:" + item.name);
              }
            }
        }
    }
}