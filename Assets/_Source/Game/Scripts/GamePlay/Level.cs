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
    
    public event Action LevelCompleted;

    private void OnEnable()
    {
        _totalZonesCount = 0;
        _allCars.Clear();
        _completedZones.Clear();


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

    private void OnDisable()
    {
        foreach (SortingZone zone in _sortingZones)
        {
            if (zone == null)
                continue;
            
            zone.ZoneCompleted -= HandleZonesCompleted;
        }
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