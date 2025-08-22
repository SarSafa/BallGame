using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackGOEnable : MonoBehaviour
{
    [SerializeField] private BackgroundSection backgroundSection;

    private void OnEnable()
    {
        backgroundSection.SetFirstBackground();
    }
}
