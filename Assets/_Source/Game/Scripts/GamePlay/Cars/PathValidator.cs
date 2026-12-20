using UnityEngine;

public class PathValidator
{
    private readonly LayerMask _obstacleLayer;
    private readonly LayerMask _colorDoorLayer;

    public PathValidator(LayerMask obstacleLayer, LayerMask colorDoorLayer)
    {
        _obstacleLayer = obstacleLayer;
        _colorDoorLayer = colorDoorLayer;
    }

    public bool CanDrawSegment(Vector3 start, Vector3 end, CargoType cargoType)
    {
        if (Physics.Linecast(start, end, _obstacleLayer))
            return false;
        
        Ray ray = new Ray(start, (end - start).normalized);
        float distance = Vector3.Distance(start, end);

        RaycastHit[] hits = Physics.RaycastAll(ray, distance, _colorDoorLayer);

        foreach (RaycastHit hit in hits)
        {
            if (!hit.collider.TryGetComponent<ColorDoor>(out ColorDoor colorDoor))
                return false;

            if (!colorDoor.CanPass(cargoType))
                return false;
        }

        return true;
    }
}