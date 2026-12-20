using UnityEngine;

public class PressurePlateDoorController : MonoBehaviour
{
    [SerializeField] private PressurePlate _plate;
    [SerializeField] private Door _door;

    private void OnEnable()
    {
        if (_plate == null || _door == null)
            return;

        _plate.PlatePress += Open;
        _plate.PlateUnpress += Close;
    }

    private void OnDisable()
    {
        if (_plate == null || _door == null)
            return;

        _plate.PlatePress -= Open;
        _plate.PlateUnpress -= Close;
    }

    private void Open()
    {
        _door.Open();
    }

    private void Close()
    {
        _door.Close();
    }
}