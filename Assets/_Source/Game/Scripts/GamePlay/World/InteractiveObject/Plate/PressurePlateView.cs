using DG.Tweening;
using UnityEngine;

public class PressurePlateView : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _duration = 0.2f;
    [SerializeField] private float _pressDepth = 0.075f;

    [Header("Color")]
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _pressedColor = Color.green;
    [SerializeField] private float _colorDuration = 0.2f;

    private Vector3 _initialPosition;
    private Color _initialColor;

    private Tween _movementTween;
    private Tween _colorTween;

    private Material _material;

    private void Awake()
    {
        _initialPosition = transform.localPosition;
        
        _material = _renderer.material;
        _initialColor = _material.color;
    }

    public void Down()
    {
        _movementTween?.Kill();
        _colorTween?.Kill();

        Vector3 targetPosition = _initialPosition;
        targetPosition.y -= _pressDepth;

        _movementTween = transform
            .DOLocalMove(targetPosition, _duration)
            .SetEase(Ease.OutQuad);

        _colorTween = _material
            .DOColor(_pressedColor, _colorDuration);
    }

    public void Up()
    {
        _movementTween?.Kill();
        _colorTween?.Kill();

        _movementTween = transform
            .DOLocalMove(_initialPosition, _duration)
            .SetEase(Ease.OutBack);

        _colorTween = _material
            .DOColor(_initialColor, _colorDuration);
    }

    private void OnDestroy()
    {
        _movementTween?.Kill();
        _colorTween?.Kill();
    }
}