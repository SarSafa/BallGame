//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;

//public class ShopManager : MonoBehaviour
//{
//    [Header("Config")]
//    [SerializeField] private PurchaseManager purchaseManager;
//    [SerializeField] private Button Product500Coin, Product1000Coin, Product2000Coin, Product5000Coin;
//    [SerializeField] private TMP_Text StatusTxt;
//    [SerializeField] private MenuManager menuManager;

//    private bool _IsIntialized;

//    private void Start()
//    {
//        ActivePurchaseButton(false);
//    }

//    private void OnEnable()
//    {
//        StatusTxt.text = "Trying to connect to bazar";
//        InitShopPanel();
//    }

//    public async void InitShopPanel()
//    {
//        var IsSuccess = await purchaseManager.init();

//        if (!IsSuccess)
//        {
//            StatusTxt.text = "Can`t connect to bazar!";
//            return;
//        }

//        StatusTxt.text = "Connected to bazar";

//        _IsIntialized = true;
//        ActivePurchaseButton(true);
//    }

//    public async void PurchaseButtonClick(string productId)
//    {
//        StatusTxt.text = "Buying item from shop";
//        var result = await purchaseManager.Purchase(productId);

//        ConsumeItem(result.data.purchaseToken);
//    }

//    public async void ConsumeItem(string purchaseToken)
//    {
//        StatusTxt.text = "Getting the item";
//        var result = await purchaseManager.Consume(purchaseToken);

//        menuManager.RefreshMenuValues();
//    }

//    private void ActivePurchaseButton(bool active)
//    {
//        Product500Coin.interactable = active;
//        Product5000Coin.interactable = active;
//        Product2000Coin.interactable = active;
//        Product1000Coin.interactable = active;
//    }
//}
