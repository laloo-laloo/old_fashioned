using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType
    {
        Heal,
        SpeedUp,
        Shield
    }
    public ItemType _itemType;

    public int _lifeTime;

    [HideInInspector]
    public Sprite _itemSprite;

    private void Awake()
    {
        _itemSprite = GetComponent<SpriteRenderer>().sprite;
    }

    protected virtual void Start()
    {
        Destroy(gameObject, _lifeTime);
    }

    public virtual void ActivateItem(GameObject player)
    {

    }
}
