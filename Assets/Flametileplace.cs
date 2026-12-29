using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flametileplace : MonoBehaviour
{
    private bool placed;
    public Vector3 Randomcell(int width, int height)
   {
      //var r = new Random();
     return new Vector3(-13.79f+(5*Random.Range(0,width)),-121.66f-(5*Random.Range(0,height)),71.03f);
   }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(FireTileAdd.flametiles == true)
        {
            if(Player.hellshop == true)
            {
                placed = false;
            }
            else
            {
                if(placed == false)
                {
                    gameObject.transform.position = Randomcell(8,6);
                    placed = true;
                }
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-99,-99999,-66);
        }
    }
}
