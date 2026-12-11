using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootGenerator : MonoBehaviour
{
    [SerializeField] GameObject[] lootPrefs;
    UIcontroller uicontroller;
    float totalLootValue;
    void Start()
    {
        uicontroller = FindObjectOfType<UIcontroller>();
    }
    public void GenerateLoot(Transform[] lootPos)
    {
        foreach(Transform lootPosition in lootPos)
        {
            int randomIndex = Random.Range(0,lootPrefs.Length);
            int randomIndex2 = Random.Range(0, 4);
            if (randomIndex2 == 1)
            {
                GameObject loot = Instantiate(lootPrefs[randomIndex], lootPosition.position, Quaternion.identity);
                totalLootValue += 200f;
                Vector3 eulerAngles = loot.transform.eulerAngles;
                eulerAngles.x = -90f; 
                loot.transform.eulerAngles = eulerAngles;
            }                
        }
    }
    public void GenerateLootFromSave(Transform[] lootPos, List<int> saveLoot)
    {
        for (int i = 0; i < lootPos.Length; i+=2)
        {
            int randomIndex = saveLoot[i];
            int randomIndex2 = saveLoot[i+1];
            if (randomIndex2 == 1)
            {
                GameObject loot = Instantiate(lootPrefs[randomIndex], lootPos[i].position, Quaternion.identity);
                totalLootValue += 200f;
                Vector3 eulerAngles = loot.transform.eulerAngles;
                eulerAngles.x = -90f; 
                loot.transform.eulerAngles = eulerAngles;
            }                
        }
    }
    public void CheckMoney(float money)
    {
        if (money >= totalLootValue)
        {
            uicontroller.ToggleNextLevel(true);
        }
        else
        {
            uicontroller.ToggleNextLevel(false);
        }
    }
}
