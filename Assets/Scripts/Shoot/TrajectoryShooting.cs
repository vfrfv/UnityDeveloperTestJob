using UnityEngine;

public class TrajectoryShooting : IShootingMode
{
    private GameObject _projectilePrefab;
    private ForceMode _forceMode = ForceMode.VelocityChange;
    private int _iterationCount = 10;
    private float _maxFlightTime = 3f;
    private float _arcHeight = 10f;
    private float _shieldTolerance = 0.7f;
    private Monster _currentTarget;
    private float _shieldSafetyMultiplier = 1.4f;

    public void SetProjectilePrefab(GameObject prefab) => _projectilePrefab = prefab;
    public GameObject ProjectilePrefab => _projectilePrefab;

    public void Shoot(Transform shootPoint, Monster target)
    {
        if (_projectilePrefab == null || target == null) return;

        _currentTarget = target;
        UpdateShieldTolerance();

        if (!TryGetAimPointAdvanced(shootPoint, target, out Vector3 aimPoint, out Vector3 initialVelocity, out _))
            return;

        Projectile projectileComponent = _projectilePrefab.GetComponent<Projectile>();
        float projectileRadius = projectileComponent != null ? GetSphereColliderWorldRadius(projectileComponent.SphereCollider) : 0.05f;

        if (IsShieldBlocking(shootPoint, target, aimPoint, initialVelocity, projectileRadius))
            return;

        GameObject projectileInstance = Object.Instantiate(_projectilePrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rigidbody = projectileInstance.GetComponent<Rigidbody>();
        if (rigidbody == null) rigidbody = projectileInstance.AddComponent<Rigidbody>();

        rigidbody.velocity = Vector3.zero;
        rigidbody.angularVelocity = Vector3.zero;
        rigidbody.useGravity = true;
        rigidbody.AddForce(initialVelocity, _forceMode);
    }

    private void UpdateShieldTolerance()
    {
        if (_projectilePrefab == null || _currentTarget == null) return;

        Projectile projectileComponent = _projectilePrefab.GetComponent<Projectile>();
        float projectileRadius = projectileComponent != null ? GetSphereColliderWorldRadius(projectileComponent.SphereCollider) : 0.05f;

        float shieldRadius = _currentTarget._flyingShield != null ? _currentTarget._flyingShield.radius : 0f;
        _shieldTolerance = (shieldRadius + projectileRadius) * _shieldSafetyMultiplier;
    }

    private bool IsShieldBlocking(Transform shootPoint, Monster target, Vector3 predictedPosition, Vector3 initialVelocity, float projectileRadius)
    {
        FlyingShield shield = target._flyingShield;
        if (shield == null) return false;

        float flightTime = (predictedPosition - shootPoint.position).magnitude / initialVelocity.magnitude;
        Vector3 futureShieldPosition = GetShieldFuturePosition(shield, predictedPosition, flightTime);

        float debugLineSize = 0.3f;
        Debug.DrawLine(futureShieldPosition + Vector3.up * debugLineSize, futureShieldPosition - Vector3.up * debugLineSize, Color.magenta, 0.5f);
        Debug.DrawLine(futureShieldPosition + Vector3.right * debugLineSize, futureShieldPosition - Vector3.right * debugLineSize, Color.magenta, 0.5f);
        Debug.DrawLine(futureShieldPosition + Vector3.forward * debugLineSize, futureShieldPosition - Vector3.forward * debugLineSize, Color.magenta, 0.5f);

        Vector3 shotDirection = (predictedPosition - shootPoint.position).normalized;
        float shotDistance = (predictedPosition - shootPoint.position).magnitude;
        float projectedDistance = Vector3.Dot(futureShieldPosition - shootPoint.position, shotDirection);
        Vector3 closestPointOnLine = shootPoint.position + shotDirection * Mathf.Clamp(projectedDistance, 0f, shotDistance);
        float distanceToShield = Vector3.Distance(closestPointOnLine, futureShieldPosition);

        return distanceToShield < _shieldTolerance;
    }

    private Vector3 GetShieldFuturePosition(FlyingShield shield, Vector3 predictedPosition, float flightTime)
    {
        Vector3 rotationAxis = shield.localAxis.normalized;
        Vector3 offsetFromParent = shield.transform.position - shield.transform.parent.position;
        float rotationAngle = shield.angularSpeed * flightTime;
        Quaternion rotation = Quaternion.AngleAxis(rotationAngle, rotationAxis);
        Vector3 rotatedOffset = rotation * offsetFromParent;
        return predictedPosition + rotatedOffset + shield.offset;
    }

    private float GetSphereColliderWorldRadius(SphereCollider sphereCollider)
    {
        if (sphereCollider == null) return 0f;
        Vector3 worldScale = sphereCollider.transform.lossyScale;
        float maxScale = Mathf.Max(Mathf.Abs(worldScale.x), Mathf.Abs(worldScale.y), Mathf.Abs(worldScale.z));
        return sphereCollider.radius * maxScale;
    }

    public bool TryGetAimPoint(Transform shootPoint, Monster target, out Vector3 aimPoint)
    {
        Vector3 initialVelocity, aimDirection;
        return TryGetAimPointAdvanced(shootPoint, target, out aimPoint, out initialVelocity, out aimDirection);
    }

    public Vector3 GetAimDirection(Transform shootPoint, Monster target)
    {
        TryGetAimPointAdvanced(shootPoint, target, out _, out Vector3 velocity, out _);
        return velocity.normalized;
    }

    public bool IsReadyToShoot(Transform shootPoint, Monster target, Quaternion currentRotation, float angleThreshold)
    {
        Vector3 aimDirection = GetAimDirection(shootPoint, target);
        float angleDifference = Quaternion.Angle(currentRotation, Quaternion.LookRotation(aimDirection));
        return angleDifference < angleThreshold;
    }

    public bool TryGetAimPointAdvanced(Transform shootPoint, Monster target, out Vector3 aimPoint, out Vector3 initialVelocity, out Vector3 aimDirection)
    {
        aimPoint = target.transform.position;
        initialVelocity = Vector3.zero;
        aimDirection = Vector3.forward;

        if (_projectilePrefab == null || target == null) return false;

        Vector3 targetVelocity = target.GetVelocity();
        Vector3 predictedPosition = target.transform.position;
        float gravityMagnitude = Mathf.Abs(Physics.gravity.y);
        float flightTime = Mathf.Clamp((predictedPosition - shootPoint.position).magnitude / 10f, 0.1f, _maxFlightTime);

        for (int i = 0; i < _iterationCount; i++)
        {
            predictedPosition = target.transform.position + targetVelocity * flightTime;
            Vector3 displacement = predictedPosition - shootPoint.position;

            float verticalSpeed = Mathf.Sqrt(2f * gravityMagnitude * _arcHeight);
            float timeUp = verticalSpeed / gravityMagnitude;
            float verticalDifference = displacement.y - _arcHeight;
            float timeDown = verticalDifference >= 0f ? Mathf.Sqrt(2f * verticalDifference / gravityMagnitude) : 0f;
            flightTime = timeUp + timeDown;
            if (flightTime <= 0.01f) flightTime = 0.01f;
        }

        Vector3 horizontalDirection = new Vector3(predictedPosition.x - shootPoint.position.x, 0, predictedPosition.z - shootPoint.position.z).normalized;
        Vector3 velocityXZ = horizontalDirection * new Vector3(predictedPosition.x - shootPoint.position.x, 0, predictedPosition.z - shootPoint.position.z).magnitude / flightTime;
        float verticalVelocity = (predictedPosition.y - shootPoint.position.y + 0.5f * gravityMagnitude * flightTime * flightTime) / flightTime;

        initialVelocity = velocityXZ + Vector3.up * verticalVelocity;
        aimDirection = initialVelocity.normalized;
        aimPoint = predictedPosition;
        return true;
    }
}