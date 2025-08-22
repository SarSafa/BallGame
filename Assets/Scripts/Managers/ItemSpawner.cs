using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private GameObject[] ItemsPrefab;
    [SerializeField] private float SpawnTime;

    private float timer;

    private void Start()
    {
        timer = SpawnTime;
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SapwnItem();
            timer = SpawnTime;
        }
    }

    public void SapwnItem()
    {
        GameObject item = Instantiate(ItemsPrefab[Random.Range(0, ItemsPrefab.Length)]);
        Destroy(item, 5f);
    }

}
