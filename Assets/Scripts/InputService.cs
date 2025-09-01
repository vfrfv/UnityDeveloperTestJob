using UnityEngine;

public class InputService : MonoBehaviour
{
    private MovementModeService _modeService;

    public void Init(MovementModeService modeService)
    {
        _modeService = modeService;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            _modeService.SetMode(MovementMode.ConstantSpeed);
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            _modeService.SetMode(MovementMode.Accelerating);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            _modeService.SetMode(MovementMode.Orbiting);
        }
    }
}