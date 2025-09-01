using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Monster _monstrPrefab;
    public float m_interval = 3f;
    public GameObject m_moveTarget;
    public FlyingShield m_flyingShieldPrefab;
    public MonsterMovementSettings m_movementSettings; // ScriptableObject с настройками

    private MonsterMovementFactory _factory;
    private MovementModeService _modeService;

    // Инициализация спавнера
    public void Init(MovementModeService modeService, GameObject target, MonsterMovementSettings settings, GameObject tower,Transform[] _waypointsPositions, Monster monster)
    {
        _monstrPrefab = monster;
        _modeService = modeService;
        m_moveTarget = target;
        m_movementSettings = settings;
        _factory = new MonsterMovementFactory(m_moveTarget, m_movementSettings, _modeService, tower, _waypointsPositions); // передаём modeService
        StartCoroutine(SpawnLoop());
    }

    // Цикл спавна
    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnMonster();
            yield return new WaitForSeconds(m_interval);
        }
    }

    // Создаём одного монстра
    private void SpawnMonster()
    {
        //var newMonster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        //var rb = newMonster.AddComponent<Rigidbody>();
        //rb.useGravity = false;
        //newMonster.transform.position = transform.position;

        Monster newMonster = Instantiate(_monstrPrefab, transform.position, Quaternion.identity);

        //var monsterBeh = newMonster.AddComponent<Monster>();
        newMonster.m_moveTarget = m_moveTarget;

        // Получаем движение через фабрику (с учётом текущего режима)
        var movement = _factory.CreateMovement();
        newMonster.SetMovement(movement);

        // Добавляем щит (если есть)
        if (m_flyingShieldPrefab != null)
            Instantiate(m_flyingShieldPrefab, newMonster.transform);
    }
}