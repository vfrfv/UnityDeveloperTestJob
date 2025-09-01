using UnityEngine;

public class MoveToTargetWithAcceleration : IMonsterMovement
{
    private Transform _target;
    private float _speed;
    private float _acceleration;
    private float _reachDistance;
    private float _currentSpeed;

    public MoveToTargetWithAcceleration(Transform target, float initialSpeed, float acceleration, float reachDistance)
    {
        _target = target;
        _speed = initialSpeed;
        _acceleration = acceleration;
        _reachDistance = reachDistance;
        _currentSpeed = initialSpeed;
    }

    public Vector3 GetVelocity(Transform transform)
    {
        if (_target == null) return Vector3.zero;
        return (_target.position - transform.position).normalized * _currentSpeed;
    }

    public void Move(Transform transform, float deltaTime)
    {
        Debug.Log("Ускарение");

        if (_target == null) return;

        if (Vector3.Distance(transform.position, _target.position) <= _reachDistance)
        {
            GameObject.Destroy(transform.gameObject);
            return;
        }

        _currentSpeed += _acceleration * deltaTime;

        var direction = (_target.position - transform.position).normalized;
        transform.position += direction * _currentSpeed * deltaTime;
    }
}