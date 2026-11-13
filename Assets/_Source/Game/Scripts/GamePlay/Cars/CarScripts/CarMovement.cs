using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using System;
using JetBrains.Annotations;

public class CarMovement : MonoBehaviour
{
    [Header("Настройки")] 
    [SerializeField] private float _speed = 3;
    
    public void MoveAlongPath([CanBeNull] Vector3[] path, Action drivingCompleted)
    {
        if(path == null || path.Length < 2)
            return;

        for (int i = 0; i < path.Length; i++)
        {
            path[i].y = transform.position.y;
        }

        transform.DOPath(path, _speed, PathType.Linear).SetSpeedBased(true).SetLookAt(0.05f).SetEase(Ease.Linear).OnComplete(() => drivingCompleted?.Invoke());
    }
}
