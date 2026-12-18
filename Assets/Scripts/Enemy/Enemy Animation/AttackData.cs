using UnityEngine;
using System.Collections.Generic;
/// <summary>
/// One enemy attack's settings. Create via Assets > Create > Enemies > Attack Data.
/// The same asset can be shared by several enemy types.
/// </summary>
[CreateAssetMenu(fileName = "NewAttack", menuName = "Enemies/Attack Data")]
public class AttackData : ScriptableObject
{
    [Header("Animation")]
    [Tooltip("Must match this attack's AttackIndex condition in the Animator Controller.")]
    public int animationIndex;

    [Header("Movement")]
    public bool stopsMovement;

    [Header("Spawn")]
    public GameObject spawnPrefab;
    public Vector3 spawnOffset;
    public bool parentToSpawnPoint;
    public int spawnHitPointIndex;

    [Header("Stats")]
    public int damage = 10;

    [Header("Hit Point Indices")]
    public List<int> hitPointIndices;


    [Tooltip("How close the target must be before the enemy will start this attack.")]
    [Min(0f)] public float range = 2f;

    [Tooltip("Radius of the damage check around the hit point when the attack lands.")]
    [Min(0f)] public float hitRadius = 1f;

    [Tooltip("Seconds before this specific attack can be used again.")]
    [Min(0f)] public float cooldown = 2f;

    [Tooltip("Failsafe: the attack ends after this many seconds if the AttackFinished animation event never fires.")]
    [Min(0.1f)] public float maxDuration = 2f;
}
