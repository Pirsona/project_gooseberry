using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarPathView : MonoBehaviour
{
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private float _minDistanceToAddPoint = 0.2f;
    
    private List<Vector3> _pathPoints = new List<Vector3>();
    
    public void AddPathPoint(Vector3 point)
    {
        point.y = transform.position.y + 0.1f;
        
        if (_pathPoints.Count == 0)
        {
            SaveAndDrawPoint(point);
            return;
        }

        Vector3 _lastPoint = _pathPoints[_pathPoints.Count - 1]; 
        
        if (Vector3.Distance(_lastPoint, point) > _minDistanceToAddPoint)
        {
            SaveAndDrawPoint(point);
        }
    }
    
    public Vector3[] GetPath()
    {
        return _pathPoints.ToArray(); // Превращаем List в обычный массив для DOTween
    }
    
    public void ClearPath()
    {
        _lineRenderer.positionCount = 0;
        _pathPoints.Clear();
    }
    
    private void SaveAndDrawPoint(Vector3 point)
    {
        _pathPoints.Add(point);
        
        _lineRenderer.positionCount = _pathPoints.Count;
        _lineRenderer.SetPosition(_pathPoints.Count - 1, point);
    }
}
