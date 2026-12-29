using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dejavu : MonoBehaviour
{
    public static bool herewegoagain;
    // Start is called before the first frame update
    void Start()
    {
        
    }
private void OnCollisionEnter(Collision collision)
    {
      if (collision.gameObject.CompareTag("Player"))
        {
            herewegoagain = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(herewegoagain == false){
            if(FireTileAdd.hellchoice1 == 2)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-18.63808f);
            }
            else
            {
                if(FireTileAdd.hellchoice2 == 2)
                {
                    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-18.63808f);
                }
                else
                {
                    if(FireTileAdd.hellchoice3 == 2)
                    {
                        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-18.63808f);
                    }
                    else
                    {
                        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-9918.63808f);
                    }
                }
            }
            }
    }
}
