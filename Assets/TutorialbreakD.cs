using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialbreakD : MonoBehaviour
{
    private AudioSource audioSource;
    public static bool Plank4destroyed = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }
void OnTriggerEnter(Collider planks)
    {
      if (planks.CompareTag("Blade"))
        {
            Plank4destroyed = true;
            audioSource = GetComponent<AudioSource>();
         audioSource.Play();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(TutorialbreakL.Plank1destroyed == true)
        {
            if(TutorialbreakR.Plank2destroyed == true)
            {
                if(TutorialbreakU.Plank3destroyed == true)
                {
                    if(TutorialbreakD.Plank4destroyed == true)
                    {
                        gameObject.transform.position = new Vector3(390.954f,gameObject.transform.position.y-0.5f,-40.4f);
                        transform.Rotate(0,0,30f * Time.deltaTime);
                    }
                    else
                    {
                        gameObject.transform.position = new Vector3(390.954f,-240.909f,-40.4f);
                    }
                }
                else
                {
                    gameObject.transform.position = new Vector3(-330.6f,-6996.42f,-1285.93f);
                }
            }
            else
            {
                gameObject.transform.position = new Vector3(-330.6f,-6996.42f,-1285.93f);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-330.6f,-6996.42f,-1285.93f);
        }
    }
}
