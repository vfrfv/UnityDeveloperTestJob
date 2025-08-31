using UnityEngine;

public class CannonProjectile : Projectile
{
    public float m_speed = 30f;

    void Update()
    {
        transform.position += transform.forward * m_speed * Time.deltaTime;
    }
}
