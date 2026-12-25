using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialbreakL : MonoBehaviour
{
    private AudioSource audioSource;
    public static bool Plank1destroyed = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }
void OnTriggerEnter(Collider planks)
    {
      if (planks.CompareTag("Blade"))
        {
            Plank1destroyed = true;
            audioSource = GetComponent<AudioSource>();
         audioSource.Play();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Plank1destroyed == true)
        {
            gameObject.transform.position = new Vector3(-330.6f,-6996.42f,-1285.93f);
        }
        else
        {
            gameObject.transform.position = new Vector3(390.047f,-241.69f,-40.4f);
        }
    }
}
