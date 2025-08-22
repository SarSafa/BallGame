using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float minX = -2.2f;
    [SerializeField] private float maxX = 2.2f;
    [SerializeField] private float FallSpeed;
    [SerializeField] private string ItemName;

    private ItemEffects itemEffects;

    private void Start()
    {
        transform.position = itemSPawner();
        itemEffects = FindObjectOfType<ItemEffects>();
    }

    private void Update()
    {
        transform.Translate((FallSpeed * Time.deltaTime) * Vector2.down);
    }

    private Vector2 itemSPawner()
    {
        float tempPos = Random.Range(minX, maxX);
        return new Vector2(tempPos, 6);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            itemEffects.ApplyItem(ItemName);
            Destroy(gameObject);
        }
    }
}
