//using Bazaar.Poolakey;
//using Bazaar.Data;
//using UnityEngine;
//using System.Threading.Tasks;

//public class PurchaseManager : MonoBehaviour
//{
//    [SerializeField] private string AppKey;
//    private Payment _payment;


//    public async Task<bool> init()
//    {
//        SecurityCheck securityCheck = SecurityCheck.Enable(AppKey);
//        PaymentConfiguration paymentConfiguration = new PaymentConfiguration(securityCheck);
//        _payment = new Payment(paymentConfiguration);
//        var result = await _payment.Connect();

//        return result.status == Status.Success;
//    }

//    public async Task<Result<Bazaar.Poolakey.Data.PurchaseInfo>> Purchase(string priductId)
//    {
//        var result = await _payment.Purchase(priductId);

//        return result;
//    }

//    public async Task<Result<bool>> Consume(string purchaseToken)
//    {
//        var result = await _payment.Consume(purchaseToken);

//        return result;
//    }

//    void OnApplicationQuit()
//    {
//        _payment.Disconnect();
//    }

//}
