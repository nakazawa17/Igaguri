using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    GameObject game_score;
    GameObject throw_count;
    int scores;
    // Start is called before the first frame update
    void Start()
    {
        game_score = GameObject.Find("game_score");
        throw_count = GameObject.Find("throw_count");
    }

    public void IncreaseScore(int points)
    {
        scores += points;
    }

    public void Throw(int throw_Chance)
    {
        throw_count.GetComponent<TextMeshProUGUI>().text = "Last:" + throw_Chance;
    }

    // Update is called once per frame
    void Update()
    {
        game_score.GetComponent<TextMeshProUGUI>().text = "Score:" + scores;
    }
}
