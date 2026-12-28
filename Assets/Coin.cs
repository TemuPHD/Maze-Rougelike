using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool activatationcodes = false;
    private bool firstgen = false;
    private float moneyodds = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }
private void OnCollisionEnter(Collision collision)
    {
      if (collision.gameObject.CompareTag("Player"))
        {
            moneyodds = 0;
        }
    }
void OnTriggerEnter(Collider Coin)
    {
      if (Coin.CompareTag("Blade"))
        {
            Player.coincount = Player.coincount + 1;
            moneyodds = 0;
        }
        }
    // Update is called once per frame
    void Update()
    {
        if(Thespawningofmoney.chaching == true)
        {
            if(firstgen == false)
            {
                moneyodds = Random.Range(1,9);
                    firstgen = true;
            }
            if(Player.hellshop == true)
            {
                if(activatationcodes = false)
                {
                    moneyodds = Random.Range(1,9);
                    activatationcodes = true;
                }
            }
            else
            {
                activatationcodes = false;
            }
            if(moneyodds == 6)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,71.03f);
            }
            else
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-6699);
            }
        }
        else
        {
            firstgen = false;
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-6699);
        }
    }
}
