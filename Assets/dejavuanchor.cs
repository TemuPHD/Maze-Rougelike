using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dejavuanchor : MonoBehaviour
{
    public static float AnHx;
    public static float AnHy;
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
                AnHx = transform.position.x;
        AnHy = transform.position.y;
        if(Player.becausetheotherjustwontfuckingwork == true)
        {
            gameObject.transform.position = Randomcell(8,6);
        }
    }
}
