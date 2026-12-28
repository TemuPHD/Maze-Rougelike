using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Seenoevil : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.becausetheotherjustwontfuckingwork == true)
        {
          gameObject.transform.position = new Vector3(5.528451f,-126.5968f,62.57412f);  
        }
        else{
        if(Hellpathcreate.generated == false)
        {
            if(hellmazewalls.checkittime == false)
            gameObject.transform.position = new Vector3(555.528451f,-5126.5968f,562.57412f);  
        }
        }
    }
}
