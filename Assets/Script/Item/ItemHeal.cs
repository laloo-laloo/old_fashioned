using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemHeal : Item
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
            playerHpSystem.HealPlayer(2); //체력 2 회복
        }
    }
}
