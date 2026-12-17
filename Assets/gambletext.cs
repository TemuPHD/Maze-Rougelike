using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gambletext : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Wins == 1)
        {
            if(Gamblemode.Jackpot == 7)
            gameObject.transform.position = new Vector3(-10.56f,3.8f,-18.63808f);
        }
        else
        {
            gameObject.transform.position = new Vector3(-10.56f,3.8f,-999f);
        }
    }
}
