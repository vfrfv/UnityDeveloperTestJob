using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField] private InputService _inputService;
    [SerializeField] private Spawner _spawnerPrefab;
    [SerializeField] private GameObject _moveTarget;
    [SerializeField] private GameObject _centerOrbitingMovement;
    [SerializeField] private Monster _monstrPrefab;
    [SerializeField] private MonsterMovementSettings _movementSettings;

    [Header("Точки для Waypoints движения")]
    [SerializeField] private Transform[] _waypointsPositions;

    void Start()
    {
        MovementModeService modeService = new MovementModeService();

        // Передаем массив Transform в фабрику через настройки
        MonsterMovementFactory factory = new MonsterMovementFactory(
            _moveTarget,
            _movementSettings,
            modeService,
            _centerOrbitingMovement,
            _waypointsPositions // новые точки
        );

        Spawner spawner = Instantiate(_spawnerPrefab, transform.position, Quaternion.identity);
        spawner.Init(modeService, _moveTarget, _movementSettings, _centerOrbitingMovement, _waypointsPositions, _monstrPrefab);

        _inputService.Init(modeService);
    }
}
