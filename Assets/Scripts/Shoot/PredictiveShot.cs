using UnityEngine;

public class PredictiveShot : IShootingMode
{
    private GameObject _projectilePrefab;
    public GameObject ProjectilePrefab => _projectilePrefab;

    public void SetProjectilePrefab(GameObject prefab) => _projectilePrefab = prefab;

    public void Shoot(Transform shootPoint, Monster target)
    {
        if (_projectilePrefab == null || target == null) return;

        if (!TryGetAimPoint(shootPoint, target, out Vector3 interceptPoint))
            interceptPoint = target.transform.position;

        GameObject proj = Object.Instantiate(_projectilePrefab, shootPoint.position, Quaternion.identity);
        proj.transform.forward = (interceptPoint - shootPoint.position).normalized;
    }

    public bool TryGetAimPoint(Transform shootPoint, Monster target, out Vector3 aimPoint)
    {
        Vector3 pt = target.transform.position;
        Vector3 vt = target.GetVelocity();
        float s = _projectilePrefab.GetComponent<CannonProjectile>().m_speed;

        Vector3 dp = pt - shootPoint.position;
        float a = Vector3.Dot(vt, vt) - s * s;
        float b = 2 * Vector3.Dot(dp, vt);
        float c = Vector3.Dot(dp, dp);
        float disc = b * b - 4 * a * c;

        if (disc < 0) { aimPoint = pt; return false; }

        float sqrtDisc = Mathf.Sqrt(disc);
        float t1 = (-b + sqrtDisc) / (2 * a);
        float t2 = (-b - sqrtDisc) / (2 * a);
        float t = Mathf.Min(t1, t2);
        if (t < 0) t = Mathf.Max(t1, t2);
        if (t < 0) { aimPoint = pt; return false; }

        aimPoint = pt + vt * t;
        return true;
    }

    // Новые методы
    public Vector3 GetAimDirection(Transform shootPoint, Monster target)
    {
        if (TryGetAimPoint(shootPoint, target, out Vector3 aimPoint))
            return (aimPoint - shootPoint.position).normalized;

        return (target.transform.position - shootPoint.position).normalized;
    }

    public bool IsReadyToShoot(Transform shootPoint, Monster target, Quaternion currentRotation, float angleThreshold)
    {
        Vector3 dir = GetAimDirection(shootPoint, target);
        float angle = Quaternion.Angle(currentRotation, Quaternion.LookRotation(dir));
        return angle < angleThreshold;
    }
}
