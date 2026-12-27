using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class infernogoal : MonoBehaviour
{
    public static float exitx;
    public static float exity;
    public static bool idkanymore;
    private bool avirtue = false;
    public Vector3 Randomcell(int width, int height)
   {
      //var r = new Random();
     return new Vector3(-13.79f+(5*Random.Range(0,width)),-121.66f-(5*Random.Range(0,height)),71.03f);
   }
   private void OnTriggerStay(Collider goal)
   {
      if(goal.CompareTag("Player"))
        {
            gameObject.transform.position = Randomcell(8,6);
        }
   }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        exitx = transform.position.x;
        exity = transform.position.y;
        if(Player.becausetheotherjustwontfuckingwork == true)
        {
            Debug.Log("mazegenendgetsplaced");
            gameObject.transform.position = Randomcell(8,6);
            Player.becausetheotherjustwontfuckingwork = false;
        }
    }
}
