using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using Reown.AppKit.Unity;

public class PurchaseManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button purchaseButton;

    [Header("Contract")]
    [SerializeField] private string tokenContractAddress;
    [TextArea(4, 10)][SerializeField] private string tokenAbi;

    [Header("Settings")]
    [SerializeField] private string recipientAddress; // jisko bhejna hai
    [SerializeField] private int purchaseAmount = 1;  // kitne tokens purchase karne hain

    private void Start()
    {
        // Player ka wallet address automatically set karo
        recipientAddress = AppKit.Account.Address;
        Debug.Log($"✅ Recipient address set to player wallet: {recipientAddress}");

        purchaseButton.onClick.AddListener(OnPurchaseClicked);
    }


    private async void OnPurchaseClicked()
    {
        if (purchaseAmount <= 0)
        {
            Debug.LogWarning("⚠️ Purchase amount is zero or negative, skipping!");
            return;
        }

        purchaseButton.interactable = false;
        Debug.Log($"⏳ Purchasing tokens: {purchaseAmount}");

        try
        {
            BigInteger amount = new BigInteger(purchaseAmount);

            // ERC20 transfer function: transfer(address _to, uint256 _value)
            object[] args = new object[]
            {
                recipientAddress, // address _to
                amount            // uint256 _value
            };

            // estimate gas
            BigInteger gas = await AppKit.Evm.EstimateGasAsync(
                tokenContractAddress,
                tokenAbi,
                "transfer",
                arguments: args
            );

            Debug.Log($"🔧 Estimated gas: {gas}");

            // send transaction
            string txHash = await AppKit.Evm.WriteContractAsync(
                tokenContractAddress,
                tokenAbi,
                "transfer",
                gas,
                arguments: args
            );

            Debug.Log($"✅ Purchase tx submitted: {txHash}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Purchase failed: {e.Message}");
        }
        finally
        {
            purchaseButton.interactable = true;
        }
    }
}
