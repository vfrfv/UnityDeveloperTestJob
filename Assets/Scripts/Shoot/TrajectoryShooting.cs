using UnityEngine;

public class TrajectoryShooting : IShootingMode
{
    private GameObject _projectilePrefab;

    private ForceMode _forceMode = ForceMode.VelocityChange;
    private int _iterations = 10;
    private float _maxTime = 3f;
    private float _arcHeight = 10f;
    private float _shieldTolerance = 0.7f; // вычисляется автоматически
    private Monster _target;
    private float _shieldSafetyFactor = 1.4f; // коэффициент запаса для погрешности

    public void SetProjectilePrefab(GameObject prefab) => _projectilePrefab = prefab;
    public GameObject ProjectilePrefab => _projectilePrefab;

    public void Shoot(Transform shootPoint, Monster target)
    {
        if (_projectilePrefab == null || target == null) return;

        _target = target;
        UpdateShieldTolerance(); // вычисляем погрешность перед стрельбой

        if (!TryGetAimPointAdvanced(shootPoint, target, out Vector3 aimPoint, out Vector3 initialVelocity, out _))
            return;

        Projectile projectile = _projectilePrefab.GetComponent<Projectile>();
        float projRadius = projectile != null ? GetSphereColliderWorldRadius(projectile.SphereCollider) : 0.05f;

        if (IsShieldBlocking(shootPoint, target, aimPoint, initialVelocity, projRadius))
            return;

        GameObject proj = Object.Instantiate(_projectilePrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb == null) rb = proj.AddComponent<Rigidbody>();

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = true;
        rb.AddForce(initialVelocity, _forceMode);
    }

    private void UpdateShieldTolerance()
    {
        if (_projectilePrefab == null || _target == null) return;

        Projectile projectile = _projectilePrefab.GetComponent<Projectile>();
        float projRadius = projectile != null ? GetSphereColliderWorldRadius(projectile.SphereCollider) : 0.05f;

        float shieldRadius = 0f;
        if (_target._flyingShield != null)
            shieldRadius = _target._flyingShield.radius;

        // Автоматическая погрешность с коэффициентом безопасности
        _shieldTolerance = (shieldRadius + projRadius) * _shieldSafetyFactor;
    }

    private bool IsShieldBlocking(Transform shootPoint, Monster target, Vector3 predictedPos, Vector3 initialVelocity, float projRadius)
    {
        FlyingShield shield = target._flyingShield;
        if (shield == null) return false;

        float tFlight = (predictedPos - shootPoint.position).magnitude / initialVelocity.magnitude;
        Vector3 shieldFuturePos = GetShieldFuturePosition(shield, predictedPos, tFlight);

        // Визуализация фиолетового крестика
        float size = 0.3f;
        Debug.DrawLine(shieldFuturePos + Vector3.up * size, shieldFuturePos - Vector3.up * size, Color.magenta, 0.5f);
        Debug.DrawLine(shieldFuturePos + Vector3.right * size, shieldFuturePos - Vector3.right * size, Color.magenta, 0.5f);
        Debug.DrawLine(shieldFuturePos + Vector3.forward * size, shieldFuturePos - Vector3.forward * size, Color.magenta, 0.5f);

        Vector3 lineDir = (predictedPos - shootPoint.position).normalized;
        float lineLength = (predictedPos - shootPoint.position).magnitude;
        float projected = Vector3.Dot(shieldFuturePos - shootPoint.position, lineDir);
        Vector3 closestPoint = shootPoint.position + lineDir * Mathf.Clamp(projected, 0f, lineLength);
        float dist = Vector3.Distance(closestPoint, shieldFuturePos);

        return dist < _shieldTolerance;
    }

    private Vector3 GetShieldFuturePosition(FlyingShield shield, Vector3 predictedPos, float flightTime)
    {
        Vector3 axis = shield.localAxis.normalized;
        Vector3 offset = shield.transform.position - shield.transform.parent.position; // текущее смещение щита относительно цели
        float angle = shield.angularSpeed * flightTime;
        Quaternion rotation = Quaternion.AngleAxis(angle, axis);
        Vector3 rotatedOffset = rotation * offset;
        return predictedPos + rotatedOffset + shield.offset;
    }

    private float GetSphereColliderWorldRadius(SphereCollider sc)
    {
        if (sc == null) return 0f;
        Vector3 lossy = sc.transform.lossyScale;
        float maxScale = Mathf.Max(Mathf.Abs(lossy.x), Mathf.Abs(lossy.y), Mathf.Abs(lossy.z));
        return sc.radius * maxScale;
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
        Vector3 dir = GetAimDirection(shootPoint, target);
        float angle = Quaternion.Angle(currentRotation, Quaternion.LookRotation(dir));
        return angle < angleThreshold;
    }

    public bool TryGetAimPointAdvanced(Transform shootPoint, Monster target, out Vector3 aimPoint, out Vector3 initialVelocity, out Vector3 aimDirection)
    {
        aimPoint = target.transform.position;
        initialVelocity = Vector3.zero;
        aimDirection = Vector3.forward;

        if (_projectilePrefab == null || target == null) return false;

        Vector3 targetVelocity = target.GetVelocity();
        Vector3 predictedPos = target.transform.position;

        float g = Mathf.Abs(Physics.gravity.y);
        float t = Mathf.Clamp((predictedPos - shootPoint.position).magnitude / 10f, 0.1f, _maxTime);

        for (int i = 0; i < _iterations; i++)
        {
            predictedPos = target.transform.position + targetVelocity * t;
            Vector3 displacement = predictedPos - shootPoint.position;

            float vy = Mathf.Sqrt(2f * g * _arcHeight);
            float tUp = vy / g;
            float yDiff = displacement.y - _arcHeight;
            float tDown = yDiff >= 0f ? Mathf.Sqrt(2f * yDiff / g) : 0f;
            t = tUp + tDown;
            if (t <= 0.01f) t = 0.01f;
        }

        Vector3 horizontalDir = new Vector3(predictedPos.x - shootPoint.position.x, 0, predictedPos.z - shootPoint.position.z).normalized;
        Vector3 velocityXZ = horizontalDir * new Vector3(predictedPos.x - shootPoint.position.x, 0, predictedPos.z - shootPoint.position.z).magnitude / t;
        float vyFinal = (predictedPos.y - shootPoint.position.y + 0.5f * g * t * t) / t;

        initialVelocity = velocityXZ + Vector3.up * vyFinal;
        aimDirection = initialVelocity.normalized;
        aimPoint = predictedPos;
        return true;
    }
}
