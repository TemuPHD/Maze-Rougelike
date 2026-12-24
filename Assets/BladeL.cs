using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BladeL : MonoBehaviour
{
    private bool startlock;
    private float startplayer;
    private float fullplayer;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        fullplayer = startplayer+Player.PlaYer;
            if(Player.slashL == true)
            {
               if(startlock == false)
            {
                startlock = true;
                startplayer = Player.PlaYer;
                gameObject.transform.position = new Vector3(Player.PlaXer,Player.PlaYer,Player.PlaZer);
            }
            else
            {
                if(startplayer+fullplayer < startplayer+fullplayer - 1)
                {
                    Player.slashL = false;
                }
                else
                gameObject.transform.position = new Vector3(startplayer+fullplayer-0.1f,Player.PlaYer,Player.PlaZer);
            }
            }
        else
        {
            startlock = false;
        }
    }
}
