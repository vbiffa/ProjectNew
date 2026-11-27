using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class UIcontroller : MonoBehaviour
{
    [SerializeField] GameObject moneyUIPref;
    GameObject moneyUI;
    TextMeshProUGUI moneyText;
    void Start()
    {
        moneyUI = Instantiate(moneyUIPref, new Vector3(0,0,0), Quaternion.identity);
        moneyUI.transform.SetParent(null);
        moneyText = moneyUI.GetComponentInChildren<TextMeshProUGUI>();
    }
    public void UpdateMoney(float money)
    {
        moneyText.text = "Money: " + money.ToString();
    }
}
