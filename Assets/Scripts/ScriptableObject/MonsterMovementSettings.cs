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

    [Header("Орбитальное движение")]
    public float orbitRadius = 3f;   
    public float orbitSpeed = 2f;

    [Header("Движение по точкам")]
    public float waypointsSpeed = 3f;
}
