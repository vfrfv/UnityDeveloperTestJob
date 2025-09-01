using UnityEngine;

public class MoveToTarget : IMonsterMovement
{
    private Transform _target;
    private float _speed;
    private float _reachDistance;

    public MoveToTarget(Transform target, float speed, float reachDistance)
    {
        _target = target;
        _speed = speed;
        _reachDistance = reachDistance;
    }

    public Vector3 GetVelocity(Transform transform)
    {
        if (_target == null) return Vector3.zero;
        return (_target.position - transform.position).normalized * _speed;
    }

    public void Move(Transform transform, float deltaTime)
    {
        Debug.Log("Обычное");

        if (_target == null) return;

        if (Vector3.Distance(transform.position, _target.position) <= _reachDistance)
        {
            GameObject.Destroy(transform.gameObject);
            return;
        }

        var direction = (_target.position - transform.position).normalized;
        transform.position += direction * _speed * deltaTime;
    }
}