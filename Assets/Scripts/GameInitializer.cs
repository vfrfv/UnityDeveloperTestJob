using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField] private InputService _inputService;
    [SerializeField] private Spawner _spawnerPrefab;
    [SerializeField] private GameObject _moveTarget;
    [SerializeField] private GameObject _centerOrbitingMovement;
    [SerializeField] private Monster _monstrPrefab;
    [SerializeField] private MonsterMovementSettings _movementSettings;
    [SerializeField] private Transform[] _waypointsPositions;
    [SerializeField] private FlyingShield _flyingShieldPrefab;

    void Start()
    {
        MovementModeService modeService = new MovementModeService();

        MonsterMovementFactory factory = new MonsterMovementFactory(
            _moveTarget,
            _movementSettings,
            modeService,
            _centerOrbitingMovement,
            _waypointsPositions 
        );

        Spawner spawner = Instantiate(_spawnerPrefab, transform.position, Quaternion.identity);
         spawner.Init(modeService, _moveTarget, _movementSettings, factory, _monstrPrefab, _flyingShieldPrefab);

        _inputService.Init(modeService);
    }
}