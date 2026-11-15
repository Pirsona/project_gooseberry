using DG.Tweening;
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

        transform.DOPath(path, _speed, PathType.Linear).SetSpeedBased(true).SetLookAt(0.05f).SetEase(Ease.Linear).OnComplete(() => drivingCompleted?.Invoke());
    }

    public void StopDriving()
    {
        transform.DOKill();
    }
}
