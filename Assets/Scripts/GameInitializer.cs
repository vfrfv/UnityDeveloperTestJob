using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField] private InputService _inputService;
    [SerializeField] private Spawner _spawnerPrefab;
    [SerializeField] private GameObject _moveTarget;

    [SerializeField] private MonsterMovementSettings _movementSettings;

    void Start()
    {
        MovementModeService modeService = new MovementModeService();
        MonsterMovementFactory factory = new MonsterMovementFactory(_moveTarget, _movementSettings,modeService);

        Spawner spawner = Instantiate(_spawnerPrefab, transform.position, Quaternion.identity);
        spawner.Init(modeService, _moveTarget, _movementSettings);

        _inputService.Init(modeService);
    }
}
