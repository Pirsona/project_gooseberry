
using DG.Tweening;
using UnityEngine;

public class CarVisualEffects : MonoBehaviour
{
    [Header("Start Animation")]
    [SerializeField] private float _startScaleY = 0.9f;
    [SerializeField] private float _startDuration = 0.15f;

    [Header("Movement Animation")]
    [SerializeField] private float _movementScaleY = 0.97f;
    [SerializeField] private float _movementDuration = 0.25f;

    [Header("Stop Animation")]
    [SerializeField] private float _stopScaleY = 0.9f;
    [SerializeField] private float _stopDuration = 0.12f;

    [Header("Collision Animation")]
    [SerializeField] private float _collisionScaleY = 0.85f;
    [SerializeField] private float _collisionDuration = 0.1f;

    private Vector3 _initialScale;
    private Tween _animationTween;
    private Transform _visual;

    private void Awake()
    {
        _visual = GetComponent<Transform>();
        
        if (_visual == null)
        {
            Debug.LogError($"Visual Transform is missing on {name}");
            enabled = false;
            return;
        }

        _initialScale = _visual.localScale;
    }

    public void PlayStart()
    {
        PlayCompression(_startScaleY, _startDuration);
    }

    public void PlayMovement()
    {
        _animationTween?.Kill();

        _animationTween = _visual
            .DOScaleY(_initialScale.y * _movementScaleY, _movementDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    public void PlayStop()
    {
        PlayCompression(_stopScaleY, _stopDuration);
    }

    public void PlayCollision()
    {
        PlayCompression(_collisionScaleY, _collisionDuration);
    }

    private void PlayCompression(float scaleY, float duration)
    {
        _animationTween?.Kill();

        _visual.localScale = _initialScale;

        _animationTween = _visual
            .DOScaleY(_initialScale.y * scaleY, duration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                _visual.DOScale(_initialScale, duration)
                    .SetEase(Ease.OutBack);
            });
    }

    private void OnDestroy()
    {
        _animationTween?.Kill();
        _visual?.DOKill();
    }
}
