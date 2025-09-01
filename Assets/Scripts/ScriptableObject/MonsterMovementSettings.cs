using UnityEngine;

[CreateAssetMenu(fileName = "MonsterMovementSettings", menuName = "Monster/Movement Settings")]
public class MonsterMovementSettings : ScriptableObject
{
    [Header("Общие настройки")]
    public MovementMode movementMode = MovementMode.ConstantSpeed;
    public float defaultSpeed = 3f;
    public float reachDistance = 0.5f;

    [Header("Ускорение (для Accelerating режима)")]
    public float acceleration = 1f;
}
