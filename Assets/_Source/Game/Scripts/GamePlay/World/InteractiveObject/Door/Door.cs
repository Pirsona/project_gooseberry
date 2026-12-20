using DG.Tweening;
using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("Door Animation")]
    [SerializeField] private Transform _door;
    [SerializeField] private float _openHeight = 3f;
    [SerializeField] private float _duration = 0.7f;

    private Vector3 _closedPosition;
    private Tween _doorTween;

    private void Awake()
    {
        _closedPosition = _door.localPosition;
    }
    
    private void OnDisable()
    {
        _doorTween?.Kill();
    }

    public void Open()
    {
        _doorTween?.Kill();

        Vector3 targetPosition = _closedPosition;
        targetPosition.y -= _openHeight;

        _doorTween = _door
            .DOLocalMove(targetPosition, _duration)
            .SetEase(Ease.OutQuad);
    }

    public void Close()
    {
        _doorTween?.Kill();

        _doorTween = _door
            .DOLocalMove(_closedPosition, _duration)
            .SetEase(Ease.InOutQuad);
    }
}