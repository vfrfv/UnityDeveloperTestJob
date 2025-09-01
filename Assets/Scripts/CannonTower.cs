using System.Collections.Generic;
using UnityEngine;

public class CannonTower : MonoBehaviour
{
    [SerializeField] private ShootingModeFactory _shootingModeFactory;

    [SerializeField] private float m_shootInterval = 0.5f;
    [SerializeField] private float m_range = 4f;
    [SerializeField] private float m_rotationSpeed = 90f;
    [SerializeField] private Transform m_shootPoint;

    private float m_lastShotTime = -0.5f;
    private List<IShootingMode> m_modes;
    private int m_currentModeIndex = 0;
    private IShootingMode m_currentShootingMode;

    private void Awake()
    {
        m_modes = _shootingModeFactory.GetAllModes();

        if (m_modes.Count > 0)
            m_currentShootingMode = m_modes[m_currentModeIndex];
    }

    void Update()
    {
        HandleModeSwitch();

        Monster target = FindClosestMonster();
        if (target == null || m_currentShootingMode == null) return;

        Vector3 aimDirection = m_currentShootingMode.GetAimDirection(m_shootPoint, target);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            Quaternion.LookRotation(aimDirection),
            m_rotationSpeed * Time.deltaTime
        );

        if (m_currentShootingMode.IsReadyToShoot(m_shootPoint, target, transform.rotation, 5f)
            && Time.time > m_lastShotTime + m_shootInterval)
        {
            m_currentShootingMode.Shoot(m_shootPoint, target);
            m_lastShotTime = Time.time;
        }
    }

    private void HandleModeSwitch()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Пробел");

            if (m_modes != null && m_modes.Count > 0)
            {
                m_currentModeIndex = (m_currentModeIndex + 1) % m_modes.Count;
                m_currentShootingMode = m_modes[m_currentModeIndex];

            }

        }
    }

    private Monster FindClosestMonster()
    {
        Monster closest = null;
        float minDist = float.MaxValue;
        foreach (var monster in FindObjectsOfType<Monster>())
        {
            float dist = Vector3.Distance(transform.position, monster.transform.position);
            if (dist < m_range && dist < minDist)
            {
                closest = monster;
                minDist = dist;
            }
        }
        return closest;
    }
}
