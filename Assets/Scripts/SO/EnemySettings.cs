using UnityEngine;

[CreateAssetMenu(menuName = "Settings/EnemySettings")]
public class EnemySettings : ScriptableObject
{
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float hearingRadius = 8f;
    public float sightAngle = 60f;
    public float attackRange = 1.5f;
    public int damage = 20;
}
