using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField]
    private Item[] _items;


    void Start()
    {
        Instantiate(_items[Random.Range(0,_items.Length)], transform.position, Quaternion.EulerAngles(90, 0, 0));
        Destroy(gameObject);
    }
}
