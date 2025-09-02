using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingShield : MonoBehaviour
{
	public BoxCollider boxCollider;
	public float angularSpeed = 250f;
	public float radius = 1.25f;
	public Vector3 localAxis = Vector3.up;
	public Vector3 lookDirection = Vector3.forward;
	public Vector3 offset = new Vector3(0, 1f, 0);
	public ParticleSystem sparklesVfx;

	private Transform _parent;
	private Vector3 _axis;
	private Vector3 _initialDirection;
	private float _angle = 0f;

	private void Start()
	{
		_parent = transform.parent;

		if (_parent == null)
		{
			Debug.LogError("FlyingShield: Родительский объект не назначен!");
			enabled = false;
			return;
		}

		if (lookDirection.sqrMagnitude < 1e-6f)
		{
			Debug.LogError("FlyingShield: Направление поворота не может быть нулевым вектором!");
			enabled = false;
			return;
		}
		lookDirection.Normalize();

		sparklesVfx.Stop();

		_axis = _parent.TransformDirection(localAxis);

		Vector3 perpendicular = Vector3.Cross(_axis, Vector3.up);
		if (perpendicular.sqrMagnitude < 1e-6f)
		{
			perpendicular = Vector3.Cross(_axis, Vector3.forward);
		}
		perpendicular.Normalize();
		_initialDirection = perpendicular;

		transform.position = _parent.position + offset + _initialDirection * radius;

		UpdateRotation();
	}

	private void Update()
	{
		_angle += angularSpeed * Time.deltaTime;
		if (_angle >= 360f)
		{
			_angle -= 360f;
		}

		Quaternion rotation = Quaternion.AngleAxis(_angle, _axis);
		Vector3 currentDirection = rotation * _initialDirection;
		transform.position = _parent.position + offset + currentDirection * radius;

		UpdateRotation();
	}

	public void SetParent(GameObject parent)
	{
		_parent = parent.transform;	
	}

	private void UpdateRotation()
	{
		Vector3 directionToParent = (_parent.position - transform.position).normalized;
		Quaternion baseRotation = Quaternion.LookRotation(directionToParent, _axis.normalized);
		Quaternion adjustment = Quaternion.FromToRotation(Vector3.forward, lookDirection);
		transform.rotation = baseRotation * adjustment;
	}

	private void OnTriggerEnter(Collider other)
	{
		var guidedProjectile = other.gameObject.GetComponent<GuidedProjectile>();
		if (guidedProjectile != null)
		{
			Destroy(guidedProjectile.gameObject);
			sparklesVfx.Play();
			return;
		}

		var cannonProjectile = other.gameObject.GetComponent<CannonProjectile>();
		if (cannonProjectile != null)
		{
			Destroy(cannonProjectile.gameObject);
			sparklesVfx.Play();
			return;
		}
	}
}
