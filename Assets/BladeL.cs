using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BladeL : MonoBehaviour
{
    private bool startlock;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
            if(Player.slashL == true)
            {
               if(startlock == false)
            {
                startlock == true;
                gameObject.transform.position = new Vector3(Player.PlaXer,Player.PlaYer,Player.PlaZer);
            }
            else
            {
                
            }
            }
        else
        {
            startlock = false;
        }
    }
}
