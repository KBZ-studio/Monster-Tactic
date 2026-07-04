using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActText : MonoBehaviour
{
    public MeshRenderer mesh;
    public TextMesh teMesh;
    private void Awake()
    {
        mesh = GetComponent<MeshRenderer>();
        teMesh = GetComponent<TextMesh>();
    }
    public void SeqCall()
    {
        transform.position = GameManager.awayScrVec;
        DuelManager.atPool.Recyc(gameObject);
    }
}
