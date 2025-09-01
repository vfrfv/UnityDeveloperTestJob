using System.Collections;
using UnityEngine;

public class MonsterMovementFactory
{
    private GameObject _moveTarget;
    private GameObject _ñenterOrbitingMovement;
    private MonsterMovementSettings _settings;
    private MovementModeService _modeService;

    public MonsterMovementFactory(GameObject moveTarget, MonsterMovementSettings settings, MovementModeService modeService, GameObject tower)
    {
        _moveTarget = moveTarget;
        _settings = settings;
        _modeService = modeService;
        _ñenterOrbitingMovement = tower;
    }

    public IMonsterMovement CreateMovement()
    {
        switch (_modeService.CurrentMode)
        {
            case MovementMode.ConstantSpeed:
                return new MoveToTarget(_moveTarget.transform, _settings.defaultSpeed, _settings.reachDistance);

            case MovementMode.Accelerating:
                return new MoveToTargetWithAcceleration(_moveTarget.transform, _settings.defaultSpeed, _settings.acceleration, _settings.reachDistance);

            case MovementMode.Orbiting:
                return new OrbitingMovement(_ñenterOrbitingMovement.transform, _settings.orbitRadius, _settings.orbitSpeed);

            default:
                return new MoveToTarget(_moveTarget.transform, _settings.defaultSpeed, _settings.reachDistance);
        }
    }
}