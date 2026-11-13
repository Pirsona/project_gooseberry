using System;
using UnityEngine;

public class PathDrawerSystem : IPathDrawer
{
    private readonly IInputProvider _inputProvider;
    private readonly Camera _camera;
    private readonly LayerMask _groundLayer;
    private Car _selectedCar;
    private bool _isDrawing;
    
    public PathDrawerSystem(IInputProvider inputProvider, Camera camera, LayerMask groundLayer)
    {
        _inputProvider = inputProvider;
        _camera = camera;
        _groundLayer = groundLayer;
        
        _inputProvider.OnPointerDown += HandlePointerDown;
        _inputProvider.OnPointerUp += HandlePointerUp;
    }

    private void HandlePointerDown()
    {
        Vector2 screenPosition = _inputProvider.GetPointerPosition();
        Ray ray = _camera.ScreenPointToRay(screenPosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.TryGetComponent<Car>(out Car car))
            {
                if(car.IsDriving)
                return;
                
                _selectedCar = car;
                _isDrawing = true;
                _selectedCar.ClearPathPoints();
            }
        }
    }

    private void HandlePointerUp()
    {
        if (_isDrawing && _selectedCar != null)
        {
            _selectedCar.StartDriving();
        }
        _isDrawing = false;
        _selectedCar = null;
    }
    
    public void Cleanup()
    {
        _inputProvider.OnPointerDown -= HandlePointerDown;
        _inputProvider.OnPointerUp -= HandlePointerUp;
    }

    public void Tick()
    {
        if(!_isDrawing || _selectedCar == null)
            return;
        
        Vector3 screenPosition = _inputProvider.GetPointerPosition();
        Ray ray = _camera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _groundLayer))
        {
            _selectedCar.AddPathPoint(hit.point);
        }
    }
}