using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class funnyfalleffect : MonoBehaviour
{
    public static bool Tutorialdone = false;
    private bool triponce = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(TutorialbreakD.Plank4destroyed == true)
                    {
                        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y-0.6f,-40.4f);
                       transform.Rotate(0,0,70f * Time.deltaTime);
                    }
        if(gameObject.transform.position.y <= -487.2f)
        {
            Player.WelcometoHell = true;
            if(triponce == false){
            Tutorialdone = true;
            triponce = true;
            Debug.Log("goingmorethanonce?");
            }
        }
    }
}
