using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SlashTutorialText : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(TutorialbreakL.Plank1destroyed == true)
        {
            if(TutorialbreakR.Plank2destroyed == true)
            {
                GetComponent<TextMeshPro>().text = "";
            }
            else
            GetComponent<TextMeshPro>().text = "Press Right Arrow Key";
        }
        else
        {
            GetComponent<TextMeshPro>().text = "Press Left Arrow Key";
        }
    }
}
