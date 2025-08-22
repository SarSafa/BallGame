using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private ItemSpawner itemSpawner;
    [SerializeField] private GameInformation gameInformation;
    [SerializeField] private GameObject LevelScore, LosePanel, NeedToBuyHeartsPanel;
    [SerializeField] private MenuManager menuManager;
    [SerializeField] private BallStyle ballStyle;
    [SerializeField] private BackgroundSection backgroundSection;
    [SerializeField] private BallsInformation ballsInformation;

    [Header("Text")]
    [SerializeField] private TMP_Text ScoreTxt;

    [Header("Effects")]
    [SerializeField] private GameObject ScoreGainEffect;

    public static bool IsGameStarted;
    public int Score;
    public string After80ScoreBallName;
    public string After80ScoreBackName;

    private void Awake()
    {
        SetStartBall();
        IsGameStarted = false;
        Score = 0;
    }

    private void Start()
    {

        Application.targetFrameRate = 60;


        QualitySettings.vSyncCount = 0;
    }

    private void Update()
    {
        if (IsGameStarted)
        {
            itemSpawner.gameObject.SetActive(true);
            LevelScore.SetActive(true);
            BallApplierOnScore();

        }

        ScoreTxt.text = Score.ToString();

        if (Application.targetFrameRate != 60)
        {
            Application.targetFrameRate = 60;
        }

    }

    public void ScoreIncreaser(int amount)
    {
        ScoreGainEffect.SetActive(true);
        switch (amount)
        {
            case 1:
                ScoreGainEffect.GetComponent<TMP_Text>().text = "+ " + 1;
                break;
            case 3:
                ScoreGainEffect.GetComponent<TMP_Text>().text = "+ " + 3;
                break;
            case 5:
                ScoreGainEffect.GetComponent<TMP_Text>().text = "+ " + 5;
                break;
            default:
                break;
        }

        Invoke(nameof(DisableScoreEffect), .5f);

        Score += amount;
    }

    public void GameOver()
    {
        gameInformation.Hearts--;
        PlayerPrefs.SetInt("Hearts", gameInformation.Hearts);
        if (gameInformation.Hearts <= 0)
        {
            gameInformation.Hearts = 0;
            GameObject.FindGameObjectWithTag("Player").GetComponent<BallControll>().GameOverReset();
        }
        menuManager.RefreshMenuValues();
        IsHeartsEnded();
    }

    public bool InDragHeartsEnded()
    {
        if (gameInformation.Hearts <= 0)
        {
            NeedToBuyHeartsPanel.SetActive(true);
            menuManager.CheckBScore();
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool heartChecker()
    {
        if (gameInformation.Hearts <= 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void NoHeartsToStartTheGame()
    {

    }

    private void DisableScoreEffect()
    {
        ScoreGainEffect.SetActive(false);
    }

    private void IsHeartsEnded()
    {
        if (gameInformation.Hearts <= 0)
        {
            LosePanel.SetActive(true);
        }
    }


    private void BallApplierOnScore()
    {
        if (Score <= 20)
        {
            ballStyle.BallApplier("Football");
            backgroundSection.SetbackgroundByName("back_Football");
        }
        else if (Score <= 40)
        {
            ballStyle.BallApplier("Basketball");
            backgroundSection.SetbackgroundByName("Basketball");
        }
        else if (Score <= 60)
        {
            ballStyle.BallApplier("Tennis");
            backgroundSection.SetbackgroundByName("Tennis");
        }
        else
        {
            ballStyle.BallApplier(After80ScoreBallName);
            backgroundSection.SetbackgroundByName(After80ScoreBackName);

        }
    }

    private void SetStartBall()
    {
        foreach (var item in ballsInformation.balls)
        {
            if (item.IsSelectedBall)
            {
                After80ScoreBallName = item.Ballname;
                break;
            }
        }
    }


}
