using UnityEngine;

public class PredictiveShot : IShootingMode
{
    private GameObject _projectilePrefab;
    public GameObject ProjectilePrefab => _projectilePrefab;

    public void SetProjectilePrefab(GameObject prefab) => _projectilePrefab = prefab;

    public void Shoot(Transform shootPoint, Monster target)
    {
        if (_projectilePrefab == null || target == null)
            return;

        if (!TryGetAimPoint(shootPoint, target, out Vector3 interceptPoint, out float travelTime))
            interceptPoint = target.transform.position;

        CannonProjectile projectileComponent = _projectilePrefab.GetComponent<CannonProjectile>();
        if (projectileComponent == null)
            return;

        if (ShootingUtils.IsShieldBlocking(
            shootPoint,
            target._flyingShield,
            interceptPoint,
            projectileComponent.SphereCollider.radius,
            travelTime))
            return;

        GameObject projectileInstance = Object.Instantiate(_projectilePrefab, shootPoint.position, Quaternion.identity);
        projectileInstance.transform.forward = (interceptPoint - shootPoint.position).normalized;
    }

    public bool TryGetAimPoint(Transform shootPoint, Monster target, out Vector3 aimPoint)
    {
        return TryGetAimPoint(shootPoint, target, out aimPoint, out float _);
    }

    public bool TryGetAimPoint(Transform shootPoint, Monster target, out Vector3 aimPoint, out float travelTime)
    {
        aimPoint = target.transform.position;
        travelTime = 0f;

        if (_projectilePrefab == null || target == null)
            return false;

        Vector3 targetPosition = target.transform.position;
        Vector3 targetVelocity = target.GetVelocity();
        float projectileSpeed = _projectilePrefab.GetComponent<CannonProjectile>().m_speed;
        Vector3 displacementToTarget = targetPosition - shootPoint.position;

        float a = Vector3.Dot(targetVelocity, targetVelocity) - projectileSpeed * projectileSpeed;
        float b = 2 * Vector3.Dot(displacementToTarget, targetVelocity);
        float c = Vector3.Dot(displacementToTarget, displacementToTarget);

        float discriminant = b * b - 4 * a * c;
        if (discriminant < 0)
            return false;

        float sqrtDiscriminant = Mathf.Sqrt(discriminant);
        float timeOption1 = (-b + sqrtDiscriminant) / (2 * a);
        float timeOption2 = (-b - sqrtDiscriminant) / (2 * a);

        travelTime = Mathf.Min(timeOption1, timeOption2);
        if (travelTime < 0)
            travelTime = Mathf.Max(timeOption1, timeOption2);

        if (travelTime < 0)
            return false;

        aimPoint = targetPosition + targetVelocity * travelTime;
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
        Vector3 aimDirection = GetAimDirection(shootPoint, target);
        float angleDifference = Quaternion.Angle(currentRotation, Quaternion.LookRotation(aimDirection));
        return angleDifference < angleThreshold;
    }
}
