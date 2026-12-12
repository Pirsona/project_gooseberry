
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class CarPathView : MonoBehaviour
{
    [Header("Path Appearance")] 
    [SerializeField] private Material _pathMaterial;
    [SerializeField] private Color _pathColor;
    [SerializeField, Min(0.01f)] private float _pathWidth = 0.8f;
    [SerializeField, Min(-2f)] private float _verticalOffset = 0.1f;

    [Header("Path Smoothing")] 
    [SerializeField, Range(0, 10)] private int _cornerVertices = 4;
    [SerializeField, Range(0, 10)] private int _endCapVertices = 4;

    [Header("Path Drawing")] 
    [SerializeField, Min(0.01f)] private float _minDistanceToAddPoint = 0.2f;

    private const float PointReachThreshold = 0.02f;
    
    private LineRenderer _lineRenderer;
    private readonly List<Vector3> _pathPoints = new List<Vector3>();
    private readonly List<Vector3> _visualPathPoints = new List<Vector3>();
    private int _currentPathIndex;
    

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        ConfigureLineRenderer();
    }

    public void AddPathPoint(Vector3 point)
    {
        point.y = transform.position.y;

        if (_pathPoints.Count == 0)
        {
            SaveAndDrawPoint(point);
            return;
        }

        Vector3 lastPoint = _pathPoints[_pathPoints.Count - 1];

        if (Vector3.Distance(lastPoint, point) <= _minDistanceToAddPoint)
            return;

        SaveAndDrawPoint(point);
    }

    public bool TryGetLastPoint(out Vector3 lastPoint)
    {
        if (_pathPoints.Count == 0)
        {
            lastPoint = Vector3.zero;
            return false;
        }

        lastPoint = _pathPoints[_pathPoints.Count - 1];
        return true;
    }

    public Vector3[] GetPath()
    {
        return _pathPoints.ToArray();
    }

    public void ClearPath()
    {
        _pathPoints.Clear();
        _visualPathPoints.Clear();

        _currentPathIndex = 0;

        _lineRenderer.positionCount = 0;
    }
    public void InitializePathView(Vector3[] path)
    {
        _visualPathPoints.Clear();
        _visualPathPoints.AddRange(path);
        
        _currentPathIndex = 0;
        
        _lineRenderer.positionCount = _visualPathPoints.Count;

        for (int i = 0; i < _visualPathPoints.Count; i++)
        {
            Vector3 visualPoint =  _visualPathPoints[i];
            visualPoint.y += _verticalOffset;
            
            _lineRenderer.SetPosition(i, visualPoint);
        }
    }
    
    public void UpdatePathProgress(Vector3 currentPosition)
    {
        if (_visualPathPoints.Count < 2)
            return;

        while (_currentPathIndex < _visualPathPoints.Count - 1)
        {
            Vector3 start = _visualPathPoints[_currentPathIndex];
            Vector3 end = _visualPathPoints[_currentPathIndex + 1];

            Vector3 closestPoint = GetClosestPointOnSegment(
                currentPosition, start, end);

            float distanceToEnd = Vector3.Distance(closestPoint, end);

            if (distanceToEnd <= PointReachThreshold)
            {
                _currentPathIndex++;
                continue;
            }

            RemovePassedPoints(closestPoint);
            return;
        }

        _lineRenderer.positionCount = 0;
    }

    private Vector3 GetClosestPointOnSegment(Vector3 position, Vector3 start,Vector3 end)
    {
        Vector3 direction = end - start;

        float length = direction.sqrMagnitude;

        if (length <= Mathf.Epsilon)
            return start;

        float t = Vector3.Dot(position - start, direction) / length;

        t = Mathf.Clamp01(t);

        return start + direction * t;
    }
    
    private void RemovePassedPoints(Vector3 currentPoint)
    {
        int remainingCount = _visualPathPoints.Count - _currentPathIndex;

        _lineRenderer.positionCount = remainingCount;

        currentPoint.y += _verticalOffset;
        _lineRenderer.SetPosition(0, currentPoint);

        for (int i = 1; i < remainingCount; i++)
        {
            Vector3 point = _visualPathPoints[_currentPathIndex + i];
            point.y += _verticalOffset;

            _lineRenderer.SetPosition(i, point);
        }
    }

    private void ConfigureLineRenderer()
    {
        _lineRenderer.useWorldSpace = true;

        _lineRenderer.startWidth = _pathWidth;
        _lineRenderer.endWidth = _pathWidth;

        _lineRenderer.startColor = _pathColor;
        _lineRenderer.endColor = _pathColor;

        _lineRenderer.numCornerVertices = _cornerVertices;
        _lineRenderer.numCapVertices = _endCapVertices;

        _lineRenderer.alignment = LineAlignment.View;
        _lineRenderer.textureMode = LineTextureMode.Tile;

        if (_pathMaterial != null)
            _lineRenderer.sharedMaterial = _pathMaterial;
    }

    private void SaveAndDrawPoint(Vector3 point)
    {
        _pathPoints.Add(point);

        Vector3 visualPoint = point;
        visualPoint.y += _verticalOffset;

        _lineRenderer.positionCount = _pathPoints.Count;
        _lineRenderer.SetPosition(_pathPoints.Count - 1, visualPoint);
    }

    private void OnValidate()
    {
        _pathWidth = Mathf.Max(0.01f, _pathWidth);
        _minDistanceToAddPoint = Mathf.Max(0.01f, _minDistanceToAddPoint);
    }
}
