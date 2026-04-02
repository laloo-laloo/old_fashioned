using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Hp")]
    public float Hp;
    public float MaxHp;

    public float MoveSpeed;
    public float RotateSpeed;
    
    public PlayerHpSystem _playerHpSystem;
    public PlayerMoveSystem _playerMoveSystem;

    public GameObject Shield;
    public GameObject SpeedUp;

    void Awake()
    {
        _playerHpSystem = GetComponent<PlayerHpSystem>();
        _playerMoveSystem = GetComponent<PlayerMoveSystem>();
    }

    void Start()
    {

    }

    void Update()
    {
        
    }

    private void OnDestroy()
    {
        GameManager.Instance.GameOver();
    }
}
