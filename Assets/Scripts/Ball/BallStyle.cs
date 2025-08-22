using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallStyle : MonoBehaviour
{
    public BallsInformation ballsInformation;

    private void Awake()
    {
        BallApplier("Football");
    }


    public void BallApplier(string ballName)
    {
        Balls ball = ballsInformation.GetBallByName(ballName);
        transform.localScale = ball.BallScaleFitter;
        GetComponent<SpriteRenderer>().sprite = ball.BallSprite;
        GetComponent<CircleCollider2D>().radius = ball.BallColliderRadius;
    }



}
