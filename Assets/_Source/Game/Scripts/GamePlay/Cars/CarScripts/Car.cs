using System;
using UnityEngine;

public class Car : MonoBehaviour
{
    [SerializeField] private CarPathView _pathView;
    [SerializeField] private CarMovement _movement;
    
    public bool IsDriving { get; private set; }
    
    public void AddPathPoint(Vector3 position)
    {
        _pathView.AddPathPoint(position);
    }

    public void ClearPathPoints()
    {
        _pathView.ClearPath();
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
    
    private void OnPathFinished()
    {
      IsDriving = false;
      _pathView.ClearPath();
    }
}
