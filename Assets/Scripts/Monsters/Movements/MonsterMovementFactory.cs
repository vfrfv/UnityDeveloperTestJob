using System.Collections;
using UnityEngine;

// ===================== MonsterMovementFactory =====================
public class MonsterMovementFactory
{
    private GameObject _moveTarget;
    private MonsterMovementSettings _settings;
    private MovementModeService _modeService;

    public MonsterMovementFactory(GameObject moveTarget, MonsterMovementSettings settings, MovementModeService modeService)
    {
        _moveTarget = moveTarget;
        _settings = settings;
        _modeService = modeService;
    }

    public IMonsterMovement CreateMovement()
    {
        switch (_modeService.CurrentMode) // <- используем текущий режим
        {
            case MovementMode.ConstantSpeed:
                return new MoveToTarget(_moveTarget.transform, _settings.defaultSpeed, _settings.reachDistance);

            case MovementMode.Accelerating:
                return new MoveToTargetWithAcceleration(_moveTarget.transform, _settings.defaultSpeed, _settings.acceleration, _settings.reachDistance);

            default:
                return new MoveToTarget(_moveTarget.transform, _settings.defaultSpeed, _settings.reachDistance);
        }
    }
}