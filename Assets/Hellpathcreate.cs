using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hellpathcreate : MonoBehaviour
{
    public static bool generated = false;
    public static float Currentx;
    public static float Currenty;
    public static bool toanchor1 = false;
    public static bool toanchor2 = false;
    public static bool atAnchor1x = false;
    public static bool atAnchor2x = false;
    public static bool atPlayerx = false;
    public static bool toPlayer = false;
    public static bool primethisshit = false;
    public static bool toagain = false;
    public static bool againx = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Currentx = transform.position.x;
        Currenty = transform.position.y;
        if(Hellpathcreate.primethisshit == true)
        {
            gameObject.transform.position = new Vector3(infernogoal.exitx,infernogoal.exity,71.03f);
            Player.becausetheotherjustwontfuckingwork = true;
            Hellpathcreate.primethisshit = false;
        }
        if(Player.becausetheotherjustwontfuckingwork == true)
        {
            gameObject.transform.position = new Vector3(infernogoal.exitx,infernogoal.exity,71.03f);
        }
        if(hellmazewalls.checkittime == true)
        {
            if(toanchor1 == false){
            StartCoroutine(WaitForFunction(0.1f));
            }
            else
            {
                if(toanchor2 == false)
                {
                    if(atAnchor1x == false)
                    {
                        if(Mathf.Floor(Currentx) < Mathf.Floor(anchorlocationH.AnHx))
                        {
                            gameObject.transform.position = new Vector3(0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) > Mathf.Floor(anchorlocationH.AnHx))
                        {
                            gameObject.transform.position = new Vector3(-0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) == Mathf.Floor(anchorlocationH.AnHx))
                        {
                            gameObject.transform.position = new Vector3(0.21f+(Currentx),(Currenty),71.03f);
                            atAnchor1x = true;
                        }

                    }
                    if(atAnchor1x == true)
                    {
                        if(Mathf.Floor(Currenty) < Mathf.Floor(anchorlocationH.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) > Mathf.Floor(anchorlocationH.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),-0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) == Mathf.Floor(anchorlocationH.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),-0.66f+(Currenty),71.03f);
                            toanchor2 = true;
                        }
                    }
                }
                else
                {
                    if(dejavu.herewegoagain == true)
                    {
                        if(toagain == false)
                        {
                           if(againx == false)
                    {
                        if(Mathf.Floor(Currentx) < Mathf.Floor(dejavuanchor.AnHx))
                        {
                            gameObject.transform.position = new Vector3(0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) > Mathf.Floor(dejavuanchor.AnHx))
                        {
                            gameObject.transform.position = new Vector3(-0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) == Mathf.Floor(dejavuanchor.AnHx))
                        {
                            gameObject.transform.position = new Vector3(0.21f+(Currentx),(Currenty),71.03f);
                            againx = true;
                        }

                    }
                    if(againx == true)
                    {
                        if(Mathf.Floor(Currenty) < Mathf.Floor(dejavuanchor.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) > Mathf.Floor(dejavuanchor.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),-0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) == Mathf.Floor(dejavuanchor.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),-0.66f+(Currenty),71.03f);
                            toagain = true;
                        }
                    } 
                        }
                        else
                        {
                            if(toPlayer == false)
                    {
                        atAnchor1x = false;
                    if(atAnchor2x == false)
                    {
                        if(Mathf.Floor(Currentx) < Mathf.Floor(anchorlocationH2.AnHx))
                        {
                            gameObject.transform.position = new Vector3(0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) > Mathf.Floor(anchorlocationH2.AnHx))
                        {
                            gameObject.transform.position = new Vector3(-0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) == Mathf.Floor(anchorlocationH2.AnHx))
                        {
                            gameObject.transform.position = new Vector3(0.21f+(Currentx),(Currenty),71.03f);
                            atAnchor2x = true;
                        }

                    }
                    else
                    {
                        if(Mathf.Floor(Currenty) < Mathf.Floor(anchorlocationH2.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) > Mathf.Floor(anchorlocationH2.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),-0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) == Mathf.Floor(anchorlocationH2.AnHy))
                        {
                             gameObject.transform.position = new Vector3((Currentx),-0.66f+(Currenty),71.03f);
                            toPlayer = true;
                        }
                    }
                    }
                    else
                    {
                        atAnchor2x = false;
                    if(atPlayerx == false)
                    {
                        if(Mathf.Floor(Currentx) < Mathf.Floor(Hellplayermarker.heldX))
                        {
                            gameObject.transform.position = new Vector3(0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) > Mathf.Floor(Hellplayermarker.heldX))
                        {
                            gameObject.transform.position = new Vector3(-0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) == Mathf.Floor(Hellplayermarker.heldX))
                        {
                            atPlayerx = true;
                        }

                    }
                    else
                    {
                        if(Mathf.Floor(Currenty) < Mathf.Floor(Hellplayermarker.heldY))
                        {
                            gameObject.transform.position = new Vector3((Currentx),0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) > Mathf.Floor(Hellplayermarker.heldY))
                        {
                            gameObject.transform.position = new Vector3((Currentx),-0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) == Mathf.Floor(Hellplayermarker.heldY))
                        {
                            againx = false;
                            toagain = false;
                            helltimer.calltime = true;
                            gameObject.transform.position = new Vector3((Currentx),-0.66f+(Currenty),71.03f);
                            generated = true;
                        }
                    }
                    }
                        }
                    }
                    else{
                    if(toPlayer == false)
                    {
                        atAnchor1x = false;
                    if(atAnchor2x == false)
                    {
                        if(Mathf.Floor(Currentx) < Mathf.Floor(anchorlocationH2.AnHx))
                        {
                            gameObject.transform.position = new Vector3(0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) > Mathf.Floor(anchorlocationH2.AnHx))
                        {
                            gameObject.transform.position = new Vector3(-0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) == Mathf.Floor(anchorlocationH2.AnHx))
                        {
                            gameObject.transform.position = new Vector3(0.21f+(Currentx),(Currenty),71.03f);
                            atAnchor2x = true;
                        }

                    }
                    else
                    {
                        if(Mathf.Floor(Currenty) < Mathf.Floor(anchorlocationH2.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) > Mathf.Floor(anchorlocationH2.AnHy))
                        {
                            gameObject.transform.position = new Vector3((Currentx),-0.3f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) == Mathf.Floor(anchorlocationH2.AnHy))
                        {
                             gameObject.transform.position = new Vector3((Currentx),-0.66f+(Currenty),71.03f);
                            toPlayer = true;
                        }
                    }
                    }
                    else
                    {
                        atAnchor2x = false;
                    if(atPlayerx == false)
                    {
                        if(Mathf.Floor(Currentx) < Mathf.Floor(Hellplayermarker.heldX))
                        {
                            gameObject.transform.position = new Vector3(0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) > Mathf.Floor(Hellplayermarker.heldX))
                        {
                            gameObject.transform.position = new Vector3(-0.3f+(Currentx),(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currentx) == Mathf.Floor(Hellplayermarker.heldX))
                        {
                            gameObject.transform.position = new Vector3(0.21f+(Currentx),(Currenty),71.03f);
                            atPlayerx = true;
                        }

                    }
                    else
                    {
                        if(Mathf.Floor(Currenty) < Mathf.Floor(Hellplayermarker.heldY))
                        {
                            gameObject.transform.position = new Vector3((Currentx),0.1f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) > Mathf.Floor(Hellplayermarker.heldY))
                        {
                            gameObject.transform.position = new Vector3((Currentx),-0.1f+(Currenty),71.03f);
                        }
                        if(Mathf.Floor(Currenty) == Mathf.Floor(Hellplayermarker.heldY))
                        {
                            helltimer.calltime = true;
                            gameObject.transform.position = new Vector3((Currentx),-0.66f+(Currenty),71.03f);
                            generated = true;
                        }
                    }
                    }
                    }
                }
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(infernogoal.exitx,infernogoal.exity,71.03f);
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    gameObject.transform.position = new Vector3(infernogoal.exitx,infernogoal.exity,71.03f);
            toanchor1 = true;
}
}
