using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Monster _monstrPrefab;
    public float m_interval = 3f;
    public GameObject m_moveTarget;
    public MonsterMovementSettings m_movementSettings;
    private FlyingShield _flyingShield;
    private MonsterMovementFactory _factory;
    private MovementModeService _movementModeService;
    private int _spawnCount = 0;

    public void Init(MovementModeService modeService, GameObject target, MonsterMovementSettings settings,
        MonsterMovementFactory factory, Monster monster, FlyingShield flyingShield)
    {
        _monstrPrefab = monster;
        _movementModeService = modeService;
        m_moveTarget = target;
        m_movementSettings = settings;
        _factory = factory;
        _flyingShield = flyingShield;

        StartCoroutine(SpawnLoop());
    }


    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnMonster();
            yield return new WaitForSeconds(m_interval);
        }
    }

    private void SpawnMonster()
    {
        Monster newMonster = Instantiate(_monstrPrefab, transform.position, Quaternion.identity);
        newMonster.m_moveTarget = m_moveTarget;

        var movement = _factory.CreateMovement();
        newMonster.SetMovement(movement);

        _spawnCount++;

        // Спавним щит через один раз
        if (_flyingShield != null && _spawnCount % 2 == 0)
        {
            FlyingShield shield = Instantiate(_flyingShield, newMonster.transform);
            shield.SetParent(newMonster.gameObject);
            newMonster.SetFlyingShield(shield);
        }
    }
}