using System;
using UnityEngine;

public class MoveForward_2 : MonoBehaviour
{
    private float speed = 6.0f;

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
