using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyAISystem : MonoBehaviour
{
    private Enemy _enemy;

    float _fireTimer;

    void Start()
    {
        _enemy = GetComponent<Enemy>();
        _fireTimer = Random.Range(0f, _enemy.fireSpeed);
    }

    void Update()
    {
        _fireTimer += Time.deltaTime;

        if (_enemy.target != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, _enemy.target.position);

            Rotate();

            if (distanceToTarget > _enemy.FireRange)
            {
                Move();
            }
            else
            {
                if (_fireTimer >= _enemy.fireSpeed)
                {
                    Fire();
                    _fireTimer = 0f;
                }
            }
        }
    }

    void Move()
    {
        if(_enemy.target == null)
            return;

        _enemy._enemyMoveSystem.MoveTo(_enemy.target.position);
    }

    void Rotate()
    {   if(_enemy.target == null)
            return;
        _enemy._enemyMoveSystem.RotateTo(_enemy.target.position);
    }

    void Fire()
    {
        if(_enemy.target != null)
        {
            _enemy._enemyFireSystem.FireTo();
        }
    }
}
