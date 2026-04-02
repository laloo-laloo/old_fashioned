using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHpSystem : MonoBehaviour
{
    public Player _player;

    public Slider _hpSlider;

    public GameObject _hpBar;

    private bool _isShielded;

    void Start()
    {
        _player = GetComponent<Player>();
        _player.Hp = _player.MaxHp;
        _hpBar.SetActive(false);
    }

    void Update()
    {
        _hpSlider.value = _player.Hp;
    }

    public void TakeDamage(float damage)
    {
        if (_isShielded)
        {
            damage = 0;
        }
        
        _player.Hp -= damage;
        _hpSlider.value = _player.Hp;

        OnHpBar();

        Invoke("OffHpBar", 1f);

        if (_player.Hp <= 0)
        {
            PlayerDead();
        }
    }

    public void HealPlayer(float heal)
    {
        _player.Hp += heal;
        if (_player.Hp > _player.MaxHp)
        {
            _player.Hp = _player.MaxHp;
        }
        _hpSlider.value = _player.Hp;

        OnHpBar();

        Invoke("OffHpBar", 1f);
    }

    public void ShieldOn(float duration)
    {
        StartCoroutine(ShieldCoroutine(duration));
    }

    IEnumerator ShieldCoroutine(float duration)
    {
        _isShielded = true;
        _player.Shield.SetActive(true);
        yield return new WaitForSeconds(duration);
        _isShielded = false;
        _player.Shield.SetActive(false);
    }

    void OnHpBar()
    {
        _hpBar.SetActive(true);
    }

    void OffHpBar()
    {
        _hpBar.SetActive(false);
    }

    void PlayerDead()
    {
        if (_hpSlider.value <= 0)
        {
            Destroy(gameObject);
        }
    }
}
