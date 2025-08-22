using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartSection : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private int NumberOfHearts;
    [SerializeField] private int Price;
    [SerializeField] private GameInformation gameInformation;
    [SerializeField] MenuManager menuManager;

    public void BuyButtonClick()
    {
        if (menuManager.BuyItem(Price))
        {
            gameInformation.Hearts += NumberOfHearts;
            menuManager.RefreshMenuValues();
        }
    }
}
