using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CooldownSlash : MonoBehaviour
{
    public static bool Slashreset;
    public static bool cooldown;
    private bool nodoubletrucies;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(CooldownSlash.Slashreset == true)
        {
            if(nodoubletrucies == false){
            StartCoroutine(WaitForFunction(0.05f));
            nodoubletrucies = true;
            }
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    CooldownSlash.cooldown = false;
  Slashreset = false;
  nodoubletrucies = false;
}
}
