using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetGravity : MonoBehaviour
{
    public GameObject platform;
    Rigidbody2D rb;
    public float gravityForce;
    public float gravityDistance;
    public Vector2 platformMin;
    public Vector2 platformMax;


    float lookAngle;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        BoxCollider2D box = platform.GetComponent<BoxCollider2D>();
        Vector2 center = box.bounds.center;
        Vector2 extents = box.bounds.extents;

        platformMin = center - extents;
        platformMax = center + extents;
    }


    void Update()
    {
        Vector2 playerPos = transform.position;
        Vector2 closestPoint = new Vector2(
            Mathf.Clamp(playerPos.x, platformMin.x, platformMax.x),
            Mathf.Clamp(playerPos.y, platformMin.y, platformMax.y)
        );

        Vector2 direction = closestPoint - playerPos;
        float dist = direction.magnitude;

        if (dist < gravityDistance)
        {
            rb.AddForce(direction.normalized * (1.0f - dist / gravityDistance) * gravityForce);

            lookAngle = 90 + Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, lookAngle);
        }
    }

}
