using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HpSlider : MonoBehaviour
{
    Camera cam;

    public Transform target;

    public float height;
    public float distance;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = target.position + target.right * distance + Vector3.up * height;

        transform.forward = cam.transform.forward;
    }

}
