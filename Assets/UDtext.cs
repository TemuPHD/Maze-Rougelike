using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UDtext : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(TutorialbreakL.Plank1destroyed == false)
        {
            GetComponent<TextMeshPro>().text = "";
        }
        else{
            if(TutorialbreakR.Plank2destroyed == false)
            {
                GetComponent<TextMeshPro>().text = "";
            }
            else{
        if(TutorialbreakU.Plank3destroyed == true)
        {
            if(TutorialbreakD.Plank4destroyed == true)
            {
                GetComponent<TextMeshPro>().text = "";
            }
            else
            GetComponent<TextMeshPro>().text = "Press Down Arrow Key";
        }
        else
        {
            GetComponent<TextMeshPro>().text = "Press Up Arrow Key";
        }
            }
        }
    }
}
