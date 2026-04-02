using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomingBullet : Bullet
{
    private float _turnSpeed = 200f;

    protected override void Start()
    {
        base.Start();
        _target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void Move()
    {
        if(_target != null)
        {
            Vector3 direction = _target.position - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _turnSpeed * Time.deltaTime);
        }

        base.Move();
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        if(other.CompareTag("Enemy"))
        {
            EnemyHpSystem enemyHpSystem = other.GetComponent<EnemyHpSystem>();
            if(enemyHpSystem != null)
            {
                enemyHpSystem.TakeDamage(_damage);
            }
        }
        if(other.CompareTag("Player"))
        {
            PlayerHpSystem playerHpSystem = other.GetComponent<PlayerHpSystem>();
            if(playerHpSystem != null)
            {
                playerHpSystem.TakeDamage(_damage);
            }
        }
    }
}

