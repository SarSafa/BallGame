//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using TapsellPlusSDK;
//using TMPro;
//public class AdsManager : MonoBehaviour
//{
//    [Header("Config")]
//    [SerializeField] private string TAPSELLPLUS_KEY;
//    [SerializeField] private string ZONE_ID;
//    [SerializeField] private string _responseId;
//    [SerializeField] private TMP_Text StatusTxt;
//    [SerializeField] private MenuManager menuManager;

//    private void Start()
//    {
//        TapsellPlus.Initialize(TAPSELLPLUS_KEY,
//            adNetworkName => Debug.Log(adNetworkName + " Initialized Successfully."),
//            error => Debug.Log(error.ToString()));
//    }

//    public void Request()
//    {
//        TapsellPlus.RequestRewardedVideoAd(ZONE_ID,

//                  tapsellPlusAdModel => {
//                      StatusTxt.text = "Requesting for ads...";
//                      Debug.Log("on response " + tapsellPlusAdModel.responseId);
//                      _responseId = tapsellPlusAdModel.responseId;
//                      Show();
//                  },
//                  error => {
//                      Debug.Log("Error " + error.message);
//                  }
//              );
//    }
//    public void Show()
//    {
//        TapsellPlus.ShowRewardedVideoAd(_responseId,

//                  tapsellPlusAdModel => {
//                      Debug.Log("onOpenAd " + tapsellPlusAdModel.zoneId);
//                      StatusTxt.text = "Shoing ads";
//                  },
//                  tapsellPlusAdModel => {
//                      Debug.Log("onReward " + tapsellPlusAdModel.zoneId);
//                      StatusTxt.text = "You got 50 Coins";
//                      menuManager.GetRewardOnAds();
//                  },
//                  tapsellPlusAdModel => {
//                      Debug.Log("onCloseAd " + tapsellPlusAdModel.zoneId);
//                      StatusTxt.text = "Wach full ads to get reward";
//                  },
//                  error => {
//                      Debug.Log("onError " + error.errorMessage);
//                      StatusTxt.text = "Error on showing the ads...";

//                  }
//              );
//    }


//}
