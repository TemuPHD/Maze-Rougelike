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
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Currentx = transform.position.x;
        Currenty = transform.position.y;
        if(hellmazewalls.checkittime == true)
        {
            if(toanchor1 == false){
            gameObject.transform.position = new Vector3(infernogoal.exitx,infernogoal.exity,71.03f);
            toanchor1 = true;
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
                            atAnchor1x = true;
                            Debug.Log("reachesX");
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
                            toanchor2 = true;
                            Debug.Log("reachesY");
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
                        if(Mathf.Floor(Currenty) == Mathf.Floor(anchorlocationH2.AnHx))
                        {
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
                            generated = true;
                        }
                    }
                    }
                }
            }
        }
    }
}
