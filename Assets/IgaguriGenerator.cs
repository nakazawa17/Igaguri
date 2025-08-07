using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IgaguriGenerator : MonoBehaviour
{
    int throw_Chance = 10;
    public GameObject igaguriPrefab;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) & throw_Chance > 0)
        {
            GameObject igaguri = Instantiate(igaguriPrefab);
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            igaguri.GetComponent<IgaguriController>().Shoot(ray.direction * 2000);
            throw_Chance--;
            GameObject director = GameObject.Find("GameDirector");
            director.GetComponent<GameDirector>().Throw(throw_Chance);
        }
    }
}
