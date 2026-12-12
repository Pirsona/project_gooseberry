using System;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private SortingZone[] _sortingZones;
    [SerializeField] private Car[] _cars;
    
    private readonly HashSet<SortingZone> _completedZones = new HashSet<SortingZone>();
    private readonly HashSet<Car> _allCars = new HashSet<Car>();

    private int _totalZonesCount = 0;
    private bool _hasStarted;
    
    public event Action LevelCompleted;

    private void Start()
    {
        _hasStarted = true;
        InitializeLevel();
    }

    private void OnEnable()
    {
        if (!_hasStarted)
            return;
        
        InitializeLevel();
    }
    
    private void OnDisable()
    {
        ClearLevel();
    }
    
    private void InitializeLevel()
    {
        _totalZonesCount = 0;
        
        foreach (SortingZone zone in _sortingZones)
        {
            if (zone == null)
                continue;

            _totalZonesCount++;
            
            zone.ZoneCompleted += HandleZonesCompleted;
            
            foreach (Car car in _cars)
            {
                if (car == null)
                    continue;
                
                if(zone.ZoneType != car.CargoType)
                    continue;
                
                if (!_allCars.Add(car))
                    continue;
                
                zone.ConnectWithCar(car);
                break;
            }
        }
    }

    private void ClearLevel()
    {
        if (_sortingZones != null)
        {
            foreach (SortingZone zone in _sortingZones)
            {
                if (zone == null)
                    continue;

                zone.ZoneCompleted -= HandleZonesCompleted;
                zone.DisconnectFromCar();
            }
        }
                
        _totalZonesCount = 0;
        _allCars.Clear();
        _completedZones.Clear();
    }
    
    private void HandleZonesCompleted(SortingZone completedZone)
    {
        if(completedZone == null)
            return;

        if (!_completedZones.Add(completedZone))
            return;
        
        if(_totalZonesCount <= 0)
            return;
        
        if(_totalZonesCount == _completedZones.Count) 
            LevelCompleted?.Invoke();
    }
}