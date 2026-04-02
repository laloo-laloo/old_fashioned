using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpeedUp : Item
{
    protected override void Start()
    {
        base.Start();
    }

    public override void ActivateItem(GameObject player)
    {
        PlayerMoveSystem playerMoveSystem = player.GetComponent<PlayerMoveSystem>();

        if (playerMoveSystem != null)
        {
            playerMoveSystem.SpeedUp(8, 10); //이동 속도를 8만큼 증가시키고, 지속 시간은 10초로 설정
        }
    }
    
}
