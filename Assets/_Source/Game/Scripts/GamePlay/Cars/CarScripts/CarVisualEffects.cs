using DG.Tweening;
using UnityEngine;

public class CarVisualEffects : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private Transform _visual;

    [Header("Selection")]
    [SerializeField, Range(0.9f, 1f)] private float _selectedScaleX = 0.97f;
    [SerializeField] private float _selectionDuration = 0.12f;

    [Header("Movement")]
    [SerializeField] private float _movementRoll = 0.8f;
    [SerializeField] private float _movementDuration = 0.3f;

    [Header("Collision")]
    [SerializeField, Range(0.9f, 1f)] private float _collisionScaleX = 0.96f;
    [SerializeField] private float _collisionDuration = 0.1f;

    private Vector3 _initialScale;
    private Quaternion _initialRotation;

    private Tween _stateTween;
    private Tween _movementTween;

    private void Awake()
    {
        if (_visual == null)
        {
            Debug.LogError($"Visual Transform is missing on {name}");
            enabled = false;
            return;
        }

        _initialScale = _visual.localScale;
        _initialRotation = _visual.localRotation;
    }
    
    
    public void PlaySelected()
    {
        KillTweens();
        ResetVisual();

        _stateTween = _visual
            .DOScaleX(_initialScale.x * _selectedScaleX, _selectionDuration)
            .SetEase(Ease.OutQuad);
    }
    
    
    public void PlayDriving()
    {
        KillTweens();

        _stateTween = _visual
            .DOScale(_initialScale, _selectionDuration)
            .SetEase(Ease.OutBack)
            .OnComplete(StartMovementSway);
    }

    // Остановка.
    public void PlayStop()
    {
        PlayCompression(_selectedScaleX, _selectionDuration);
    }

    // Столкновение.
    public void PlayCollision()
    {
        PlayCompression(_collisionScaleX, _collisionDuration);
    }

    private void StartMovementSway()
    {
        if (_visual == null)
            return;
        
        
        _visual.localRotation =
            _initialRotation * Quaternion.Euler(0f, 0f, -_movementRoll);

        Vector3 targetRotation = _initialRotation.eulerAngles
            + new Vector3(0f, 0f, _movementRoll);

        _movementTween = _visual
            .DOLocalRotate(targetRotation, _movementDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void PlayCompression(float scaleX, float duration)
    {
        KillTweens();
        ResetVisual();

        Sequence sequence = DOTween.Sequence();

        sequence.Append(
            _visual.DOScaleX(_initialScale.x * scaleX, duration)
                .SetEase(Ease.OutQuad));

        sequence.Append(
            _visual.DOScale(_initialScale, duration)
                .SetEase(Ease.OutBack));

        _stateTween = sequence;
    }

    private void KillTweens()
    {
        _stateTween?.Kill();
        _movementTween?.Kill();

        _stateTween = null;
        _movementTween = null;
    }

    private void ResetVisual()
    {
        _visual.localScale = _initialScale;
        _visual.localRotation = _initialRotation;
    }

    private void OnDisable()
    {
        KillTweens();

        if (_visual != null)
            ResetVisual();
    }
}