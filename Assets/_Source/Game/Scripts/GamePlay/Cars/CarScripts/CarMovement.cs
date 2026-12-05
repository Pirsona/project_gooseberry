using DG.Tweening;
using UnityEngine;
using System;

public class CarMovement : MonoBehaviour
{
    [Header("Настройки")] 
    [SerializeField] private float _speed = 3;
    [SerializeField] private float _parkingDuration = 0.3f;
    
    public void MoveAlongPath( Vector3[] path, Action drivingCompleted)
    {
        transform.DOKill();
        
        if(path == null || path.Length < 2)
            return;

        transform.DOPath(path, _speed, PathType.Linear).SetSpeedBased(true).SetLookAt(0.05f).SetEase(Ease.Linear).OnComplete(() => drivingCompleted?.Invoke());
    }

    public void MoveToPosition(Vector3 targetPosition, Action onCompleted)
    {
        transform.DOKill();
        targetPosition.y = transform.position.y;
        transform.DOMove(targetPosition, _parkingDuration).SetEase(Ease.OutQuad).OnComplete(() =>onCompleted?.Invoke());
    }
    
    public void StopDriving()
    {
        transform.DOKill();
    }
}
