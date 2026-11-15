using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class CarPathView : MonoBehaviour
{
    [SerializeField] private float _minDistanceToAddPoint = 0.2f;
    
    private LineRenderer _lineRenderer;
    private List<Vector3> _pathPoints = new List<Vector3>();
    private Vector3 _lastPoint;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    public void AddPathPoint(Vector3 point)
    {
        point.y = transform.position.y;
        
        if (_pathPoints.Count == 0)
        {
            SaveAndDrawPoint(point);
            return;
        }

        _lastPoint = _pathPoints[_pathPoints.Count - 1]; 
        
        if (Vector3.Distance(_lastPoint, point) > _minDistanceToAddPoint)
        {
            SaveAndDrawPoint(point);
        }
    }

    public bool TryGetLastPoint(out Vector3 lastPoint)
    {
        if (_pathPoints.Count > 0)
        {
            lastPoint = _pathPoints[_pathPoints.Count - 1];
            return true;
        }
        else
        {
            lastPoint = Vector3.zero;
            return false;
        }
    }
    
    public Vector3[] GetPath()
    {
        return _pathPoints.ToArray(); 
    }
    
    public void ClearPath()
    {
        _lineRenderer.positionCount = 0;
        _pathPoints.Clear();
    }
    
    private void SaveAndDrawPoint(Vector3 point)
    {
        Vector3 visualPoint = point;
        visualPoint.y += 0.1f;
        
        _pathPoints.Add(point);
        _lineRenderer.positionCount = _pathPoints.Count;
        _lineRenderer.SetPosition(_pathPoints.Count - 1, visualPoint);
    }
}