using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHpSystem : MonoBehaviour
{
    public Enemy _enemy;

    public GameObject _hpBar;

    public Slider _hpSlider;

    void Start()
    {
        _enemy = GetComponent<Enemy>();
        _enemy.Hp = _enemy.MaxHp;
        _hpSlider.maxValue = _enemy.MaxHp;
    }

    void Update()
    {
        ChekeDead();
    }

    public void TakeDamage(float damage)
    {
        _enemy.Hp -=damage;
        _hpSlider.value = _enemy.Hp;
    }

    public void ChekeDead()
    {
        if (_hpSlider.value <= 0)
        {

            Destroy(gameObject);
        }
    }
}
