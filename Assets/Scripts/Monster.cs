using UnityEngine;
using System.Collections;

public class Monster : MonoBehaviour {

	public GameObject m_moveTarget;
	public float m_speed = 4f;
	public int m_maxHP = 30;
	const float m_reachDistance = 0.3f;

	public int m_hp;


    void Start()
    {
        m_hp = m_maxHP;
    }

    public Vector3 GetVelocity()
    {
        if (m_moveTarget == null) return Vector3.zero;
        return (m_moveTarget.transform.position - transform.position).normalized * m_speed;
    }

    void Update () {
        if (m_moveTarget == null)
            return;

        if (Vector3.Distance(transform.position, m_moveTarget.transform.position) <= m_reachDistance)
        {
            Destroy(gameObject);
            return;
        }

        var direction = (m_moveTarget.transform.position - transform.position).normalized;
        transform.position += direction * m_speed * Time.deltaTime;
    }
}