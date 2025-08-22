using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManagerInSetting : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private Sprite VolumeOn, VolumeOff;
    [SerializeField] private GameObject  VolumeBtn;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private string type;

    private float Volume;

    private void Awake()
    {
        if (type == "Music")
        {
            audioSource = GameObject.Find("_MusicManager").GetComponent<AudioSource>();
            Volume = audioSource.volume;
        }
        else
        {
            audioSource.volume = 1f;
        }
    }

    private void Update()
    {
        if (audioSource.volume <= 0)
        {
            VolumeBtn.GetComponent<Image>().sprite = VolumeOff;
        }
        else
        {
            VolumeBtn.GetComponent<Image>().sprite = VolumeOn;
        }
    }

    public void OnAndOffBtnClick()
    {
        if (audioSource.volume > 0)
        {
            audioSource.volume = 0;

        }
        else
        {
            audioSource.volume = 1;
        }

    }

   

}
