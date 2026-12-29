using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hellmazewalls : MonoBehaviour
{
    Rigidbody m_Rigidbody;
    private float toggle = 1;
    private bool randomlock = false;
    public static bool checkittime = false;
    private float Wallx;
    private float Wally;
    // Start is called before the first frame update
    void Start()
    {
              m_Rigidbody = GetComponent<Rigidbody>();
        m_Rigidbody.constraints = 
            RigidbodyConstraints.FreezePosition | 
            RigidbodyConstraints.FreezeRotation;
    }
void OnTriggerEnter(Collider checks)
    {
      if (checks.CompareTag("ucheck"))
        {
       updownfirecheck.set = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        Wallx = transform.position.x;
        Wally = transform.position.y;
        if (Mathf.Round(Wallx) == Mathf.Round(Hellpathcreate.Currentx))
        {
            if(Mathf.Round(Wally) == Mathf.Round(Hellpathcreate.Currenty))
            {
                toggle = 0;
            }
        }
        if (Mathf.Floor(Wallx) == Mathf.Floor(Hellpathcreate.Currentx))
        {
            if(Mathf.Floor(Wally) == Mathf.Floor(Hellpathcreate.Currenty))
            {
                toggle = 0;
            }
        }
        if (Mathf.Ceil(Wallx) == Mathf.Ceil(Hellpathcreate.Currentx))
        {
            if(Mathf.Ceil(Wally) == Mathf.Ceil(Hellpathcreate.Currenty))
            {
                toggle = 0;
            }
        }
        if(Player.becausetheotherjustwontfuckingwork == true)
        {
            if(randomlock == false)
            {
                toggle = Random.Range(0,2);
                randomlock = true;
            }
        }
        else
        {
            randomlock = false;
        }
        if(toggle == 0)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-2552);
            }
            if(toggle == 1)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,71.03f);
            }
            if(Player.hellshop == true)
        {
            if(randomlock == false)
            {
                toggle = Random.Range(0,2);
                randomlock = true;
            }
        }
        else
        {
            randomlock = false;
        }
    }
}
