using UnityEngine;

public class WaypointsMovement : IMonsterMovement
{
    private Transform[] _waypoints;
    private int _currentIndex = 0;
    private float _speed;
    private Vector3 _currentVelocity;

    public WaypointsMovement(Transform[] waypoints, float speed)
    {
        _waypoints = waypoints;
        _speed = speed;
        _currentVelocity = Vector3.zero;
    }

    public Vector3 GetVelocity(Transform transform)
    {
        return _currentVelocity;
    }

    public void Move(Transform transform, float deltaTime)
    {
        if (_waypoints.Length == 0) return;

        Vector3 targetPos = _waypoints[_currentIndex].position;
        Vector3 direction = targetPos - transform.position;
        float distanceThisFrame = _speed * deltaTime;

        if (direction.magnitude <= distanceThisFrame)
        {
            // Двигаемся точно до точки
            transform.position = targetPos;
            _currentIndex = (_currentIndex + 1) % _waypoints.Length;

            // После смены точки скорость в этом кадре = ноль
            _currentVelocity = Vector3.zero;
        }
        else
        {
            // Плавное движение к цели
            _currentVelocity = direction.normalized * _speed;
            transform.position += _currentVelocity * deltaTime;
        }
    }
}
