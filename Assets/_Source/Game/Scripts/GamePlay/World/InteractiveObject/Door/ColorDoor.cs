using UnityEngine;

public class ColorDoor : MonoBehaviour
{
    [SerializeField] private CargoType _cargoType;
    
    public bool CanPass(CargoType carCargoType)
    {
        return _cargoType == carCargoType;
    }
}
