using UnityEngine;
using System.Collections;

public class CannonProjectile : MonoBehaviour {
	public float m_speed =30f;
	public int m_damage = 30;

	void Update () {
        transform.position += transform.forward * m_speed * Time.deltaTime;
    }

	void OnTriggerEnter(Collider other) {
		var monster = other.gameObject.GetComponent<Monster> ();
		if (monster == null)
			return;

		monster.m_hp -= m_damage;
		if (monster.m_hp <= 0) {
			Destroy (monster.gameObject);
		}
		Destroy (gameObject);
	}
}
