using UnityEngine;

public class MonsterMovementFactory
{
    private GameObject _moveTarget;
    private GameObject _centerOrbitingMovement;
    private MonsterMovementSettings _settings;
    private MovementModeService _modeService;
    private Transform[] _waypointsPositions; // новые точки

    public MonsterMovementFactory(GameObject moveTarget, MonsterMovementSettings settings, MovementModeService modeService, GameObject centerOrbitingMovement, Transform[] waypointsPositions)
    {
        _moveTarget = moveTarget;
        _settings = settings;
        _modeService = modeService;
        _centerOrbitingMovement = centerOrbitingMovement;
        _waypointsPositions = waypointsPositions;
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
                return new OrbitingMovement(_centerOrbitingMovement.transform, _settings.orbitRadius, _settings.orbitSpeed);

            case MovementMode.Waypoints:
                return new WaypointsMovement(_waypointsPositions, _settings.waypointsSpeed);

            default:
                return new MoveToTarget(_moveTarget.transform, _settings.defaultSpeed, _settings.reachDistance);
        }
    }
}
