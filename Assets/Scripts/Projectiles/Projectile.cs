using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
    [SerializeField] private int m_damage;

    protected virtual void OnTriggerEnter(Collider other)
    {
        var monster = other.gameObject.GetComponent<Monster>();

        if (monster == null) return;

        monster.m_hp -= m_damage;

        if (monster.m_hp <= 0)
        {
            Destroy(monster.gameObject);
        }

        Destroy(gameObject);
    }
}
