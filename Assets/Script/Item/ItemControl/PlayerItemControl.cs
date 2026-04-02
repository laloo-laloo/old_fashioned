using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerItemControl : MonoBehaviour
{
    [SerializeField]
    private Item[] _items;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            Item item = other.GetComponent<Item>();
            
            if (item != null)
            {
                item.ActivateItem(gameObject);
                Destroy(other.gameObject);
            }
        }
    }
}
