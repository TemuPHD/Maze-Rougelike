using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UDbase : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(TutorialbreakL.Plank1destroyed == true)
        {
            if(TutorialbreakR.Plank2destroyed == true)
            {
                if(TutorialbreakD.Plank4destroyed == true)
                {
                    gameObject.transform.position = new Vector3(393.63f,gameObject.transform.position.y-0.1f,gameObject.transform.position.z);
                       transform.Rotate(0,0,30f * Time.deltaTime);
                }
                else
                gameObject.transform.position = new Vector3(393.63f,-241.79f,gameObject.transform.position.z);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-330.6f,-6996.42f,gameObject.transform.position.z);
        }
    }
}
