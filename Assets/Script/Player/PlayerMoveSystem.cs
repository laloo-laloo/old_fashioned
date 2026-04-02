using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveSystem : MonoBehaviour
{
    private Player _player;

    [Header("Rotation")]
    [SerializeField] private float _playerTiltAmount;
    [SerializeField] private float _playerTiltsmooth;

    public Rigidbody _rigid;

    private float currentTilt;

    void Awake()
    {
        _player = GetComponent<Player>();
    }

    void Update()
    {
        UpdateMoveSystem();
        UpdateRotationSystem();
    }

    private void LateUpdate()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x , 130, 250);
        pos.z = Mathf.Clamp(pos.z, 74, 136);

        transform.position = pos;
    }

    void UpdateMoveSystem()
    {
        Vector3 move = transform.forward * _player.MoveSpeed;
        _rigid.velocity = new Vector3(move.x, _rigid.velocity.y, move.z);
    }

    void UpdateRotationSystem()
    {
        float input = Input.GetAxis("Horizontal"); // A,D

        // 기울기
        float targetTilt = -input * _playerTiltAmount;
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, Time.deltaTime * _playerTiltsmooth);

        // 회전
        transform.Rotate(Vector3.up * input * _player.RotateSpeed * Time.deltaTime);

        transform.localRotation = Quaternion.Euler(0, transform.eulerAngles.y, currentTilt);
    }

    public void SpeedUp(float speedUpAmount, float duration)
    {
        StartCoroutine(SpeedUpCoroutine(speedUpAmount, duration));
    }

    IEnumerator SpeedUpCoroutine(float speedUpAmount, float duration)
    {
        _player.MoveSpeed += speedUpAmount;
        _player.SpeedUp.SetActive(true);
        yield return new WaitForSeconds(duration);
        _player.MoveSpeed -= speedUpAmount;
        _player.SpeedUp.SetActive(false);
    }
}
