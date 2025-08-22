using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "GameInformation")]
public class GameInformation : ScriptableObject
{
    public int Gold;
    public int Hearts;
    public int BestScore;

    public int ScoreGain;
    public float BallGravitysclae;
}
