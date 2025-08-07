using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveTarget : MonoBehaviour
{
    float speed = -0.8f;
    float span = 1.0f;
    float delta = 0;
    bool moveLeft = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;
            if (moveLeft)
            {
                speed = -0.8f;
                moveLeft = false;
            }
            else
            {
                speed = 0.8f;
                moveLeft = true;
            }


        }
        transform.Translate(speed, 0, 0);
    }
}
