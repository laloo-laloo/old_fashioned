using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
//using static UnityEditor.Experimental.GraphView.GraphView;

public class EnemyMoveSystem : MonoBehaviour
{
    private Enemy _enemy;

    void Start()
    {
        _enemy = GetComponent<Enemy>();
    }

    Vector3 targetPosition;

    public Rigidbody _rigid;

    public void MoveTo(Vector3 target)
    {
        targetPosition = (target - transform.position).normalized;
        targetPosition.y = 0;

        Move();
    }

    void Move()
    {
        Vector3 dir = targetPosition * _enemy.MoveSpeed;
        _rigid.velocity = new Vector3(dir.x, _rigid.velocity.y, dir.z);
    }

    public void RotateTo(Vector3 target)
    {
        targetPosition = target;
        Rotate();
    }

    void Rotate()
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0; // 수평 회전만 고려

        if (direction == Vector3.zero)
        {
            return; // 방향이 없으면 회전하지 않음
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _enemy.RotateSpeed * Time.deltaTime);
    }
}
