using UnityEngine;

public class OrbitingMovement : IMonsterMovement
{
    private Transform _target;
    private float _radius;
    private float _speed;
    private float _angle; 

    public OrbitingMovement(Transform target, float radius, float speed)
    {
        _target = target;
        _radius = radius;
        _speed = speed;
        _angle = 0f; 
    }

    public Vector3 GetVelocity(Transform transform)
    {
        if (_target == null) return Vector3.zero;

        float anglePerSecond = _speed / _radius;
        float dx = -Mathf.Sin(_angle) * _radius * anglePerSecond;
        float dz = Mathf.Cos(_angle) * _radius * anglePerSecond;
        return new Vector3(dx, 0, dz);
    }

    public void Move(Transform transform, float deltaTime)
    {
        if (_target == null) return;

        _angle += _speed / _radius * deltaTime;

        Vector3 newPos = _target.position + new Vector3(Mathf.Cos(_angle), 0, Mathf.Sin(_angle)) * _radius;
        transform.position = newPos;
    }
}