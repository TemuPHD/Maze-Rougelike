using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialbreakR : MonoBehaviour
{
    private AudioSource audioSource;
    public static bool Plank2destroyed = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }
void OnTriggerEnter(Collider planks)
    {
      if (planks.CompareTag("Blade"))
        {
            Plank2destroyed = true;
            audioSource = GetComponent<AudioSource>();
         audioSource.Play();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Plank2destroyed == true)
        {
            gameObject.transform.position = new Vector3(-330.6f,-6996.42f,-1285.93f);
        }
        else
        {
            gameObject.transform.position = new Vector3(391.67f,-241.69f,-40.4f);
        }
    }
}
