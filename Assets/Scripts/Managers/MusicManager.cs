using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private AudioClip MusicClip;

    private AudioSource audioSource;

    public static MusicManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }


        audioSource = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }




}
