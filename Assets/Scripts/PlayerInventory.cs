using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerInventory : MonoBehaviour
{
    [SerializeField] Transform rightHand;
    bool autoCollect = false;
    GameObject holding;
    GameObject holdingCurrently;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if(holdingCurrently != null)
        {
            holdingCurrently.transform.position = rightHand.position;
            if(Input.GetKeyDown(KeyCode.G))
            {
                DropItem();
            }
        }
        if(Input.GetKeyDown(KeyCode.F))
        {
            autoCollect = !autoCollect;
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }
    void PickInRH(GameObject item)
    {
        holdingCurrently = Instantiate(item, rightHand.position, Quaternion.identity);
        holdingCurrently.GetComponent<BoxCollider>().enabled = false;
        holdingCurrently.GetComponent<Rigidbody>().useGravity = false;
    }
    void EnableDropped(GameObject dropped)
    {
        dropped.GetComponent<BoxCollider>().enabled = true;
        dropped.GetComponent<Rigidbody>().useGravity = true;
    }
    void DropItem()
    {
        GameObject dropping = Instantiate(holdingCurrently, rightHand.position - new Vector3(0, 0.25f, 0), Quaternion.identity);
        dropping.GetComponent<BoxCollider>().enabled = false;
        dropping.GetComponent<Rigidbody>().useGravity = false;
        Destroy(holdingCurrently);
        autoCollect = false;
        EnableDropped(dropping);
        Invoke("ToggleAutoCollect", 0.1f);
    }
    void ToggleAutoCollect()
    {
        autoCollect  = !autoCollect;
    }
    void  OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Loot")
        {
            if (autoCollect && holdingCurrently == null) 
                {
                    holding = other.gameObject;
                    Destroy(other.gameObject);
                    PickInRH(holding);
                }
        }
    }
}