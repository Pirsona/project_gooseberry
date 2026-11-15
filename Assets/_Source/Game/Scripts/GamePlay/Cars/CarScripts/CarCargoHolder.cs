using System.Collections.Generic;
using UnityEngine;

public class CarCargoHolder : MonoBehaviour
{
    [SerializeField] private CargoType _allowedType;
    [SerializeField] private Transform _cargoAnchor;
    [SerializeField] private int _maxCapacity = 5;
    [SerializeField] private float _stackStepyY = 0.5f;
    
    private readonly List<Cargo> _carriedCargos = new List<Cargo>();
    
    public CargoType AllowedType => _allowedType;
    
    public void TryAddCargo(Cargo pickedCargo)
    {
        if(pickedCargo.IsCollected || pickedCargo.CargoType != _allowedType || _carriedCargos.Count >= _maxCapacity)
            return;

        PickUpCargo(pickedCargo);
    }

    private void PickUpCargo(Cargo pickedCargo) 
    {
        float cargoHigh = _carriedCargos.Count * _stackStepyY;
            
        pickedCargo.MarkCollided();
        pickedCargo.transform.SetParent(_cargoAnchor);
        pickedCargo.transform.localPosition = new Vector3(0f, cargoHigh, 0f);
        pickedCargo.transform.localRotation = Quaternion.identity;
            
        _carriedCargos.Add(pickedCargo);
    }

    public List<Cargo> UnloadAllCArgo()
    {
        if (_carriedCargos.Count == 0)
        {
            return new List<Cargo>();
        }
        
        List<Cargo> unloadedCargos = new List<Cargo>(_carriedCargos);
        _carriedCargos.Clear();
        
        return unloadedCargos;
    }
}