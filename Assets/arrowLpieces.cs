using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowLpieces : MonoBehaviour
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
            gameObject.transform.position = new Vector3(-33386.46f,gameObject.transform.position.y,gameObject.transform.position.z);
        }
        else
        {
            gameObject.transform.position = new Vector3(386.46f,gameObject.transform.position.y,gameObject.transform.position.z);
        }
    }
}
