using UnityEngine;

[RequireComponent(typeof(CarCargoHolder))]
public class CarCargoCollector : MonoBehaviour
{
    CarCargoHolder _carCargoHolder;

    private void Awake()
    {
        _carCargoHolder = GetComponent<CarCargoHolder>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Cargo pickedCargo))
        {
            Debug.Log(pickedCargo);
            _carCargoHolder.TryAddCargo(pickedCargo);
        }
    }
}