using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LRbase : MonoBehaviour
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
                gameObject.transform.position = new Vector3(-330.6f,-6996.42f,-1285.93f);
            }
        }
    }
}
