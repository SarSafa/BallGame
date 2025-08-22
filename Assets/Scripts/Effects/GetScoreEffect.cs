using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GetScoreEffect : MonoBehaviour
{
    public int ScoreAmount;

    private void Awake()
    {
        transform.SetParent(GameObject.Find("Canvas").transform);
    }

    private void Start()
    {
        Invoke(nameof(DestroySlef), 1f);
    }

    private void Update()
    {
        GetComponent<TMP_Text>().text = "+ " + ScoreAmount;
    }

    private void DestroySlef()
    {
        Destroy(gameObject);
    }

}
