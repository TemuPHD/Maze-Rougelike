using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hellplayermarker : MonoBehaviour
{
    public static float heldX;
    public static float heldY;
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
        heldX = transform.position.x;
        heldY = transform.position.y;
        if(Player.becausetheotherjustwontfuckingwork == true)
        {
            Debug.Log("Doyoumove?");
            gameObject.transform.position = Randomcell(8,6);
                        Player.becausetheotherjustwontfuckingwork = false;
                        hellmazewalls.checkittime = true;
        }
        if(Hellpathcreate.generated == true)
        {
            hellmazewalls.checkittime = false;
            Hellpathcreate.toanchor2 = false;
            Hellpathcreate.toanchor1 = false;
            Hellpathcreate.toPlayer = false;
            Hellpathcreate.atPlayerx = false;
            Hellpathcreate.generated = false;
        }
    }
}
