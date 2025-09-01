using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Monster _monstrPrefab;
    public float m_interval = 3f;
    public GameObject m_moveTarget;
    public FlyingShield m_flyingShieldPrefab;
    public MonsterMovementSettings m_movementSettings; 

    private MonsterMovementFactory _factory;
    private MovementModeService _modeService;

    public void Init(MovementModeService modeService, GameObject target, MonsterMovementSettings settings, GameObject tower,Transform[] _waypointsPositions, Monster monster)
    {
        _monstrPrefab = monster;
        _modeService = modeService;
        m_moveTarget = target;
        m_movementSettings = settings;
        _factory = new MonsterMovementFactory(m_moveTarget, m_movementSettings, _modeService, tower, _waypointsPositions); 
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

        if (m_flyingShieldPrefab != null)
            Instantiate(m_flyingShieldPrefab, newMonster.transform);
    }
}