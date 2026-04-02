using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NomalBullet : Bullet
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void Move()
    {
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
