using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BackgroundSection : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private BackgroundInformation backgroundInformation;
    [SerializeField] private GameObject BuyButton, SelectButton;
    [SerializeField] private Sprite SelectOn, SelectOff;
    [SerializeField] private GameManager gameManager;

    private int BackListIndex;

    private void Awake()
    {
        SetBackground();
    }

    private void Start()
    {
        BackListIndex = 0;
    }

    public void NextBackBtnClick(string type)
    {
        Destroy(GameObject.FindGameObjectWithTag("Background"));
        if (type == "Next")
            BackListIndex++;
        else if (type == "Pervious")
            BackListIndex--;
        IndexChecker();
        Instantiate(backgroundInformation.Backgrounds[BackListIndex].BackgroundPrefab, Vector2.zero,
            backgroundInformation.Backgrounds[BackListIndex].BackgroundPrefab.transform.rotation);
        SetBuyButton();
        CheckIfSelected();
    }

    public void SetFirstBackground()
    {
        Destroy(GameObject.FindGameObjectWithTag("Background"));
        Instantiate(backgroundInformation.Backgrounds[BackListIndex].BackgroundPrefab, Vector2.zero,
    backgroundInformation.Backgrounds[BackListIndex].BackgroundPrefab.transform.rotation);
        CheckIfSelected();
    }

    public void SelectBackground()
    {
        foreach (BackgroundsDetail back in backgroundInformation.Backgrounds)
        {
            back.IsSelected = false;
        }
        backgroundInformation.Backgrounds[BackListIndex].IsSelected = true;
        gameManager.After80ScoreBackName = backgroundInformation.Backgrounds[BackListIndex].BackgroundName;
        CheckIfSelected();
    }

    public void BuyBackgroundClick()
    {
        if (FindObjectOfType<MenuManager>().BuyItem(backgroundInformation.Backgrounds[BackListIndex].BackgroundPrice))
        {
            PlayerPrefs.SetInt(backgroundInformation.Backgrounds[BackListIndex].BackgroundName, 1);
            backgroundInformation.Backgrounds[BackListIndex].IsBought = true;
            BuyButton.SetActive(false);
        }
    }

    public void SetBackground()
    {
        Destroy(GameObject.FindGameObjectWithTag("Background"));
        foreach (BackgroundsDetail back in backgroundInformation.Backgrounds)
        {
            if (back.IsSelected)
            {
                gameManager.After80ScoreBackName = back.BackgroundName;
                break;
            }
        }
        SetbackgroundByName("back_Football");
    }

    public void SetbackgroundByName(string backName)
    {
        Destroy(GameObject.FindGameObjectWithTag("Background"));
        var b = backgroundInformation.GetBackgroundByName(backName);
        Instantiate(b.BackgroundPrefab, Vector2.zero,
       b.BackgroundPrefab.transform.rotation);
    }

    private void IndexChecker()
    {
        if (BackListIndex > backgroundInformation.Backgrounds.Count - 1)
        {
            BackListIndex = 0;
        }
        else if (BackListIndex < 0)
        {
            BackListIndex = backgroundInformation.Backgrounds.Count - 1;
        }
    }

    private void SetBuyButton()
    {
        if (!backgroundInformation.Backgrounds[BackListIndex].IsBought)
        {
            BuyButton.SetActive(true);
            BuyButton.transform.GetChild(0).GetComponent<TMP_Text>().text =
                backgroundInformation.Backgrounds[BackListIndex].BackgroundPrice.ToString();
        }
        else
        {
            BuyButton.SetActive(false);
        }
    }


    public void CheckIfSelected()
    {
        if (backgroundInformation.Backgrounds[BackListIndex].IsSelected)
            SelectButton.transform.GetChild(0).GetComponent<Image>().sprite = SelectOn;
        else
            SelectButton.transform.GetChild(0).GetComponent<Image>().sprite = SelectOff;
    }

}
