using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rod : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        float x=1, y=1;
        if(transform.localScale.x>1)
        {
            x = transform.localScale.x * 1.25f;
        }
        if (transform.localScale.y > 1)
        {
            y = transform.localScale.y * 1.25f;
        }
        GetComponent<MeshRenderer>().material.mainTextureScale = new Vector2(x, y);
    }

}
