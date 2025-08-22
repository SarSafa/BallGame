using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MyketPlugin;


[System.Serializable]
public class Products
{
    public string id;
    public PruductType Type;
    public enum PruductType
    {
        Consumable,
        nonConsumable
    }
}

public class MayketPurchaseManager : MonoBehaviour
{
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private GameObject buyErrorPanel;

    public string raskey;
    public Products[] products;
    private int SelectedIndex;

    private void Awake()
    {
        MyketIAB.init(raskey);
    }

    public void payment(int index)
    {
        SelectedIndex = index;
        Products pro = products[index];

        if (pro.Type == Products.PruductType.Consumable)
        {
            MyketIAB.purchaseProduct(pro.id);
            MyketIAB.consumeProduct(pro.id);
        }
        else
        {
            MyketIAB.purchaseProduct(pro.id);
        }
    }

    public void SuccessPay(MyketPurchase product)
    {
        switch (SelectedIndex)
        {
            case 0:
                resourceManager.BuyCoin(500);
                break;
            case 1:
                resourceManager.BuyCoin(1500);
                break;
            case 2:
                resourceManager.BuyCoin(3000);
                break;
            case 3:
                resourceManager.BuyCoin(5000);
                break;
            case 4:
                resourceManager.BuyCoin(200);
                break;
        }
    }

    public void FailedPay()
    {
        buyErrorPanel.SetActive(true);
    }
}
