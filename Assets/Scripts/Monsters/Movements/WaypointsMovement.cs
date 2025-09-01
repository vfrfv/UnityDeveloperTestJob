using UnityEngine;

public class WaypointsMovement : IMonsterMovement
{
    private Transform[] _waypoints;
    private int _currentIndex = 0;
    private float _speed;

    public WaypointsMovement(Transform[] waypoints, float speed)
    {
        _waypoints = waypoints;
        _speed = speed;
    }

    public Vector3 GetVelocity(Transform transform)
    {
        if (_waypoints.Length == 0) return Vector3.zero;
        Vector3 direction = (_waypoints[_currentIndex].position - transform.position).normalized;
        return direction * _speed;
    }

    public void Move(Transform transform, float deltaTime)
    {
        if (_waypoints.Length == 0) return;

        Vector3 targetPos = _waypoints[_currentIndex].position;
        Vector3 direction = targetPos - transform.position;
        float distanceThisFrame = _speed * deltaTime;

        if (direction.magnitude <= distanceThisFrame)
        {
            transform.position = targetPos;
            _currentIndex = (_currentIndex + 1) % _waypoints.Length;
        }
        else
        {
            transform.position += direction.normalized * distanceThisFrame;
        }
    }
}
