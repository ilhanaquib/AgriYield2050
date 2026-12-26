using UnityEngine;

[RequireComponent(typeof(HoloButton))]
public class StartMissionLog : MonoBehaviour
{
    private HoloButton _button;

    private void Awake()
    {
        _button = GetComponent<HoloButton>();
        _button.Clicked += HandleClicked;
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.Clicked -= HandleClicked;
    }

    private void HandleClicked()
    {
        Debug.Log($"[StartMission] Clicked: {_button.label}");
    }
}