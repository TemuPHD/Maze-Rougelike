using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class goofyahmusic : MonoBehaviour
{
    private AudioSource audioSource;
    private bool played = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(konamicheck.kunami == true)
        {
            if(Player.auido == true)
            {
                if(played == false){
                played = true;
            audioSource = GetComponent<AudioSource>();
            audioSource.Play();
            }
            }
            else
            {
                played = false;
            audioSource = GetComponent<AudioSource>();
            audioSource.Stop();
            }
        }
        else
        {
            played = false;
            audioSource = GetComponent<AudioSource>();
            audioSource.Stop();
        }
    }
}
