using System;
using System.Collections.Generic;
using UnityEngine;

public class SortingZone : MonoBehaviour
{
    [SerializeField] private ZoneProgressView _zoneProgress;
    [SerializeField] private int _requiredCargoCount;
    [SerializeField] private CargoType _zoneType;
    [SerializeField] private Transform _dropPoint;
    [SerializeField] private Transform _parkingPoint;

    private Car _car;
    private bool _isProcessing;

    public CargoType ZoneType => _zoneType;
    public int RequiredCount { get; private set; }
    public bool IsCompleted { get; private set; }

    public event Action<SortingZone> ZoneCompleted;

    private void Awake()
    {
        Initialize();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (IsCompleted || _isProcessing)
            return;

        if (!other.TryGetComponent(out Car car))
            return;
        
        if(car != _car)
            return;
        
        if (!_car.TryTakeCargoForDelivery(_zoneType, RequiredCount, out List<Cargo> deliveredCargo))
            return;

        _isProcessing = true;
        
        foreach (Cargo cargo in deliveredCargo)
        {
            cargo.transform.SetParent(_dropPoint);
            cargo.transform.localPosition = Vector3.zero;
            cargo.transform.localRotation = Quaternion.identity;
        }
        
        _car.ParkAt(_parkingPoint.position, OnCarParked);
        
    }

    public void ConnectWithCar(Car car)
    {
        if (car == null)
            return;

        if (_car != null)
            return;

        _car = car;

        _car.CargoCountChanged +=  UpdateCargoCount;
        
        UpdateCargoCount(_car.CargoCount);
    }

    private void UpdateCargoCount(int carCargoCount)
    {
        if(_zoneProgress == null)
            return;
        
        _zoneProgress.UpdateVisualText(carCargoCount, RequiredCount);
    }

    public void DisconnectFromCar()
    {
        if (_car == null)
            return;
        
        _car.CargoCountChanged -= UpdateCargoCount;
        _car = null;
    }

    private void OnCarParked()
    {
        IsCompleted = true;
        _isProcessing = false;

        ZoneCompleted?.Invoke(this);
    }

    private void Initialize()
    {
        RequiredCount = _requiredCargoCount;
        IsCompleted = false;
        _isProcessing = false;
        
        UpdateCargoCount(0);
    }
    
    
}