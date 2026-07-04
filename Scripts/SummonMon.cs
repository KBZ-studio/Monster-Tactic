using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonMon : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = transform.Find("sprite").GetComponent<SpriteRenderer>();
    }
}
