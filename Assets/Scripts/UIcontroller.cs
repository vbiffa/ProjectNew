using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class UIcontroller : MonoBehaviour
{
    [SerializeField] GameObject moneyUIPref;
    GameObject moneyUI;
    TextMeshProUGUI moneyText;
    GameObject nextLevelButton;
    void Start()
    {
        moneyUI = Instantiate(moneyUIPref, new Vector3(0,0,0), Quaternion.identity);
        moneyUI.transform.SetParent(null);
        moneyText = moneyUI.GetComponentInChildren<TextMeshProUGUI>();
        nextLevelButton = GameObject.FindGameObjectWithTag("NextLevelButton");
        nextLevelButton.SetActive(false);
    }
    public void UpdateMoney(float money)
    {
        moneyText.text = "Money: " + money.ToString();
    }
    public void ToggleNextLevel(bool isActive)
    {
        nextLevelButton.SetActive(isActive);
    }
}
