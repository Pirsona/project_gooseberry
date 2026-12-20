using UnityEngine;

public class PathDrawerSystem : IPathDrawer
{
    private readonly IInputProvider _inputProvider;
    private readonly Camera _camera;
    private readonly LayerMask _groundLayer;
    private readonly LayerMask _obstacleLayer;
    private readonly LayerMask _colorDoorLayer;
    
    private PathValidator _validator;
    private Car _selectedCar;
    private bool _isDrawing;
    private bool _isActive = false;
    
    
    public PathDrawerSystem(IInputProvider inputProvider, Camera camera, LayerMask groundLayer, LayerMask obstacleLayer, LayerMask colorDoorLayer)
    {
        _inputProvider = inputProvider;
        _camera = camera;
        _groundLayer = groundLayer;
        _obstacleLayer = obstacleLayer;
        _colorDoorLayer = colorDoorLayer;
        _validator = new PathValidator(_obstacleLayer,_colorDoorLayer);
        
        _inputProvider.OnPointerDown += HandlePointerDown;
        _inputProvider.OnPointerUp += HandlePointerUp;
    }
    
    public void Cleanup()
    {
        _inputProvider.OnPointerDown -= HandlePointerDown;
        _inputProvider.OnPointerUp -= HandlePointerUp;
    }

    public void Tick()
    {
        if(!_isActive)
            return;
        
        if(!_isDrawing || _selectedCar == null)
            return;
        
        LayerMask combinedMask = _groundLayer | _obstacleLayer;
        Vector3 screenPosition = _inputProvider.GetPointerPosition();
        Ray ray = _camera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, combinedMask))
        {
            if (_obstacleLayer.Contains(hit.collider.gameObject.layer))
                return;
            
            if (_selectedCar.TryGetLastPathPoint(out Vector3 lastPoint))
            {
                Vector3 start = lastPoint + Vector3.up * 0.3f;
                Vector3 end = hit.point + Vector3.up * 0.3f;

                if (!_validator.CanDrawSegment(start, end, _selectedCar.CargoType))
                    return;
            }
            
            _selectedCar.AddPathPoint(hit.point);
        }
    }

    public void Enable()
    {
        _isActive = true;
    }

    public void Disable()
    {
       _isActive = false;
       
       ResetDrawing();
    }
    
    private void HandlePointerDown()
    {
        if(!_isActive)
            return;
                       
        if(_isDrawing)
            return;

        Vector2 screenPosition = _inputProvider.GetPointerPosition();
        Ray ray = _camera.ScreenPointToRay(screenPosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.TryGetComponent<Car>(out Car car))
            {
                if(!car.CanInteract)
                    return;
                _selectedCar = car;
                _isDrawing = true;
                _selectedCar.StartDrawing();
            }
        }
    }

    private void HandlePointerUp()
    {
        if (_isDrawing && _selectedCar != null)
        {
            _selectedCar.StartDriving();
        } 
        ResetDrawing();
    }
    
    private void ResetDrawing()
    {
        _isDrawing = false;
        _selectedCar = null;
    }
}