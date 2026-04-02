using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemShield : Item
{
    protected override void Start()
    {
        base.Start();
    }

    public override void ActivateItem(GameObject player)
    {
        PlayerHpSystem playerHpSystem = player.GetComponent<PlayerHpSystem>();
        if (playerHpSystem != null)
        {
            playerHpSystem.ShieldOn(5); //5초 무적 활성화
        }
    }
}
