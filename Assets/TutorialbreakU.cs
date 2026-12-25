using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialbreakU : MonoBehaviour
{
    private AudioSource audioSource;
    public static bool Plank3destroyed = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }
void OnTriggerEnter(Collider planks)
    {
      if (planks.CompareTag("Blade"))
        {
            Plank3destroyed = true;
            audioSource = GetComponent<AudioSource>();
         audioSource.Play();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Plank3destroyed == true)
        {
            gameObject.transform.position = new Vector3(-330.6f,-6996.42f,-1285.93f);
        }
        else
        {
            gameObject.transform.position = new Vector3(390.954f,-240.909f,-40.4f);
        }
    }
}
