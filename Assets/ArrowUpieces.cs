using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowUpieces : MonoBehaviour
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
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,-22240.56f,gameObject.transform.position.z);
        }
        else
        {
            if(TutorialbreakR.Plank2destroyed == true)
            {
                if (TutorialbreakU.Plank3destroyed == false)
                {
                    gameObject.transform.position = new Vector3(gameObject.transform.position.x,-240.56f,gameObject.transform.position.z);
                }
                else
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,-22240.56f,gameObject.transform.position.z);
            }
            else
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,-22240.56f,gameObject.transform.position.z);
        }
    }
}
