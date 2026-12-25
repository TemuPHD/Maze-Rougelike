using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BladeL : MonoBehaviour
{
    private bool startlock;
    private bool timelock;
    private float startplayer;
    private float counter = 0;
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
                startlock = true;
                startplayer = Player.PlaXer;
                gameObject.transform.position = new Vector3(Player.PlaXer,Player.PlaYer,Player.PlaZer);
            }
            else
            {
                if(counter > 10)
                {
                    Player.slashL = false;
                    CooldownSlash.Slashreset = true;
                    counter = 0;
                }
                else{
                gameObject.transform.position = new Vector3(startplayer+(Player.PlaXer-startplayer)-(0.1f*counter),Player.PlaYer,Player.PlaZer);
                if(timelock == false)
                    {
                        StartCoroutine(WaitForFunction(0.03f));
                        timelock = true;
                    }
                }
            }
            }
        else
        {
            gameObject.transform.position = new Vector3(-999,-999,-999);
            startlock = false;
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
  counter = counter +1;
  timelock = false;
}
}
