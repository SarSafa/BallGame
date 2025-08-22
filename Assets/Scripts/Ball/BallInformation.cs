using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BallInformation")]
public class BallsInformation : ScriptableObject
{
    public List<Balls> balls = new List<Balls>();

    public Balls GetBallByName(string ballName)
    {
        return balls.Find(item => item.Ballname == ballName);
    }
}


[System.Serializable]
public class Balls
{
    public int BallId;
    public string Ballname;
    public bool IsSelectedBall;
    public bool IsBought;
    public Sprite BallSprite;
    public Vector3 BallScaleFitter;
    public float BallColliderRadius;
    public int BallPrice;
}
