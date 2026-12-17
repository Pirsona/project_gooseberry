using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CarMovement), typeof(CarPathView), typeof(CarCargoHolder))]
[RequireComponent(typeof(Rigidbody), typeof(CarVisualEffects))]
public class Car : MonoBehaviour
{
    private CarMovement _movement;
    private CarPathView _pathView;
    private CarCargoHolder _cargoHolder;
    private CarVisualEffects _visualEffects;
    
    public bool IsDriving { get; private set; }
    public bool IsParked { get; private set; }
    public bool IsParking { get; private set; }
    
    public CargoType CargoType => _cargoHolder.AllowedType;
    public bool CanInteract => !IsDriving && !IsParking && !IsParked;
    public int CargoCount => _cargoHolder.CarriedCount;
    
    public event Action<int> CargoCountChanged;
    
    private void Awake()
    {
        _movement = GetComponent<CarMovement>();
        _pathView = GetComponent<CarPathView>();
        _cargoHolder = GetComponent<CarCargoHolder>();
        _visualEffects = GetComponent<CarVisualEffects>();
    }

    private void OnEnable()
    {
        _cargoHolder.ChangedCargoCount += HandleCargoCountChanged;
        _movement.PositionUpdated += HandlePositionUpdate;
    }

    private void OnDisable()
    {
        _cargoHolder.ChangedCargoCount -= HandleCargoCountChanged;   
    }

    public void AddPathPoint(Vector3 position)
    {
        _pathView.AddPathPoint(position);
    }

    public void StartDrawing()
    {
        _pathView.ClearPath();
        _pathView.AddPathPoint(transform.position);
        _visualEffects.PlaySelected();
    }

    public void StartDriving()
    {
        Vector3[] path = _pathView.GetPath();

        if (path.Length > 1)
        {
            IsDriving = true;
            
            _pathView.InitializePathView(path);
            _movement.MoveAlongPath(path, OnPathFinished);
            _visualEffects.PlayDriving();
        }
    }
    
    public void ParkAt(Vector3 parkingPosition, Action onCompleted)
    {

        if (IsParked || IsParking)
            return;
        
        _movement.StopDriving();
        
        IsDriving = false;
        IsParking = true;
        
        _pathView.ClearPath();
        
        _movement.MoveToPosition(parkingPosition, () => { OnParkingCompleted(); onCompleted?.Invoke(); });
    }

    public bool TryTakeCargoForDelivery(CargoType requiredType, int requiredCount, out List<Cargo> deliveredCargo)
    { 
        return _cargoHolder.TryTakeCargoForDelivery(requiredType,requiredCount,out deliveredCargo);
    }
    
    public void Crash()
    {
        _visualEffects.PlayCollision();
        _movement.StopDriving();
        _pathView.ClearPath();
        IsDriving = false;
    }
    
    public bool TryGetLastPathPoint(out Vector3 lastPoint)
    {
        return _pathView.TryGetLastPoint(out lastPoint);
    }

    private void OnPathFinished()
    {
      IsDriving = false;
      _pathView.ClearPath();
      _visualEffects.PlayStop();
    }
    
    private void OnParkingCompleted()
    {
        IsParking = false;
        IsParked = true;
        _visualEffects.PlayStop();
    }

    private void HandleCargoCountChanged()
    {
        CargoCountChanged?.Invoke(CargoCount);
    }
    
    private void HandlePositionUpdate(Vector3 position)
    {
       _pathView.UpdatePathProgress(position);
    }
}