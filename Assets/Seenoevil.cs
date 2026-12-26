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
        if(Player.Infernalmazegen == true)
        {
          gameObject.transform.position = new Vector3(5.528451f,-126.5968f,62.57412f);  
        }
    }
}
