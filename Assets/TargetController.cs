using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetController : MonoBehaviour
{
    bool first_Hit = true;
    int score = 500;
    GameObject directer;

    void Start()
    {
        directer = GameObject.Find("GameDirector");
    }

    void OnCollisionEnter(Collision collision)
    {
        if (first_Hit)
        {
            directer.GetComponent<GameDirector>().IncreaseScore(score);
            first_Hit = false;
            score = 100;
        }
        else
        {
            directer.GetComponent<GameDirector>().IncreaseScore(score);
        }
    }
}
