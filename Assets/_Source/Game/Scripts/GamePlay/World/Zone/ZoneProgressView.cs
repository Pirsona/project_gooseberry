using TMPro;
using UnityEngine;

public class ZoneProgressView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _cargoCountText;
    [SerializeField] private Transform _cross;
    [SerializeField] private Transform _check;
    

    public void UpdateVisualText(int amount, int requiredCargoCount)
    {
        _cargoCountText.text = $"{amount}/{requiredCargoCount}";

        _cargoCountText.text = $"{amount}/{requiredCargoCount}";

        bool isReady = amount >= requiredCargoCount;

        _cross.gameObject.SetActive(!isReady);
        _check.gameObject.SetActive(isReady);
    }
}