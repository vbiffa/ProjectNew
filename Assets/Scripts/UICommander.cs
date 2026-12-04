using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICommander : MonoBehaviour
{
    // Start is called before the first frame update
    GameManager gameManager;
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }
    public void UINextLevel()
    {
        gameManager.NextLevel();
    }
}
