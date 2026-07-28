using UnityEngine;

[CreateAssetMenu(fileName = "CreepData", menuName = "Game/CreepData")]
public class CreepData : ScriptableObject
{
    [Header("Health")]
    public float maxHealth = 100f;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float stoppingDistance = 1f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackRange = 2f;
    public float attackCooldown = 1f;
}