using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Currencyamount : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Thespawningofmoney.chaching == true)
        {
        GetComponent<TextMeshPro>().text = "Coins: "+Player.coincount;
        }
    }
}
