using System;
using System.Collections.Generic;
using UnityEngine;

public class CarCargoHolder : MonoBehaviour
{
    [SerializeField] private CargoType _allowedType;
    [SerializeField] private Transform _cargoAnchor;
    [SerializeField] private int _maxCapacity = 20;
    [SerializeField] private float _stackStepY = 0.5f;
    
    private readonly List<Cargo> _carriedCargos = new List<Cargo>();

    public int CarriedCount => _carriedCargos.Count;
    
    public event Action ChangedCargoCount;
    
    public CargoType AllowedType => _allowedType;
    
    public bool TryAddCargo(Cargo pickedCargo)
    {
        if(pickedCargo == null || pickedCargo.IsCollected || pickedCargo.CargoType != _allowedType || _carriedCargos.Count >= _maxCapacity)
            return false;

        PickUpCargo(pickedCargo);
        return true;
    }
    public bool TryTakeCargoForDelivery(CargoType requiredType, int requiredCount, out List<Cargo> deliveredCargo)
    {
        deliveredCargo = new List<Cargo>();
        
        if(requiredType != _allowedType || requiredCount <= 0 || _carriedCargos.Count != requiredCount)
            return false;
        
        deliveredCargo = new List<Cargo>(_carriedCargos);
       
        ClearCargos();
        
        return true;
    }
    
    private void PickUpCargo(Cargo pickedCargo) 
    {
        float cargoHigh = _carriedCargos.Count * _stackStepY;
            
        pickedCargo.MarkCollected();
        pickedCargo.transform.SetParent(_cargoAnchor);
        pickedCargo.transform.localPosition = new Vector3(0f, cargoHigh, 0f);
        pickedCargo.transform.localRotation = Quaternion.identity;
        
        _carriedCargos.Add(pickedCargo);
        
        ChangedCargoCount?.Invoke();
    }
    
    private void ClearCargos()
    {
        foreach (Cargo cargo in _carriedCargos)
        {
            cargo.transform.SetParent(null, true);
        }
        
        _carriedCargos.Clear();
    }
}