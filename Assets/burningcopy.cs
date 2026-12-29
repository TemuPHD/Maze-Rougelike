using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class burningcopy : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.localScale = new Vector3(1f,helltimer.timeleft,1);
        if(Player.onfire == true)
            {
                gameObject.transform.position = new Vector3(26.39312f,-134.2234f,71);
                
            }
            else
            gameObject.transform.position = new Vector3(9926.39312f,-19934.2234f,-7771);
    }
}
