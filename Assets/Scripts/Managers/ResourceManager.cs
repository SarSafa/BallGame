using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    [SerializeField] private GameInformation gameInformation;
    [SerializeField] private BallsInformation ballsInformation;
    [SerializeField] private BackgroundInformation backgroundInformation;
    [SerializeField] private MenuManager menuManager;



    private void Awake()
    {
        BallBoughtChecker();
        BackBoughtCheck();
    }

    private void Start()
    {
        SetMenuValues();
        if(PlayerPrefs.GetInt("First") == 0)
        {
            gameInformation.Gold = 1000;
            gameInformation.Hearts = 20;
            PlayerPrefs.SetInt("Gold", gameInformation.Gold);
            PlayerPrefs.SetInt("Hearts", gameInformation.Hearts);
            PlayerPrefs.SetInt("First", 1);
            menuManager.RefreshMenuValues();
            print("setFirst");
        }
    }

    public void BuyCoin(int amount)
    {
        gameInformation.Gold += amount;
        PlayerPrefs.SetInt("Gold", gameInformation.Gold);
        menuManager.RefreshMenuValues();
    }


    private void SetMenuValues()
    {
        gameInformation.Gold = PlayerPrefs.GetInt("Gold");
        gameInformation.Hearts = PlayerPrefs.GetInt("Hearts");
        menuManager.RefreshMenuValues();
    }

    private void BallBoughtChecker()
    {
        foreach (var ball in ballsInformation.balls)
        {
            if(PlayerPrefs.GetInt(ball.Ballname) == 1)
            {
                ball.IsBought = true;
            }
        }
    }

    private void BackBoughtCheck()
    {
        foreach (var back in backgroundInformation.Backgrounds)
        {
            if (PlayerPrefs.GetInt(back.BackgroundName) == 1)
            {
                back.IsBought = true;
            }
        }
    }
}
