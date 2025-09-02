using UnityEngine;

public class PredictiveShot : IShootingMode
{
    private GameObject _projectilePrefab;
    public GameObject ProjectilePrefab => _projectilePrefab;
    public void SetProjectilePrefab(GameObject prefab) => _projectilePrefab = prefab;

    public void Shoot(Transform shootPoint, Monster target)
    {
        if (_projectilePrefab == null || target == null) return;

        Vector3 interceptPoint;
        float time;

        if (!TryGetAimPoint(shootPoint, target, out interceptPoint, out time))
            interceptPoint = target.transform.position;

        if (!IsPathClearOfShield(shootPoint, target, interceptPoint, time))
            return;

        GameObject proj = Object.Instantiate(_projectilePrefab, shootPoint.position, Quaternion.identity);
        proj.transform.forward = (interceptPoint - shootPoint.position).normalized;
    }

    // Реализация интерфейса
    public bool TryGetAimPoint(Transform shootPoint, Monster target, out Vector3 aimPoint)
    {
        return TryGetAimPoint(shootPoint, target, out aimPoint, out float _);
    }

    public bool TryGetAimPoint(Transform shootPoint, Monster target, out Vector3 aimPoint, out float time)
    {
        aimPoint = target.transform.position;
        time = 0f;

        if (_projectilePrefab == null || target == null)
            return false;

        Vector3 pt = target.transform.position;
        Vector3 vt = target.GetVelocity();
        float s = _projectilePrefab.GetComponent<CannonProjectile>().m_speed;

        Vector3 dp = pt - shootPoint.position;
        float a = Vector3.Dot(vt, vt) - s * s;
        float b = 2 * Vector3.Dot(dp, vt);
        float c = Vector3.Dot(dp, dp);

        float disc = b * b - 4 * a * c;
        if (disc < 0) return false;

        float sqrtDisc = Mathf.Sqrt(disc);
        float t1 = (-b + sqrtDisc) / (2 * a);
        float t2 = (-b - sqrtDisc) / (2 * a);
        time = Mathf.Min(t1, t2);

        if (time < 0) time = Mathf.Max(t1, t2);
        if (time < 0) return false;

        aimPoint = pt + vt * time;
        return true;
    }

    public Vector3 GetAimDirection(Transform shootPoint, Monster target)
    {
        if (TryGetAimPoint(shootPoint, target, out Vector3 aimPoint, out float _))
            return (aimPoint - shootPoint.position).normalized;

        return (target.transform.position - shootPoint.position).normalized;
    }

    public bool IsReadyToShoot(Transform shootPoint, Monster target, Quaternion currentRotation, float angleThreshold)
    {
        Vector3 dir = GetAimDirection(shootPoint, target);
        float angle = Quaternion.Angle(currentRotation, Quaternion.LookRotation(dir));
        return angle < angleThreshold;
    }

    // Проверка щита
    public bool IsPathClearOfShield(Transform shootPoint, Monster target, Vector3 aimPoint, float tHit)
    {
        if (_projectilePrefab == null || target == null) return false;

        CannonProjectile projectile = _projectilePrefab.GetComponent<CannonProjectile>();
        if (projectile == null) return false;

        // вот тут мы берём щит прямо у монстра
        FlyingShield shield = target._flyingShield;
        if (shield != null)
        {
            // предсказываем позицию щита в момент столкновения
            Vector3 predictedShieldPos = shield.GetPredictedPosition(tHit);

            // радиусы = "ширина щита" + "радиус снаряда"
            float combinedRadius = shield.boxCollider.bounds.extents.magnitude + projectile.SphereCollider.radius;

            // ближайшая точка на траектории пули к центру щита
            Vector3 closestPoint = ClosestPointOnLine(shootPoint.position, aimPoint, predictedShieldPos);
            float distToShield = Vector3.Distance(predictedShieldPos, closestPoint);

            if (distToShield < combinedRadius)
                return false; // столкновение — не стреляем
        }

        return true;
    }

    private Vector3 ClosestPointOnLine(Vector3 lineStart, Vector3 lineEnd, Vector3 point)
    {
        Vector3 lineDir = lineEnd - lineStart;
        float lineLength = lineDir.magnitude;
        lineDir.Normalize();
        float projected = Vector3.Dot(point - lineStart, lineDir);
        projected = Mathf.Clamp(projected, 0f, lineLength);
        return lineStart + lineDir * projected;
    }
}
