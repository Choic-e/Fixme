using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float xSpeed = 1f;
    public float ySpeed = -2f;

    HurtSound hurtSound;

    void Start()
    {
        hurtSound = FindObjectOfType<HurtSound>();
    }

    void Update()
    {
        transform.position += new Vector3(xSpeed, ySpeed, 0) * Time.deltaTime;

        if (transform.position.y < -7f)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        Player player = col.GetComponent<Player>();

        if (player != null)
        {
            player.TakeDamage();
            hurtSound.DisplayARandomHurtText();
        }
    }
}
