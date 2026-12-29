using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class helltimer : MonoBehaviour
{
    public static bool calltime = false;
    public static bool wompwomp = false;
    public static bool cooloff = false;
    public static float timeleft;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeleft = gameObject.transform.localScale.y;
        if(Helltimerforce.Helltime == true)
        {
            if(Player.onfire == true)
            {
                gameObject.transform.position = new Vector3(9926.39312f,-19934.2234f,-7771);
            }
            else
            gameObject.transform.position = new Vector3(26.39312f,-134.2234f,71);
            if(calltime == true)
            {
                if(Player.onfire == true)
                {
                    gameObject.transform.localScale = new Vector3(1f,gameObject.transform.localScale.y-0.05f,1);
                }
                else
                gameObject.transform.localScale = new Vector3(1f,gameObject.transform.localScale.y-0.0135f,1);
                if(gameObject.transform.localScale.y < 0)
                {
                    wompwomp = true;
                }
            }
            else
            {
                gameObject.transform.localScale = new Vector3(1f,29f,1);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(9926.39312f,-19934.2234f,-7771);
            gameObject.transform.localScale = new Vector3(26.39312f,29f,1);
        }
        if(cooloff == true)
        {
            StartCoroutine(WaitForFunction(0.5f));
            cooloff = false;
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
  Player.onfire = false;
}
}
