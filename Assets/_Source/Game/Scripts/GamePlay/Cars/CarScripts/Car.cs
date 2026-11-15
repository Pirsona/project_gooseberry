using UnityEngine;

[RequireComponent(typeof(CarMovement), typeof(CarPathView), typeof(CarCargoHolder))]
[RequireComponent(typeof(Rigidbody))]
public class Car : MonoBehaviour
{
    private CarMovement _movement;
    private CarPathView _pathView;
    private CarCargoHolder _cargoHolder;

    public bool IsDriving { get; private set; }


    private void Awake()
    {
        _movement = GetComponent<CarMovement>();
        _pathView = GetComponent<CarPathView>();
        _cargoHolder = GetComponent<CarCargoHolder>();
    }

    public void AddPathPoint(Vector3 position)
    {
        _pathView.AddPathPoint(position);
    }

    public void StartDrawing()
    {
        _pathView.ClearPath();
        _pathView.AddPathPoint(transform.position);
    }

    public void StartDriving()
    {
        Vector3[] path = _pathView.GetPath();

        if (path.Length > 1)
        {
            IsDriving = true;
            _movement.MoveAlongPath(path, OnPathFinished);
        }
    }

    public void Crash()
    {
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
    }
}
