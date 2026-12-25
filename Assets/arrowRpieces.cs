using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowRpieces : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(TutorialbreakL.Plank1destroyed == false)
        {
            gameObject.transform.position = new Vector3(-33386.46f,gameObject.transform.position.y,gameObject.transform.position.z);
        }
        else
        {
            if(TutorialbreakR.Plank2destroyed == true)
            {
                gameObject.transform.position = new Vector3(-33386.46f,gameObject.transform.position.y,gameObject.transform.position.z);
            }
            else
            gameObject.transform.position = new Vector3(388.14f,gameObject.transform.position.y,gameObject.transform.position.z);
        }
    }
}
