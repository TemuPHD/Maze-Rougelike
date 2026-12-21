using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class konamicheck : MonoBehaviour
{
    public static bool kunami = false;
    public static bool ksendplayer = false;
    private float inputlevel = 0;
    private bool refrest = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.Wins > 0)
        {
            kunami = false;
        }
        if(Player.Wins == 0)
        {
            if(inputlevel == 0){
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if(refrest == false)
                    {
                        inputlevel = 1;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.UpArrow))
            {
                
                inputlevel = 0;
            }
                    }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 1){
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if(refrest == false)
                    {
                        inputlevel = 2;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.UpArrow))
            {
                inputlevel = 0;
                
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 2){
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if(refrest == false)
                    {
                        inputlevel = 3;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.DownArrow))
            {
                inputlevel = 0;
                
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 3){
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if(refrest == false)
                    {
                        inputlevel = 4;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.DownArrow))
            {
                inputlevel = 0;
                
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 4){
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                if(refrest == false)
                    {
                        inputlevel = 5;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.LeftArrow))
            {
                inputlevel = 0;
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 5){
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                if(refrest == false)
                    {
                        inputlevel = 6;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.RightArrow))
            {
                inputlevel = 0;
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 6){
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                if(refrest == false)
                    {
                        inputlevel = 7;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.LeftArrow))
            {
                inputlevel = 0;
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 7){
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                if(refrest == false)
                    {
                        inputlevel = 8;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.RightArrow))
            {
                inputlevel = 0;
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 8){
            if (Input.GetKeyDown(KeyCode.A))
            {
                if(refrest == false)
                    {
                        inputlevel = 9;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.A))
            {
                inputlevel = 0;
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
            if(inputlevel == 9){
            if (Input.GetKeyDown(KeyCode.B))
            {
                if(refrest == false)
                    {
                        ksendplayer = true;
                        kunami = true;
                        inputlevel = 0;
                        refrest = true;
                    }
            }
                else
                {
                    if(refrest == false){
                        if (Input.anyKeyDown){
                    if (!Input.GetKeyDown(KeyCode.B))
            {
                inputlevel = 0;
            }
                        }
                    }
                    else
                    {
                        refrest = false;
                    }
                }
            }
        }
    }
}
