using DG.Tweening;
using UnityEngine;

public class LeverVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _handle;

    [Header("Animation")]
    [SerializeField] private float _onAngle = -45f;
    [SerializeField] private float _offAngle = 45f;
    [SerializeField] private float _duration = 0.3f;

    private Tween _rotationTween;

    public void SetOn()
    {
        AnimateLever(_onAngle);
    }

    public void SetOff()
    {
        AnimateLever(_offAngle);
    }

    private void AnimateLever(float targetAngle)
    {
        _rotationTween?.Kill();

        Vector3 targetRotation = new Vector3(
            _handle.localEulerAngles.x,
            _handle.localEulerAngles.y,
            targetAngle
        );

        _rotationTween = _handle
            .DOLocalRotate(targetRotation, _duration)
            .SetEase(Ease.OutBack);
    }

    private void OnDestroy()
    {
        _rotationTween?.Kill();
    }
}