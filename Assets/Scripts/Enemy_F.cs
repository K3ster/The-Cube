using Unity.VisualScripting;
using UnityEngine;

public class Enemy_F : Enemy
{
    protected float Position_y;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        base.Awake();
        float Position_y = transform.position.y; 
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        transform.position.Set(transform.position.x, Position_y, transform.position.z);
    }
}
