using UnityEngine;
using System.Collections.Generic;

public class CannonTower : MonoBehaviour
{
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
        ShootingModeFactory factory = FindObjectOfType<ShootingModeFactory>();
        m_modes = factory.GetAllModes();

        if (m_modes.Count > 0)
            m_currentShootingMode = m_modes[m_currentModeIndex];
    }

    void Update()
    {
        HandleModeSwitch();

        Monster target = FindClosestMonster();
        if (target == null || m_currentShootingMode == null) return;

        Vector3 aimPoint;
        Vector3 aimDirection = Vector3.zero;

        if (m_currentShootingMode is TrajectoryShooting trajectory)
        {
            trajectory.TryGetAimPointAdvanced(m_shootPoint, target, out aimPoint, out _, out aimDirection);

            if (aimDirection.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(aimDirection), m_rotationSpeed * Time.deltaTime);
        }
        else
        {
            m_currentShootingMode.TryGetAimPoint(m_shootPoint, target, out aimPoint);
            Vector3 dir = aimPoint - transform.position;
            if (dir.sqrMagnitude > 0.0001f)
            {
                Quaternion lookRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRot, m_rotationSpeed * Time.deltaTime);
            }
        }

        Debug.DrawLine(m_shootPoint.position, aimPoint, Color.red);
        Debug.DrawLine(target.transform.position, aimPoint, Color.green);

        float angle = Quaternion.Angle(transform.rotation, Quaternion.LookRotation(aimDirection != Vector3.zero ? aimDirection : aimPoint - transform.position));

        if (angle < 5f && Time.time > m_lastShotTime + m_shootInterval)
        {
            m_currentShootingMode.Shoot(m_shootPoint, target);
            m_lastShotTime = Time.time;
        }
    }

    private void HandleModeSwitch()
    {
        if (Input.GetKeyDown(KeyCode.Space) && m_modes != null && m_modes.Count > 0)
        {
            m_currentModeIndex = (m_currentModeIndex + 1) % m_modes.Count;
            m_currentShootingMode = m_modes[m_currentModeIndex];
        }
    }

    Monster FindClosestMonster()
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
