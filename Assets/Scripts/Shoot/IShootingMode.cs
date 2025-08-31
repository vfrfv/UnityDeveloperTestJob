using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IShootingMode
{
    GameObject ProjectilePrefab { get; }

    void Shoot(Transform shootPoint, Monster target);
    bool TryGetAimPoint(Transform shootPoint, Monster target, out Vector3 aimPoint);
    void SetProjectilePrefab(GameObject prefab);
}
