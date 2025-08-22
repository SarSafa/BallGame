using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("MenuTexts")]
    [SerializeField] private TMP_Text goldTxt;
    [SerializeField] private TMP_Text heartsTxt;
    [SerializeField] private TMP_Text CScoreTxt, bScoreTxt;

    [Header("Animators")]
    [SerializeField] private Animator UpperAnimator;
    [SerializeField] private Animator LowerAnimator;
    [SerializeField] private Animator BallAnimator;

    [Header("MenuPanels")]
    [SerializeField] private GameObject InventoryPanel;
    [SerializeField] private GameObject BallSection, BackGroundSection, HeartsSection;
    [SerializeField] private GameObject BallSectionButton, BackGroundSectionButton, HeartsSectionButton;
    [SerializeField] private GameObject PasuePanel;


    [Header("Config")]
    [SerializeField] private BallsInformation ballsInformation;
    [SerializeField] private Sprite SectionOn, SectionOff;
    [SerializeField] private BackgroundSection backgroundSection;
    [SerializeField] private GameInformation gameInformation;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SoundEffectManager soundEffectManager;
    [SerializeField] private GameObject BuyHeartsBtn, PauseBtn;


    private readonly int appear = Animator.StringToHash("Appear");
    private readonly int ballInventory = Animator.StringToHash("GoInventory");
    private readonly int goToMenu = Animator.StringToHash("GoToMenu");
    private int CheatCount;

    private void Awake()
    {
        CheatCount = 0;
        RefreshMenuValues();

        UpperAnimator.SetBool(appear, true);
        LowerAnimator.SetBool(appear, true);
        FirstGameGiveBallToManager();
    }

    private void Update()
    {
        if (!GameManager.IsGameStarted)
            if (gameInformation.Hearts <= 0)
                BuyHeartsBtn.SetActive(true);
            else
                BuyHeartsBtn.SetActive(false);
        else
            PauseBtn.SetActive(true);
    }

    public void InventoryBtnClick()
    {
        soundEffectManager.MenuBtnClickAudioPlay();
        BallAnimator.SetTrigger(ballInventory);
        HideMainMune();
        StartCoroutine(PanelShower(InventoryPanel, 0.5f));
    }

    public void InventoryCloseClick()
    {
        soundEffectManager.MenuBtnClickAudioPlay();
        RevealMainMenu();
        InventoryPanel.SetActive(false);
        BallAnimator.SetTrigger(goToMenu);
        backgroundSection.SetBackground();
    }

    #region SectionsController

    public void HeartsSectionClick()
    {
        HeartsSection.SetActive(true);
        BackGroundSection.SetActive(false);
        BallSection.SetActive(false);

        HeartsSectionButton.GetComponent<Image>().sprite = SectionOn;
        BackGroundSectionButton.GetComponent<Image>().sprite = SectionOff;
        BallSectionButton.GetComponent<Image>().sprite = SectionOff;
    }
    public void BallsSectionClick()
    {
        HeartsSection.SetActive(false);
        BackGroundSection.SetActive(false);
        BallSection.SetActive(true);

        HeartsSectionButton.GetComponent<Image>().sprite = SectionOff;
        BackGroundSectionButton.GetComponent<Image>().sprite = SectionOff;
        BallSectionButton.GetComponent<Image>().sprite = SectionOn;
    }
    public void BackgroundsSectionClick()
    {
        HeartsSection.SetActive(false);
        BackGroundSection.SetActive(true);
        BallSection.SetActive(false);

        HeartsSectionButton.GetComponent<Image>().sprite = SectionOff;
        BackGroundSectionButton.GetComponent<Image>().sprite = SectionOn;
        BallSectionButton.GetComponent<Image>().sprite = SectionOff;
    }

    #endregion

    public void BallSelectClick(string ballName)
    {
        soundEffectManager.MenuBtnClickAudioPlay();
        Balls ball = ballsInformation.GetBallByName(ballName);
        foreach (Balls item in ballsInformation.balls)
        {
            item.IsSelectedBall = false;
        }
        ball.IsSelectedBall = true;
        gameManager.After80ScoreBallName = ballName;
    }

    public void CheatBtnClick()
    {
        CheatCount++;
        CheatCountChecker();
    }

    public bool BuyItem(int price)
    {
        int tempGold = gameInformation.Gold;
        if (tempGold >= price)
        {
            soundEffectManager.BuyAudioClip(true);
            tempGold -= price;
            gameInformation.Gold = tempGold;
            PlayerPrefs.SetInt("Gold", tempGold);
            RefreshMenuValues();
            return true;
        }
        else
        {
            soundEffectManager.BuyAudioClip(false);
            return false;
        }
    }

    public void HideMainMune()
    {
        UpperAnimator.SetBool(appear, false);
        LowerAnimator.SetBool(appear, false);
    }

    public void RevealMainMenu()
    {
        UpperAnimator.SetBool(appear, true);
        LowerAnimator.SetBool(appear, true);
    }

    public void RefreshMenuValues()
    {
        goldTxt.text = gameInformation.Gold.ToString();
        heartsTxt.text = gameInformation.Hearts.ToString();
    }

    public void GoToMenuBtnClick()
    {
        setBestScore();
        Time.timeScale = 1;
        soundEffectManager.MenuBtnClickAudioPlay();
        SceneManager.LoadScene("SampleScene");
    }

    public void GetRewardOnAds()
    {
        gameInformation.Gold += 50;
        RefreshMenuValues();
    }

    public void PausePanelClick()
    {
        setBestScore();
        Time.timeScale = 0;
        PasuePanel.SetActive(true);
        CheckBScore();
        CScoreTxt.text = gameManager.Score.ToString();
        bScoreTxt.text = gameInformation.BestScore.ToString();
    }

    public void UnpausePanelClick()
    {
        Time.timeScale = 1;
        PasuePanel.SetActive(false);
    }

    public void CheckBScore()
    {
        if (gameManager.Score >= gameInformation.BestScore)
            gameInformation.BestScore = gameManager.Score;
    }

    private void CheatCountChecker()
    {
        if (CheatCount >= 5)
        {
            gameInformation.Hearts = 999;
            gameInformation.Gold = 9999;
            RefreshMenuValues();
        }
    }

    private IEnumerator PanelShower(GameObject panel, float time)
    {
        yield return new WaitForSeconds(time);
        panel.SetActive(true);
    }

    private void FirstGameGiveBallToManager()
    {
        foreach (Balls item in ballsInformation.balls)
        {
            if (item.IsSelectedBall)
            {
                gameManager.After80ScoreBallName = item.Ballname;
                return;
            }
        }
    }

    private void setBestScore()
    {
        if (gameManager.Score >= gameInformation.BestScore)
        {
            gameInformation.BestScore = gameManager.Score;
            PlayerPrefs.SetInt("BestScore", gameInformation.BestScore);
        }
    }

}
