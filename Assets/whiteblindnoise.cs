using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class whiteblindnoise : MonoBehaviour
{
    private AudioSource audioSource;
    private bool norepetrucies;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.BlindMe == true)
        {
            if(norepetrucies == false){
            gameObject.transform.position = new Vector3(Player.PlaXer,Player.PlaYer,0.009f);
            audioSource = GetComponent<AudioSource>();
         audioSource.Play();
            norepetrucies = true;
            }
        }
        else
        {
            audioSource = GetComponent<AudioSource>();
         audioSource.Stop();
            norepetrucies = false;
        }
    }
}
