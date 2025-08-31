using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IShootingMode
{
    GameObject ProjectilePrefab { get; }
    void Shoot(Transform shootPoint, Monster target);
    bool TryGetAimPoint(Transform shootPoint, Monster target, out Vector3 aimPoint);

    // Новые методы
    Vector3 GetAimDirection(Transform shootPoint, Monster target);
    bool IsReadyToShoot(Transform shootPoint, Monster target, Quaternion currentRotation, float angleThreshold);
    void SetProjectilePrefab(GameObject prefab);
}
