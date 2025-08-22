using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BallItems : MonoBehaviour
{
    [SerializeField] private BallsInformation ballsInformation;

    public string ThisBallName;

    private void Awake()
    {
        foreach (Balls item in ballsInformation.balls)
        {
            if (item.Ballname == ThisBallName)
            {
                if (item.IsBought)
                {
                    if (transform.childCount > 2)
                        transform.GetChild(2).gameObject.SetActive(false);
                }
            }
        }
    }

    private void Update()
    {
        if (ballsInformation.GetBallByName(ThisBallName).IsSelectedBall)
        {
            transform.GetChild(1).transform.GetChild(0).GetComponent<TMP_Text>().text = "Selected";
        }
        else
        {
            transform.GetChild(1).transform.GetChild(0).GetComponent<TMP_Text>().text = "Select";
        }
    }

    public void BallByuClick(string ballName)
    {
        int ballPrice = ballsInformation.GetBallByName(ballName).BallPrice;
        if (FindObjectOfType<MenuManager>().BuyItem(ballPrice))
        {
            PlayerPrefs.SetInt(ballName,1);
            ballsInformation.GetBallByName(ballName).IsBought = true;
            transform.GetChild(2).gameObject.SetActive(false);
        }
    }

}
