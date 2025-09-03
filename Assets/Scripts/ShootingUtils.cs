using UnityEngine;

public static class ShootingUtils
{
    public static Vector3 PredictTargetPosition(Monster target, float t)
    {
        if (target == null) return Vector3.zero;
        return target.transform.position + target.GetVelocity() * t;
    }

    public static Vector3 ClosestPointOnLine(Vector3 lineStart, Vector3 lineEnd, Vector3 point)
    {
        Vector3 lineDir = lineEnd - lineStart;
        float lineLength = lineDir.magnitude;
        lineDir.Normalize();

        float projected = Vector3.Dot(point - lineStart, lineDir);
        projected = Mathf.Clamp(projected, 0f, lineLength);

        return lineStart + lineDir * projected;
    }

    public static float GetSphereColliderWorldRadius(SphereCollider sc)
    {
        if (sc == null) return 0f;
        Vector3 lossy = sc.transform.lossyScale;
        float maxScale = Mathf.Max(Mathf.Abs(lossy.x), Mathf.Abs(lossy.y), Mathf.Abs(lossy.z));
        return sc.radius * maxScale;
    }

    public static bool IsShieldBlocking(Transform shootPoint, FlyingShield shield, Vector3 aimPoint, float projectileRadius, float tHit = 0f)
    {
        if (shield == null) return false;

        Vector3 predictedShieldPos = shield.GetPredictedPosition(tHit);
        float combinedRadius = shield.boxCollider.bounds.extents.magnitude + projectileRadius;

        Vector3 closestPoint = ClosestPointOnLine(shootPoint.position, aimPoint, predictedShieldPos);
        float distToShield = Vector3.Distance(predictedShieldPos, closestPoint);

        return distToShield < combinedRadius;
    }
}