using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hellmazewalls : MonoBehaviour
{
    private float toggle = 1;
    private bool randomlock = false;
    public static bool checkittime = false;
    private float Wallx;
    private float Wally;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Wallx = transform.position.x;
        Wally = transform.position.y;
        if (Mathf.Floor(Wallx) == Mathf.Floor(Hellpathcreate.Currentx))
        {
            if(Mathf.Floor(Wally) == Mathf.Floor(Hellpathcreate.Currenty))
            {
                toggle = 0;
            }
        }
        if(Player.Infernalmazegen == true)
        {
            if(randomlock == false)
            {
                toggle = Random.Range(0,2);
                randomlock = true;
            }
            Player.Infernalmazegen = false;
            checkittime = true;
        }
        else
        {
            randomlock = false;
        }
        if(toggle == 0)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-2552);
            }
            if(toggle == 1)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,0.4077988f);
            }
    }
}
