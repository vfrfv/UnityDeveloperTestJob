using UnityEngine;

public interface IMonsterMovement
{
    Vector3 GetVelocity(Transform transform);
    void Move(Transform transform, float deltaTime);
}
