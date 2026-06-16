using UnityEngine;
using UnityEngine.InputSystem;


public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private GameObject noControllerUI;

    void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;
        CheckController();
    }

    void OnDisable()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
    }

    void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (device is Gamepad)
        {
            CheckController();
        }
    }

    void CheckController()
    {
        noControllerUI.SetActive(Gamepad.all.Count == 0);
    }
}
