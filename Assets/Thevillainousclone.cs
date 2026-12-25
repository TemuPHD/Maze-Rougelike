using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thevillainousclone : MonoBehaviour
{
   private bool muddy = false;
   private bool icy = false;
   private bool disort = false;
   private bool burst = false;
   private bool burstsight = false;
   private bool burstsightprime = false;
    private static float ClXne = 0;
    private static float ClYne = 0;
    private float direction;
    // Start is called before the first frame update
    
    void Start()
    {
        
    }
    void OnTriggerEnter(Collider mud)
    {
      if (mud.CompareTag("mud"))
        {
        muddy = true;
        }
        if(mud.CompareTag("Ice"))
        {
        icy = true;
        }
      if (mud.CompareTag("confusing"))
      {
         disort = true;
      }
    }
    void OnTriggerExit(Collider mud)
    {
      if(mud.CompareTag("Ice"))
        {
        icy = false;
        }
        if (mud.CompareTag("confusing"))
      {
         disort = false;
      }
      if (mud.CompareTag("mud"))
        {
        muddy = false;
        if(burst == true)
      {
         if(direction == 0)
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(35.0f,0.0f,0.0f);
        burst = false;
         }
         if(direction == 1)
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-35.0f,0.0f,0.0f);
        burst = false;
         }
         if(direction == 2)
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f,35.0f,0.0f);
        burst = false;
         }
         if(direction == 3)
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f,-35.0f,0.0f);
        burst = false;
         }
      }
        }
    }
private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Exit"))
        {
            gameObject.transform.position = new Vector3(-10.56f,3.8f,-999f);
        }
    }
    // Update is called once per frame
    void Update()
    {
        Thevillainousclone.ClXne = transform.position.x;
        Thevillainousclone.ClYne = transform.position.y;
        if(topreventinstadeath.place == true)
        {
            StartCoroutine(WaitForFunction(0.25f));
        }
        if(Clonemean.Cruelclone == false)
        {
            gameObject.transform.position = new Vector3(-10.56f,3.8f,-999f);
        }
        if(Player.inshop == true)
        {
            gameObject.transform.position = new Vector3(-10.56f,3.8f,-999f);
        }
        if(Pathcreate.pathdone == true)
        {
          if (Input.GetKeyDown(KeyCode.D))
     {
      direction = 0;
      
         if(muddy == true)
            {
               if(disort == true)
               {
                  UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f,1.0f,0.0f);
               }
               else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(1.0f,0.0f,0.0f);
               }
            }
            else
            {
               if(icy == true)
               {
                  if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f,35.0f,0.0f);
                  }
                  else{
                  UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(35.0f,0.0f,0.0f);
                  }
               }
               else{
                  if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,5.0f,0.0f);
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(5.0f,0.0f,0.0f);
                  }
               }
            }
     }
     if (Input.GetKeyDown(KeyCode.A))
     {
      direction = 1;
      
         if(muddy == true)
            {
               if(disort == true)
               {
                  UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f,-1.0f,0.0f);
               }
               else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-1.0f,0.0f,0.0f);
               }
            }
            else
            {
               if(icy == true)
               {
                  if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f,-35.0f,0.0f);
                  }
                  else{
                  UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-35.0f,0.0f,0.0f);
                  }
               }
               else{
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-5.0f,0.0f);
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-5.0f,0.0f,0.0f);
                  }
               }
            }
     }   
     if (Input.GetKeyDown(KeyCode.W))
     {
      direction = 2;
      
       if(muddy == true)
            {
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-1.0f,0.0f,0.0f);
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,1.0f,0.0f);
                  }
            }
            else
            {
               if(icy == true)
               {
                  if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-35.0f,0.0f,0.0f);
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,35.0f,0.0f);
                  }
               }
               else{
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-5.0f,0.0f,0.0f);
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,5.0f,0.0f);
                  }
               }
            }
     }   
     if (Input.GetKeyDown(KeyCode.S))
     {
      direction = 3;
      
       if(muddy == true)
            {
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(1.0f,0.0f,0.0f);
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-1.0f,0.0f);
                  }
            }
            else
            {
               if(icy == true)
               {
                  if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(35.0f,0.0f,0.0f);
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-35.0f,0.0f);
                  }
               }
               else{
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(5.0f,0.0f,0.0f);
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-5.0f,0.0f);
                  }
               }
            }
     }
        }
      else
      {
         UnityEngine.Rigidbody rb;
         rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0.0f,0.0f,0.0f);
      }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    gameObject.transform.position = new Vector3(topreventinstadeath.goherex,topreventinstadeath.goherey,0);
            topreventinstadeath.place = false; 
}
}
