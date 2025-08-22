using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectManager : MonoBehaviour
{


    public AudioClip BallBounceClip, MenuButtonClip, BuyClip, BuyErrorClip;
    public AudioClip GainHeartClip, LoseHeartClip, ScoreIncreaserClip, GIncreaserClip;

    private AudioSource audioSource;


    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }



    public void BallBounceAudioPlay()
    {
        audioSource.PlayOneShot(BallBounceClip);
    }

    public void MenuBtnClickAudioPlay()
    {
        audioSource.PlayOneShot(MenuButtonClip);
    }

    public void BuyAudioClip(bool sucsess)
    {
        if (sucsess)
            audioSource.PlayOneShot(BuyClip);
        else
            audioSource.PlayOneShot(BuyErrorClip);
    }

    public void ItemClip(string itemName)
    {
        switch (itemName)
        {
            case "GainHeart":
                audioSource.PlayOneShot(GainHeartClip);
                break;
            case "LoseHeart":
                audioSource.PlayOneShot(LoseHeartClip);
                break;
            case "GIncreaser":
                audioSource.PlayOneShot(GIncreaserClip);
                break;
            case "SIncreaser":
                audioSource.PlayOneShot(ScoreIncreaserClip);
                break;
            default:
                break;
        }
    }


}
