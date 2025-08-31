using UnityEngine;

public class TrajectoryShooting : IShootingMode
{
    private GameObject _projectilePrefab;
    public GameObject ProjectilePrefab => _projectilePrefab;
    private ForceMode _forceMode = ForceMode.VelocityChange;
    private int _iterations = 10;
    private float _maxTime = 3f;
    private float _arcHeight = 10f;

    public void SetProjectilePrefab(GameObject prefab) => _projectilePrefab = prefab;

    public void Shoot(Transform shootPoint, Monster target)
    {
        if (_projectilePrefab == null || target == null) return;

        if (!TryGetAimPointAdvanced(shootPoint, target, out Vector3 aimPoint, out Vector3 initialVelocity, out _))
            return;

        if (float.IsNaN(initialVelocity.x) || float.IsNaN(initialVelocity.y) || float.IsNaN(initialVelocity.z)) return;

        GameObject proj = Object.Instantiate(_projectilePrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb == null) rb = proj.AddComponent<Rigidbody>();

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = true;
        rb.AddForce(initialVelocity, _forceMode);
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
            Vector3 displacementXZ = new Vector3(displacement.x, 0, displacement.z);
            float horizontalDistance = displacementXZ.magnitude;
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