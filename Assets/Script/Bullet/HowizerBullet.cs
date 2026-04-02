using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HowizerBullet : Bullet
{
    Vector3 _startPosition;
    Vector3 _targetPosition;

    float _timer;

    public float _travelTime;
    public float _arcHeight;

    public float _explosionRadius;

    public GameObject _explosionwarning;
    GameObject _warningInstance;

    private float _errorRange = 10f;

    protected override void Start()
    {
        base.Start();

        _startPosition = transform.position;

        Transform playerPosition = GameObject.FindGameObjectWithTag("Player").transform;

        Vector2 rendomOffset = Random.insideUnitCircle * _errorRange;

        _targetPosition = playerPosition.position + new Vector3(rendomOffset.x, 0f, rendomOffset.y);

        Vector3 warningPosition = _targetPosition;
        warningPosition.y = 1.5f;

        _warningInstance = Instantiate(_explosionwarning, warningPosition, Quaternion.identity);
        _warningInstance.transform.localScale = new Vector3(0, 0.05f, 0);
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void Move()
    {
        _timer += Time.deltaTime;

        float time = _timer / _travelTime;

        Vector3 position = Vector3.Lerp(_startPosition, _targetPosition, time);

        position.y += _arcHeight * Mathf.Sin(Mathf.PI * time);

        transform.position = position;

        if (_warningInstance != null)
        {
            _warningInstance.transform.localScale = new Vector3(time * _explosionRadius * 2, 0.05f, time * _explosionRadius * 2);
        }

        if (time >= 1f)
        {
            Explosion();
            Destroy(gameObject);
        }
    }

    

    void Explosion()
    {
        Collider[] explosiveRange = Physics.OverlapSphere(transform.position, _explosionRadius);

        foreach(Collider collider in explosiveRange)
        {
            if (collider.CompareTag("Enemy"))
            {
                EnemyHpSystem enemyHpSystem = collider.GetComponent<EnemyHpSystem>();
                if (enemyHpSystem != null)
                {
                    enemyHpSystem.TakeDamage(_damage);
                }
            }
            if (collider.CompareTag("Player"))
            {
                PlayerHpSystem playerHpSystem = collider.GetComponent<PlayerHpSystem>();
                if (playerHpSystem != null)
                {
                    playerHpSystem.TakeDamage(_damage);
                }
            }
        }

        Destroy(gameObject);

        if(_warningInstance != null)
        {
            Destroy(_warningInstance);
        }
    }

    protected override void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Player"))
        {
            
        }
    }
}
