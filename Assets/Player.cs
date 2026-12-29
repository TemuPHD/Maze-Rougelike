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
      public static bool auido = true;
      public static bool goingdown = false;
      public static bool INferno = false;
      public static bool swordtutorial = false;
         public static bool WelcometoHell = false;
         public static bool hellshop = false;
      public static bool slashL = false;
      public static bool slashR = false;
      public static bool slashU = false;
      public static bool slashD = false;
      public static bool Infernalmazegen = false;
      public static bool becausetheotherjustwontfuckingwork = false;
      public static bool onfire = false;
   public static float PlaXer;
   public static float PlaYer;
   public static float PlaZer;
   public static float Wins;
   public static float BestWins;
   public static float Gamblewins;
    public static float color = 1;
    public static float Musiclevel = 0;
    public static float hellwins;
    public static float besthellwins;
    public static float coincount;
   private bool muddy = false;
   private bool icy = false;
   private bool disort = false;
   private bool burst = false;
   private bool burstsight = false;
   private bool burstsightprime = false;
   private bool preventstuckhd = false;
   private float direction = 10;
   private float yrot = 0;
   private float hellchecker = 0;
   
   public Vector3 Randomcell(int width, int height)
   {
      //var r = new Random();
     return new Vector3(-12.7f+(3*Random.Range(0,width)),5.64f-(3*Random.Range(0,height)),0);
   }
    // Start is called before the first frame update
    void Start()
    {
      RenderSettings.skybox.SetColor("_SkyTint",new Color(0,0,0,0));
      hellchecker=PlayerPrefs.GetFloat("Hellopened");
      if(hellchecker == 1)
      {
         WelcometoHell = true;
      }
      coincount = PlayerPrefs.GetFloat("Mazemoney");
      besthellwins = PlayerPrefs.GetFloat("Hellscore");
        BestWins=PlayerPrefs.GetFloat("metafile");
        Gamblewins=PlayerPrefs.GetFloat("metafileG");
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
      if (mud.CompareTag("Flames"))
        {
        onfire = true;
        }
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
      if (mud.CompareTag("Decent"))
      {
         RenderSettings.skybox.SetColor("_SkyTint",Color.red);
         goingdown = true;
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
               else
               {
                 if(PlaXer < -13.742)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva25.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva25.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva25.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva25.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva25.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva26.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva26.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva26.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva26.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva26.canvacolor = 4;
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
                  canva27.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva27.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva27.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva27.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva27.canvacolor = 4;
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
                  canva28.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva28.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva28.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva28.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva28.canvacolor = 4;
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
                  canva29.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva29.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva29.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva29.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva29.canvacolor = 4;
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
                  canva30.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva30.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva30.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva30.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva30.canvacolor = 4;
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
                  canva31.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva31.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva31.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva31.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva31.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva32.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva32.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva32.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva32.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva32.canvacolor = 4;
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
                     if(PlaXer < -8.37)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva33.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva33.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva33.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva33.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva33.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva34.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva34.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva34.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva34.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva34.canvacolor = 4;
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
                  canva35.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva35.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva35.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva35.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva35.canvacolor = 4;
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
                  canva36.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva36.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva36.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva36.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva36.canvacolor = 4;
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
                  canva37.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva37.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva37.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva37.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva37.canvacolor = 4;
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
                  canva38.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva38.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva38.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva38.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva38.canvacolor = 4;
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
                  canva39.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva39.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva39.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva39.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva39.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva40.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva40.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva40.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva40.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva40.canvacolor = 4;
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
                        if(PlaXer < -2.826)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva41.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva41.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva41.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva41.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva41.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva42.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva42.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva42.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva42.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva42.canvacolor = 4;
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
                  canva43.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva43.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva43.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva43.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva43.canvacolor = 4;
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
                  canva44.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva44.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva44.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva44.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva44.canvacolor = 4;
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
                  canva45.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva45.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva45.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva45.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva45.canvacolor = 4;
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
                  canva46.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva46.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva46.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva46.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva46.canvacolor = 4;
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
                  canva47.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva47.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva47.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva47.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva47.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva48.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva48.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva48.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva48.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva48.canvacolor = 4;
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
                           if(PlaXer < 2.56)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva49.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva49.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva49.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva49.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva49.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva50.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva50.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva50.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva50.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva50.canvacolor = 4;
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
                  canva51.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva51.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva51.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva51.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva51.canvacolor = 4;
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
                  canva52.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva52.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva52.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva52.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva52.canvacolor = 4;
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
                  canva53.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva53.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva53.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva53.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva53.canvacolor = 4;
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
                  canva54.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva54.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva54.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva54.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva54.canvacolor = 4;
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
                  canva55.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva55.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva55.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva55.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva55.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva56.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva56.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva56.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva56.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva56.canvacolor = 4;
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
                              if(PlaXer < 7.964)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva57.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva57.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva57.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva57.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva57.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva58.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva58.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva58.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva58.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva58.canvacolor = 4;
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
                  canva59.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva59.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva59.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva59.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva59.canvacolor = 4;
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
                  canva60.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva60.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva60.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva60.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva60.canvacolor = 4;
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
                  canva61.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva61.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva61.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva61.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva61.canvacolor = 4;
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
                  canva62.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva62.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva62.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva62.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva62.canvacolor = 4;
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
                  canva63.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva63.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva63.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva63.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva63.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva64.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva64.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva64.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva64.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva64.canvacolor = 4;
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
                                 if(PlaXer < 13.368)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva65.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva65.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva65.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva65.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva65.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva66.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva66.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva66.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva66.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva66.canvacolor = 4;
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
                  canva67.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva67.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva67.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva67.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva67.canvacolor = 4;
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
                  canva68.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva68.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva68.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva68.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva68.canvacolor = 4;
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
                  canva69.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva69.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva69.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva69.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva69.canvacolor = 4;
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
                  canva70.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva70.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva70.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva70.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva70.canvacolor = 4;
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
                  canva71.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva71.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva71.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva71.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva71.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva72.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva72.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva72.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva72.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva72.canvacolor = 4;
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
                                    if(PlaXer < 18.769)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva73.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva73.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva73.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva73.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva73.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva74.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva74.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva74.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva74.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva74.canvacolor = 4;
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
                  canva75.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva75.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva75.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva75.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva75.canvacolor = 4;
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
                  canva76.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva76.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva76.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva76.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva76.canvacolor = 4;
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
                  canva77.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva77.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva77.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva77.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva77.canvacolor = 4;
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
                  canva78.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva78.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva78.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva78.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva78.canvacolor = 4;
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
                  canva79.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva79.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva79.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva79.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva79.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva80.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva80.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva80.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva80.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva80.canvacolor = 4;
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
                                       if(PlaXer < 24.27)
         {
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva81.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva81.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva81.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva81.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva81.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva82.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva82.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva82.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva82.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva82.canvacolor = 4;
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
                  canva83.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva83.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva83.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva83.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva83.canvacolor = 4;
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
                  canva84.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva84.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva84.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva84.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva84.canvacolor = 4;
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
                  canva85.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva85.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva85.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva85.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva85.canvacolor = 4;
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
                  canva86.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva86.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva86.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva86.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva86.canvacolor = 4;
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
                  canva87.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva87.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva87.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva87.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva87.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva88.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva88.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva88.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva88.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva88.canvacolor = 4;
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
         else{
            if(PlaYer > 14.972)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva89.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva89.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva89.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva89.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva89.canvacolor = 4;
                  }
               }
            }
            else{
            if(PlaYer > 10.33)
            {
               if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva90.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva90.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva90.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva90.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva90.canvacolor = 4;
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
                  canva91.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva91.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva91.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva91.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva91.canvacolor = 4;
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
                  canva92.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva92.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva92.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva92.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva92.canvacolor = 4;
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
                  canva93.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva93.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva93.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva93.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva93.canvacolor = 4;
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
                  canva94.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva94.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva94.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva94.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva94.canvacolor = 4;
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
                  canva95.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva95.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva95.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva95.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva95.canvacolor = 4;
                  }
               }
            }
                              else
                              {
                                 if (Input.GetKey(KeyCode.Space)){
               if(color == 0)
               {
                  canva96.canvacolor = 0;
               }
               if(color == 1)
               {
                  canva96.canvacolor = 1;
               }
               if(color == 2)
                  {
                     canva96.canvacolor = 2;
                  }
                  if(color == 3)
                  {
                     canva96.canvacolor = 3;
                  }
                  if(color == 4)
                  {
                     canva96.canvacolor = 4;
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
      if (mud.CompareTag("Flames"))
      {
         helltimer.cooloff = true;
      }
      if (mud.CompareTag("Decent"))
      {
         goingdown = false;
      }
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
      if (collision.gameObject.CompareTag("Money"))
      {
         coincount = coincount + 1;
      }
      if (collision.gameObject.CompareTag("Hretry"))
      {
         if(hellwins > besthellwins)
         {
            besthellwins = hellwins;
            PlayerPrefs.SetFloat("Hellscore",besthellwins);
  PlayerPrefs.Save();
         }
         coincount = Mathf.Floor(coincount/2);
         hellwins = 0;
         Helltimerforce.Helltime = false;
         helltimer.wompwomp = false;
         becausetheotherjustwontfuckingwork = true;
      }
      if (collision.gameObject.CompareTag("Pshopitem"))
      {
         gameObject.transform.position = new Vector3(-999f,-14990.49f,-1998.87f);
         Hellpathcreate.primethisshit = true;
         hellshop = false;
      }
      if (collision.gameObject.CompareTag("Pandemonium"))
      {
         helltimer.calltime = false;
         hellmazewalls.checkittime = false;
            Hellpathcreate.toanchor2 = false;
            Hellpathcreate.toanchor1 = false;
            Hellpathcreate.toPlayer = false;
            Hellpathcreate.atPlayerx = false;
            hellshop = true;
            hellwins = hellwins + 1;
         gameObject.transform.position = new Vector3(-1.55f,-140.49f,-18.87f);
      }
      if (collision.gameObject.CompareTag("Entrancetothenether"))
      {
         INferno = true;
         //if(WelcometoHell == false)
        // {
            swordtutorial = true;
            gameObject.transform.position = new Vector3(390.89f,-241.69f,-40.4f);
        // }
        // else
        // {
         //   Infernalmazegen = true;
        // }
      }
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
         if(INferno == true)
         {
            coincount = Mathf.Floor(coincount/2);
            PlayerPrefs.SetFloat("Mazemoney",Player.coincount);
  PlayerPrefs.Save();
         }
         Player.gameovermusic = false;
         if(Gamblemode.LETSGOGAMBLING == true)
         {
          if(Player.Wins > Player.Gamblewins)
            {
               Player.Gamblewins = Player.Wins;
               PlayerPrefs.SetFloat("metafileG",Player.Gamblewins);
  PlayerPrefs.Save();
            }  
         }
         else{
         if(Player.Wins > Player.BestWins)
         {
            PlayerPrefs.SetFloat("metafile",Player.BestWins);
  PlayerPrefs.Save();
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
         INferno = false;
      }
      if (collision.gameObject.CompareTag("Leave"))
      {
         if(INferno == true)
         {
            coincount = Mathf.Floor(coincount/2);
            PlayerPrefs.SetFloat("Mazemoney",Player.coincount);
  PlayerPrefs.Save();
         }
         if(Gamblemode.LETSGOGAMBLING == true)
         {
          if(Player.Wins > Gamblewins)
            {
               PlayerPrefs.SetFloat("metafileG",Player.Gamblewins);
  PlayerPrefs.Save();
            }  
         }
         else{
         if(Player.Wins > BestWins)
         {
            BestWins = Wins;
              PlayerPrefs.SetFloat("metafile",Player.BestWins);
  PlayerPrefs.Save();
         }
         }
         Application.Quit();
      }
      if (collision.gameObject.CompareTag("Musicstart"))
      {
         audioSource = GetComponent<AudioSource>();
            auido = true;
      }
      if (collision.gameObject.CompareTag("Musicstop"))
      {
         audioSource = GetComponent<AudioSource>();
         audioSource.Stop();
         auido = false;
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
      if(auido == true)
      {
         if(goingdown == true)
         {
            Musiclevel =-0.6f;
         }
         else{
         if(Visiontrack.camlock == 2)
         {
            Musiclevel = 0;
         }
         else{
         if(Player.Wins > 1)
         {
            if(Player.Wins > 6)
               {
                  if(Player.Wins > 11)
                  {
                     if(Player.Wins > 16)
                     {
                        if(Player.Wins > 21)
                        {
                           if(Player.Wins > 32)
                           {
                              Musiclevel = 7;
                           }
                           Musiclevel = 6;
                        }
                        else
                        Musiclevel = 5;
                     }
                     else
                     Musiclevel = 4;
                  }
                  else
                  Musiclevel = 3;
               }
               else
            Musiclevel = 2;
         }
         else
         {
            Musiclevel = 1;
         }
         }
         }
      }
      else
      {
         Musiclevel = 0;
      }
      if(konamicheck.ksendplayer == false){
      Rigidbody rb = GetComponent<Rigidbody>();
if (rb.velocity.sqrMagnitude < 0.01f)
         {
            direction = 10;
         }
      }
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
            transform.Rotate(70,0,0,Space.World);
         }
         else{
         if(muddy == true)
         {
            transform.Rotate(2,0,0,Space.World);
         }
         else
         {
            if(icy == true)
            {
               transform.Rotate(70,0,0,Space.World);
            }
            else
            {
               transform.Rotate(7,0,0,Space.World);
            }
         }
         }
      }
      if(direction == 3)
      {
         if(burstsight == true)
         {
            transform.Rotate(-70,0,0,Space.World);
         }
         else{
         if(muddy == true)
         {
            transform.Rotate(-2,0,0,Space.World);
         }
         else
         {
            if(icy == true)
            {
               transform.Rotate(-70,0,0,Space.World);
            }
            else
            {
               transform.Rotate(-7,0,0,Space.World);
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
      Player.PlaZer = transform.position.z;
      if(INferno == false){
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
      if(INferno == true)
      {
         if (Input.GetKeyDown(KeyCode.LeftArrow))
         {
            if(CooldownSlash.cooldown == false)
            {
               slashL = true;
               CooldownSlash.cooldown = true;
            }
         }
         if (Input.GetKeyDown(KeyCode.RightArrow))
         {
            if(CooldownSlash.cooldown == false)
            {
               slashR = true;
               CooldownSlash.cooldown = true;
            }
         }
         if (Input.GetKeyDown(KeyCode.UpArrow))
         {
            if(CooldownSlash.cooldown == false)
            {
               slashU = true;
               CooldownSlash.cooldown = true;
            }
         }
         if (Input.GetKeyDown(KeyCode.DownArrow))
         {
            if(CooldownSlash.cooldown == false)
            {
               slashD = true;
               CooldownSlash.cooldown = true;
            }
         }
      }
      if(swordtutorial == true)
      {
         gameObject.transform.position = new Vector3(390.89f,-241.69f,-40.4f);
      }
      if(funnyfalleffect.Tutorialdone == true)
      {
         swordtutorial = false;
         PlayerPrefs.SetFloat("Hellopened",1);
  PlayerPrefs.Save();
         becausetheotherjustwontfuckingwork = true;
         funnyfalleffect.Tutorialdone = false;
      }
      if(infernogoal.idkanymore == true)
      {
         Infernalmazegen = false;
      }
      if(INferno == true)
      {
         RenderSettings.skybox.SetColor("_SkyTint",Color.red);
      }
      else
      {
         RenderSettings.skybox.SetColor("_SkyTint",new Color(0,0,0.1f,0.1f));
      }
      if(Hellpathcreate.generated == true)
      {
         UnityEngine.Rigidbody rb;
            rb = GetComponent<Rigidbody>();
            rb.velocity = new Vector3(0.0f,0.0f,0.0f);
         gameObject.transform.position = new Vector3(Hellplayermarker.heldX,Hellplayermarker.heldY,71.03f);
         hellmazewalls.checkittime = false;
         Hellpathcreate.generated = false;
      }
      if(INferno == true)
      {
         if (Input.GetKeyDown(KeyCode.D))
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(9.0f,0.0f,0.0f);
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(-9.0f,0.0f,0.0f);
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,9.0f,0.0f);
            }
            if (Input.GetKeyDown(KeyCode.S))
            {
               UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,-9.0f,0.0f);
            }
      }
      if(helltimer.wompwomp == true)
      {
         if(preventstuckhd == false)
         {
            UnityEngine.Rigidbody rb;
        rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0.0f,0.0f,0.0f);
        gameObject.transform.position = new Vector3(-1.55f,-140.49f,-82.22f);
            preventstuckhd = true;
         }
      }
      else
      {
         preventstuckhd = false;
      }
      //DEV STUFF REMOVE FOR BUILDS
      //PlayerPrefs.SetFloat("metafile",0);
  //PlayerPrefs.Save();
 // PlayerPrefs.SetFloat("metafileG",0);
// PlayerPrefs.Save();
 //PlayerPrefs.SetFloat("Hellopened",0);
 //PlayerPrefs.Save();
 //PlayerPrefs.SetFloat("Hellscore",0);
  //PlayerPrefs.Save();
  //PlayerPrefs.SetFloat("Mazemoney",0);
  //PlayerPrefs.Save();
  
  //BattleTownReview Help stuff Remove post battletown
   if (Input.GetKeyDown(KeyCode.H))
      {
         WelcometoHell = true;
      }
    }
    //Also note to self re-enable the skipping of tutorial if already completed postbattle town
   IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
  Player.BlindMe = false;
}
}
