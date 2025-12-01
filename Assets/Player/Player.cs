using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public int hp = 3;
    public Image hpFill;  
    public int maxHp = 3;

    bool canDash = true;
    CameraShake camShake;

    void Start()
    {
        hp = maxHp;
        UpdateHPBar();

        camShake = FindObjectOfType<CameraShake>();
    }

    void Update()
    {
        Move();
        Dash();
    }

    void Move()
    {
        Vector3 move = Vector3.zero;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            move.y += 1;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            move.y -= 1;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            move.x -= 1;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            move.x += 1;

        transform.position += move.normalized * speed * Time.deltaTime;
    }

    void UpdateHPBar()
    {
        float ratio = (float)hp / maxHp;
        hpFill.fillAmount = ratio;
    }

    void Dash()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canDash)
        {
            StartCoroutine(DashRoutine());
        }
    }

    IEnumerator DashRoutine()
    {
        canDash = false;
        speed *= 4;
        yield return new WaitForSeconds(0.2f);
        speed /= 4;
        yield return new WaitForSeconds(1f);
        canDash = true;
    }

    public void TakeDamage()
    {
        hp--;
        UpdateHPBar();

        camShake.Shake(0.15f, 0.25f);

        if (hp <= 0)
        {
            Debug.Log("GAME OVER");
            Time.timeScale = 0;
        }
    }
}
