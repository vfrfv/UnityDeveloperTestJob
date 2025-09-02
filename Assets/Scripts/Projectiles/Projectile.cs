using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
    [SerializeField] private int m_damage;
    [SerializeField] private SphereCollider _sphereCollider;

    public SphereCollider SphereCollider => _sphereCollider;

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<FlyingShield>() != null)
            Destroy(gameObject);

        if (other.gameObject.TryGetComponent<Monster>(out Monster monster))
        {
            monster.m_hp -= m_damage;
            Destroy(gameObject);

            if (monster.m_hp <= 0)
            {
                Destroy(monster.gameObject);
            }
        }
    }
}