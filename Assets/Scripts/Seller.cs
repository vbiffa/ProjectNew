using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Seller : MonoBehaviour
{
    Rigidbody rb;
    UIcontroller uicontroller;
    public float money = 0f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        uicontroller = FindObjectOfType<UIcontroller>();
    }
    void Update()
    {
        
    }
    void  OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Loot")
        {
            Destroy(other.gameObject);
            money += 200;
            uicontroller.UpdateMoney(money);
        }
    }
}
