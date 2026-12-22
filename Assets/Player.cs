using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Player : MonoBehaviour
{
   private AudioSource audioSource;
   Rigidbody m_Rigidbody;
   public static bool inshop = false;
   public static bool gameovermusic = false;
   public static bool swapit = false;
   public static bool BlindMe = false;
   public static bool slidesound = false;
   public static bool distortsound = false;
   public static bool sdistortsound = false;
   public static bool mudsound = false;
   public static bool dmudsound = false;
   public static bool burstnoise = false;
   public static float PlaXer;
   public static float PlaYer;
   public static float Wins;
   public static float BestWins;
   public static float Gamblewins;
    public static float color = 1;
   private bool muddy = false;
   private bool icy = false;
   private bool disort = false;
   private bool burst = false;
   private bool burstsight = false;
   private bool burstsightprime = false;
   private float direction = 10;
   private float yrot = 0;
   
   public Vector3 Randomcell(int width, int height)
   {
      //var r = new Random();
     return new Vector3(-12.7f+(3*Random.Range(0,width)),5.64f-(3*Random.Range(0,height)),0);
   }
    // Start is called before the first frame update
    void Start()
    {
      m_Rigidbody = GetComponent<Rigidbody>();
        m_Rigidbody.constraints = 
            RigidbodyConstraints.FreezePosition | 
            RigidbodyConstraints.FreezeRotation;
        
      Player.Wins = 0;
      gameObject.transform.position = Randomcell(9,4);
    }
    // Update is called once per frame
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
      if(mud.CompareTag("blinding"))
        {
        BlindMe = true;
        }
    }
 
    private void OnTriggerStay(Collider draw)
   { //+5.229 X
      // -4.392 Y
      if(draw.CompareTag("Drawzone"))
        {
         if(PlaXer < -29.719)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva2.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva2.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva2.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva2.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva2.canvacolor = 4;
                  }
               }
            }
               else
               {
                  if(PlaYer > 5.72)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva3.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva3.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva3.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva3.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva3.canvacolor = 4;
                  }
               }
            }
                  else
                  {
                     if(PlaYer > 1.45)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva4.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva4.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva4.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva4.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva4.canvacolor = 4;
                  }
               }
            }
                     else
                     {
                        if(PlaYer > -3.05)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva5.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva5.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva5.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva5.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva5.canvacolor = 4;
                  }
               }
            }
                        else
                        {
                           if(PlaYer > -7.66)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva6.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva6.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva6.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva6.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva6.canvacolor = 4;
                  }
               }
            }
                           else
                           {
                              if(PlaYer > -12.177)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva7.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva7.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva7.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva7.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva7.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva8.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva8.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva8.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva8.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva8.canvacolor = 4;
                  }
               }
                              }
                           }
                        }
                     }
                  }
               }
         }
         }
         else
         {
            if(PlaXer < -24.47)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva9.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva9.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva9.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva9.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva9.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva10.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva10.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva10.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva10.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva10.canvacolor = 4;
                  }
               }
            }
               else
               {
                  if(PlaYer > 5.72)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva11.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva11.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva11.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva11.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva11.canvacolor = 4;
                  }
               }
            }
                  else
                  {
                     if(PlaYer > 1.45)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva12.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva12.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva12.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva12.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva12.canvacolor = 4;
                  }
               }
            }
                     else
                     {
                        if(PlaYer > -3.05)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva13.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva13.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva13.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva13.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva13.canvacolor = 4;
                  }
               }
            }
                        else
                        {
                           if(PlaYer > -7.66)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva14.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva14.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva14.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva14.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva14.canvacolor = 4;
                  }
               }
            }
                           else
                           {
                              if(PlaYer > -12.177)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva15.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva15.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva15.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva15.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva15.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva16.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva16.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva16.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva16.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva16.canvacolor = 4;
                  }
               }
                              }
                           }
                        }
                     }
                  }
               }
         }
         }
            else
            {
               if(PlaXer < -19.01)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva17.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva17.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva17.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva17.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva17.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva18.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva18.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva18.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva18.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva18.canvacolor = 4;
                  }
               }
            }
               else
               {
                  if(PlaYer > 5.72)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva19.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva19.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva19.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva19.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva19.canvacolor = 4;
                  }
               }
            }
                  else
                  {
                     if(PlaYer > 1.45)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva20.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva20.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva20.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva20.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva20.canvacolor = 4;
                  }
               }
            }
                     else
                     {
                        if(PlaYer > -3.05)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva21.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva21.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva21.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva21.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva21.canvacolor = 4;
                  }
               }
            }
                        else
                        {
                           if(PlaYer > -7.66)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva22.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva22.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva22.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva22.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva22.canvacolor = 4;
                  }
               }
            }
                           else
                           {
                              if(PlaYer > -12.177)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva23.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva23.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva23.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva23.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva23.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva24.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva24.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva24.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva24.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva24.canvacolor = 4;
                  }
               }
                              }
                           }
                        }
                     }
                  }
               }
         }
         }
            }
         }
        }
   }
    void OnTriggerExit(Collider mud)
    {
      if(mud.CompareTag("Ice"))
        {
        icy = false;
        }
        if(mud.CompareTag("blinding"))
        {
        StartCoroutine(WaitForFunction(0.5f));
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
         burstnoise = true;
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
      if (collision.gameObject.CompareTag("Bdye"))
      {
         color = 1;
      }
      if (collision.gameObject.CompareTag("Wdye"))
      {
         color = 0;
      }
      if (collision.gameObject.CompareTag("Adye"))
      {
         color = 2;
      }
      if (collision.gameObject.CompareTag("Rdye"))
      {
         color = 3;
      }
      if (collision.gameObject.CompareTag("Gdye"))
      {
         color = 4;
      }
        if (collision.gameObject.CompareTag("Exit"))
        {
            Player.Wins = Wins+1;
            Player.inshop = true;
            Mudplace.Mud2cue = false;
            Mudplace2.Mud3cue = false;
            Mudplace3.Mud4cue = false;
            Mudplace4.Mud5cue = false;
            Mudplace5.Mud6cue = false;
            UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0.0f,0.0f,0.0f);
            gameObject.transform.position = new Vector3(0,0,-19);
        }
        if (collision.gameObject.CompareTag("Shop item"))
      {
         Player.inshop = false;
         UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0.0f,0.0f,0.0f);
         gameObject.transform.position = Randomcell(9,4);
         m_Rigidbody = GetComponent<Rigidbody>();
        m_Rigidbody.constraints = 
            RigidbodyConstraints.FreezePosition | 
            RigidbodyConstraints.FreezeRotation;
        
      }
      if (collision.gameObject.CompareTag("Retry"))
      {
         Player.gameovermusic = false;
         if(Gamblemode.LETSGOGAMBLING == true)
         {
          if(Player.Wins > Player.Gamblewins)
            {
               Player.Gamblewins = Player.Wins;
            }  
         }
         else{
         if(Player.Wins > Player.BestWins)
         {
            Player.BestWins = Player.Wins;
         }
         }
         Player.Wins = 0;
         Visiontrack.camlock = 1;
         Player.inshop = false;
         UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0.0f,0.0f,0.0f);
         gameObject.transform.position = Randomcell(9,4);
      }
      if (collision.gameObject.CompareTag("Leave"))
      {
         Application.Quit();
      }
      if (collision.gameObject.CompareTag("Musicstart"))
      {
         audioSource = GetComponent<AudioSource>();
         audioSource.Play();
      }
      if (collision.gameObject.CompareTag("Musicstop"))
      {
         audioSource = GetComponent<AudioSource>();
         audioSource.Stop();
      }
      if (collision.gameObject.CompareTag("EmergencyB"))
      {
         UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
         rb.velocity = new Vector3(0.0f,7f,0.0f);
      }
      if (collision.gameObject.CompareTag("EmergencyT"))
      {
         UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
         rb.velocity = new Vector3(0.0f,-7f,0.0f);
      }
      if (collision.gameObject.CompareTag("EmergencyL"))
      {
         UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
         rb.velocity = new Vector3(7.0f,0f,0.0f);
      }
      if (collision.gameObject.CompareTag("EmergencyR"))
      {
         UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
         rb.velocity = new Vector3(-7.0f,0f,0.0f);
      }
      if (collision.gameObject.CompareTag("Crusher"))
      {
         Timerblock.FAIL = true;
      }
      if (collision.gameObject.CompareTag("Ice"))
      {
         Debug.Log("Collided");
         if (Input.GetKeyDown(KeyCode.D))
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(40.0f,0.0f,0.0f);
         }
         if (Input.GetKeyDown(KeyCode.A))
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(-99.0f,0.0f,0.0f);
         }
         if (Input.GetKeyDown(KeyCode.W))
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0.0f,99.0f,0.0f);
         }
         if (Input.GetKeyDown(KeyCode.S))
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0.0f,-99.0f,0.0f);
         }
      }
    }
    void Update()
    {
      if(konamicheck.ksendplayer == true)
      {
         gameObject.transform.position = new Vector3(30.6f,6.42f,-85.93f);
         konamicheck.ksendplayer = false;
      }
      if(swapit == true)
      {
         burstsight = false;
      }
      if(burst == true)
      {
         burstsightprime = true;
      }
      if(burstsightprime == true)
      {
         if(burst == false)
         {
            burstsight = true;
            burstsightprime = false;
         }
      }
      if(direction == 0)
      {
         yrot = transform.localEulerAngles.y;
         if(burstsight == true)
         {
            transform.eulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y+70f, 0f);
         }
         else{
         if(muddy == true)
         {
            transform.eulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y+2f, 0f);
         }
         else
         {
            if(icy == true)
            {
               transform.eulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y+70f, 0f);
            }
            else
            {
               transform.eulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y+7f, 0f);
            }
         }
         }
      }
      if(direction == 1)
      {
         yrot = transform.localEulerAngles.y;
         if(burstsight == true)
         {
            transform.eulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y-70f, 0f);
         }
         else{
         if(muddy == true)
         {
            transform.eulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y-2f, 0f);
         }
         else
         {
            if(icy == true)
            {
               transform.eulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y-70f, 0f);
            }
            else
            {
               transform.eulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y-7f, 0f);
            }
         }
         }
      }
      if(direction == 2)
      {
         if(burstsight == true)
         {
            transform.eulerAngles = new Vector3(transform.localEulerAngles.x+70f, transform.localEulerAngles.y, transform.localEulerAngles.z+70f);
         }
         else{
         if(muddy == true)
         {
            transform.eulerAngles = new Vector3(transform.localEulerAngles.x+2f, transform.localEulerAngles.y, transform.localEulerAngles.z+2f);
         }
         else
         {
            if(icy == true)
            {
               transform.eulerAngles = new Vector3(transform.localEulerAngles.x+70f, transform.localEulerAngles.y, transform.localEulerAngles.z+70f);
            }
            else
            {
               transform.eulerAngles = new Vector3(transform.localEulerAngles.x+7f, transform.localEulerAngles.y, transform.localEulerAngles.z+7f);
            }
         }
         }
      }
      if(direction == 3)
      {
         if(burstsight == true)
         {
            transform.eulerAngles = new Vector3(transform.localEulerAngles.x-70f, transform.localEulerAngles.y, transform.localEulerAngles.z-70f);
         }
         else{
         if(muddy == true)
         {
            transform.eulerAngles = new Vector3(transform.localEulerAngles.x-2f, transform.localEulerAngles.y, transform.localEulerAngles.z-2f);
         }
         else
         {
            if(icy == true)
            {
               transform.eulerAngles = new Vector3(transform.localEulerAngles.x-70f, transform.localEulerAngles.y, transform.localEulerAngles.z-70f);
            }
            else
            {
               transform.eulerAngles = new Vector3(transform.localEulerAngles.x-7f, transform.localEulerAngles.y, transform.localEulerAngles.x-7f);
            }
         }
         }
      }
      if(swapit == true){
      if(muddy == true)
      {
         if(icy == true)
         {
            burst = true;
         }
      }
      }
      Player.PlaXer = transform.position.x;
      Player.PlaYer = transform.position.y;
      if(Pathcreate.pathdone == true){
         m_Rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
         if(konamicheck.kunami == true)
         {
            if (Input.GetKeyDown(KeyCode.D))
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(13.0f,0.0f,0.0f);
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-13.0f,0.0f,0.0f);
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,13.0f,0.0f);
            }
            if (Input.GetKeyDown(KeyCode.S))
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-13.0f,0.0f);
            }
         }
         else{
         if (Input.GetKeyDown(KeyCode.D))
     {
      direction = 0;
      swapit = true;
         if(muddy == true)
            {
               if(disort == true)
               {
                  UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f,1.0f,0.0f);
        dmudsound = true;
               }
               else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(1.0f,0.0f,0.0f);
        mudsound = true;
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
        sdistortsound = true;
                  }
                  else{
                  UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(35.0f,0.0f,0.0f);
        slidesound = true;
                  }
               }
               else{
                  if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,5.0f,0.0f);
        distortsound = true;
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
      swapit = true;
         if(muddy == true)
            {
               if(disort == true)
               {
                  UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f,-1.0f,0.0f);
        dmudsound = true;
               }
               else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-1.0f,0.0f,0.0f);
        mudsound = true;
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
        sdistortsound = true;
                  }
                  else{
                  UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-35.0f,0.0f,0.0f);
        slidesound = true;
                  }
               }
               else{
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-5.0f,0.0f);
        distortsound = true;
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
      swapit = true;
       if(muddy == true)
            {
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-1.0f,0.0f,0.0f);
        dmudsound = true;
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,1.0f,0.0f);
        mudsound = true;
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
        sdistortsound = true;
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,35.0f,0.0f);
        slidesound = true;
                  }
               }
               else{
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-5.0f,0.0f,0.0f);
        distortsound = true;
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
      swapit = true;
       if(muddy == true)
            {
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(1.0f,0.0f,0.0f);
        dmudsound = true;
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-1.0f,0.0f);
        mudsound = true;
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
        sdistortsound = true;
                  }
                  else{
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-35.0f,0.0f);
        slidesound = true;
                  }
               }
               else{
               if(disort == true)
                  {
                     UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(5.0f,0.0f,0.0f);
        distortsound = true;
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
      }
      if(Player.inshop == true)
      {
         m_Rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
         if (Input.GetKeyDown(KeyCode.D))
     {
        direction = 0;
        UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(5.0f,0.0f,0.0f);

     }   
     if (Input.GetKeyDown(KeyCode.A))
     {
      direction = 1;
         if(Mathf.Round(Player.PlaXer) == Mathf.Round(Mudplace.Muddy1x)){
            if(Mathf.Round(Player.PlaYer) == Mathf.Round(Mudplace.Muddy1y)){
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-1.0f,0.0f,0.0f);
            }
            else
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-5.0f,0.0f,0.0f);
            }
         }
         else{
        UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-5.0f,0.0f,0.0f);
         }
     }   
     if (Input.GetKeyDown(KeyCode.W))
     {
      direction = 2;
       if(Mathf.Round(Player.PlaXer) == Mathf.Round(Mudplace.Muddy1x)){
            if(Mathf.Round(Player.PlaYer) == Mathf.Round(Mudplace.Muddy1y)){
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,1.0f,0.0f);
            }
            else
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,5.0f,0.0f);
            }
         }
         else{
        UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,5.0f,0.0f);
         }
     }   
     if (Input.GetKeyDown(KeyCode.S))
     {
      direction = 3;
       if(Mathf.Round(Player.PlaXer) == Mathf.Round(Mudplace.Muddy1x)){
            if(Mathf.Round(Player.PlaYer) == Mathf.Round(Mudplace.Muddy1y)){
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-1.0f,0.0f);
            }
            else
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-5.0f,0.0f);
            }
         }
         else{
        UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-5.0f,0.0f);
         }
     }
      }
      if (Input.GetKeyDown(KeyCode.L))
      {
            Application.Quit();
      }
     if(Timerblock.FAIL == true)
      {
            Visiontrack.camlock = 2;
            Player.inshop = true;
            UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0.0f,0.0f,0.0f);
            gameObject.transform.position = new Vector3(0,0,-45);
            Timerbane.Timer = false;
            Timerblock.FAIL = false;
            Mud.Mudexist = false;
            Mudplace.Mud2cue = false;
            Mudplace2.Mud3cue = false;
            Mudplace3.Mud4cue = false;
            Mudplace4.Mud5cue = false;
            Mudplace5.Mud6cue = false;
            ComplexI.Tier1complex = false;
            Crusher.Crushingtime = false;
            Swapwalls.Swappers = false;
            Crushtime.crushtime = 0;
            tilechanceup.floorchance = 0;
            Timershrink.Timespeed = 0;
            wallchance.Wallodds = 0;
            ComplexII.Tier2complex = false;
            ComplexII.Morewall = 0;
            DualCrusher.AnotherCrushingtime = false;
            imposterwall.Fakers = false;
            alilfunnytile.funnyexist = false;
            keyI.Key1 = false;
            keyposition.unlocked = false;
            crusheroffset.nomoresync = false;
            movingwalls.movers = false;
            Blind.blindexist = false;
            Lethalwalls.Fatality = false;
            KeyII.Key2 = false;
            thebigone.bossasscrusher = false;
            Clonemean.Cruelclone = false;
            reverseclone.Oppiclone = false;
            speedyclone.likethesnail = false;
            Lockedinready.targetinsight = false;
            ice.Iceexist = false;
            audioSource = GetComponent<AudioSource>();
            audioSource.Stop();
            Player.gameovermusic = true;
      }
    }
   IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
  Player.BlindMe = false;
}
}
