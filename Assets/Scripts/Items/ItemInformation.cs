using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemsInformation")]
public class ItemsInformation : ScriptableObject
{
    [Header("GravityIncreaser")]
    public float GravityIncreasAmount;
    public float GravityIncreasDuration;
    public int ScoreAmountOfGravityIncreaser;

    [Header("ScoreGainIncreaser")]
    public int NewScoreGainAmount;
    public int SGIDuration;
}

