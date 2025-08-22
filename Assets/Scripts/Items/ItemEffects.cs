using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemEffects : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private ItemsInformation itemsInformation;
    [SerializeField] private GameInformation gameInformation;
    [SerializeField] private MenuManager menuManager;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SoundEffectManager soundEffectManager;

    [Header("Effects")]
    [SerializeField] private GameObject NegativeEffect;
    [SerializeField] private GameObject PositiveEffect;


    private GameObject Player;

    private void Awake()
    {
        refreshValues();
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    public void ApplyItem(string ItemName)
    {
        switch (ItemName)
        {
            case "GIncreaser":
                StartCoroutine(GravityIncreaser());
                break;
            case "Health":
                GiveHealthToPlayer();
                break;
            case "ScoreIncreaser":
                StartCoroutine(ScoreGainIncreaser());
                break;
            case "Bomb":
                ReduceHealth();
                break;
            default:
                break;
        }
    }

    private IEnumerator GravityIncreaser()
    {
        soundEffectManager.ItemClip("GIncreaser");
        gameManager.ScoreIncreaser(itemsInformation.ScoreAmountOfGravityIncreaser);
        gameInformation.BallGravitysclae = itemsInformation.GravityIncreasAmount;
        yield return new WaitForSeconds(itemsInformation.GravityIncreasDuration);
        gameInformation.BallGravitysclae = 2;

    }

    private void GiveHealthToPlayer()
    {
        soundEffectManager.ItemClip("GainHeart");
        Destroy(Instantiate(PositiveEffect, Vector2.zero, Quaternion.identity), 1f);
        gameInformation.Hearts++;
        menuManager.RefreshMenuValues();
    }

    private void ReduceHealth()
    {
        soundEffectManager.ItemClip("LoseHeart");
        Destroy(Instantiate(NegativeEffect, Vector2.zero, Quaternion.identity), 1f);
        gameInformation.Hearts--;
        menuManager.RefreshMenuValues();
        if (gameInformation.Hearts <= 0)
        {
            gameInformation.Hearts = 0;
            gameManager.GameOver();
        }
    }

    private IEnumerator ScoreGainIncreaser()
    {
        soundEffectManager.ItemClip("SIncreaser");
        gameInformation.ScoreGain = itemsInformation.NewScoreGainAmount;
        yield return new WaitForSeconds(itemsInformation.SGIDuration);
        gameInformation.ScoreGain = 1;
    }

    private void refreshValues()
    {
        gameInformation.BallGravitysclae = 2;
        gameInformation.ScoreGain = 1;
    }
}
