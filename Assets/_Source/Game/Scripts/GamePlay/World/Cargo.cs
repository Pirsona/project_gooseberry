using UnityEngine;

public class Cargo : MonoBehaviour
{
    [SerializeField] private CargoType _cargoType;
    private Collider _collider;
    
    public CargoType CargoType => _cargoType;
    public bool IsCollected {get; private set;}

    private void Awake()
    {
      _collider = GetComponent<Collider>();
    }
    
    public void MarkCollected()
    {
      IsCollected = true;
      _collider.enabled = false;
    }
}
