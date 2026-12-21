using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mudaudio : MonoBehaviour
{
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.mudsound == true)
        {
            gameObject.transform.position = new Vector3(Player.PlaXer,Player.PlaYer,0.009f);
            audioSource = GetComponent<AudioSource>();
         audioSource.Play();
            Player.mudsound = false;
        }
    }
}
