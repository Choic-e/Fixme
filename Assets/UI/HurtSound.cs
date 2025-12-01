using System.Collections;
using UnityEngine;
using TMPro;

public class HurtSound : MonoBehaviour
{
    TextMeshProUGUI text;

    public string[] hurtSounds;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.text = "";
    }

    public void DisplayARandomHurtText()
    {
        string random = hurtSounds[Random.Range(0, hurtSounds.Length)];
        text.text = random;

        StopAllCoroutines();
        StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        text.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        text.color = Color.white;
    }
}
