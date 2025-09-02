using UnityEngine;

public class Monster : MonoBehaviour
{
    public GameObject m_moveTarget;
    public float m_speed = 4f;
    public int m_maxHP = 30;
    const float m_reachDistance = 0.3f;
    private IMonsterMovement _movement;
    public int m_hp;
    private FlyingShield _flyingShield;

    void Start()
    {
        m_hp = m_maxHP;
    }

    public void SetMovement(IMonsterMovement movement)
    {
        _movement = movement;
    }

    public void SetFlyingShield(FlyingShield flyingShield)
    {
        _flyingShield = flyingShield;
    }

    public Vector3 GetVelocity()
    {
        if (_movement != null)
        {
            return _movement.GetVelocity(transform);
        }
        return Vector3.zero;
    }

    void Update()
    {
        if (_movement != null)
        {
            _movement.Move(transform, Time.deltaTime);
        }
    }
}
