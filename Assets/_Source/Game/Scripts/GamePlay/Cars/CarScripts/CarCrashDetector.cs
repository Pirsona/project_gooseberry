using UnityEngine;

[RequireComponent(typeof(Car))]
public class CarCrashDetector : MonoBehaviour
{
    [SerializeField] private LayerMask _obstacleLayer;
    
    private Car _car;
    private Collider _collider;
    
    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _car =  GetComponent<Car>();
    }

    private void OnTriggerEnter(Collider other)
    {
        bool isOtherCar = other.TryGetComponent(out Car otherCar) && otherCar != _car;
        bool isObstacle = _obstacleLayer.Contains(other.gameObject.layer);
        
        if (isOtherCar || isObstacle)
        {
            bool wasDriving = _car.IsDriving;
            _car.Crash();

            if (wasDriving)
            {
                PushOutFrom(other);
            }
        }
    }
    
    private void PushOutFrom(Collider other)
    {
        if (Physics.ComputePenetration(_collider, transform.position, transform.rotation, other, other.transform.position, other.transform.rotation, out Vector3 direction, out float distance))
        {
            Vector3 push = direction * (distance + 0.05f);
            push.y = 0;
            transform.position += push;
        }
    }
}
