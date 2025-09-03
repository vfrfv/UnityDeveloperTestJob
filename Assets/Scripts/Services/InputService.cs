using UnityEngine;

public class InputService : MonoBehaviour
{
    [SerializeField] private CannonTower _cannonTower;

    private MovementModeService _modeService;

    public void Init(MovementModeService modeService)
    {
        _modeService = modeService;
    }

    void Update()
    {
        ChangeTypeMovement();
        ChangeTypeShooting();
    }

    private void ChangeTypeShooting()
    {
          if (Input.GetKeyDown(KeyCode.Space))
            _cannonTower.HandleModeSwitch();
    }

    private void ChangeTypeMovement()
    {
        if (Input.GetKeyDown(KeyCode.A))
            _modeService.SetMode(MovementMode.ConstantSpeed);

        else if (Input.GetKeyDown(KeyCode.S))
            _modeService.SetMode(MovementMode.Accelerating);

        else if (Input.GetKeyDown(KeyCode.D))
            _modeService.SetMode(MovementMode.Orbiting);

        else if (Input.GetKeyDown(KeyCode.F))
            _modeService.SetMode(MovementMode.Waypoints);
    }
}
