using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using static UnityEditor.Progress;

public class Enemy : MonoBehaviour
{
    public enum EnemyType
    {
        Scout,
        Fighter,
        Bomber,
        Tank,
        Interceptor
    }

    public ItemSpawner spawner;

    public float Hp;
    public float MaxHp;

    public float MoveSpeed;
    public float RotateSpeed;

    public float FireRange;
    public float fireSpeed;

    public Transform target;

    public EnemyAISystem _enemyAISystem;
    public EnemyMoveSystem _enemyMoveSystem;
    public EnemyFireSystem _enemyFireSystem;
    public EnemyHpSystem _enemyHpSystem;

    void Awake()
    {
        _enemyAISystem = GetComponent<EnemyAISystem>();
        _enemyMoveSystem = GetComponent<EnemyMoveSystem>();
        _enemyFireSystem = GetComponent<EnemyFireSystem>();
        _enemyHpSystem = GetComponent<EnemyHpSystem>();

        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        
    }

    private void OnDestroy()
    {
        Instantiate(spawner.gameObject, transform.position, Quaternion.identity);
    }
}
