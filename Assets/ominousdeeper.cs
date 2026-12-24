using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ominousdeeper : MonoBehaviour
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
        if(Player.Musiclevel == -0.6f)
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
}
