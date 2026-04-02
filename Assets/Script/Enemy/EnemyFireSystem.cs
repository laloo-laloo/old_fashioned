using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFireSystem : MonoBehaviour
{
    private Enemy _enemy;

    public Transform Firepoint;
    public GameObject Bullet;

    void Start()
    {
        _enemy = GetComponent<Enemy>();
    }

    public void FireTo()
    {
        Fire();
    }

    protected void Fire()
    {
        Instantiate(Bullet, Firepoint.position, Firepoint.rotation);
    }
}
