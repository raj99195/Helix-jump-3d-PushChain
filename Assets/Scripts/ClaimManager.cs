using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using Reown.AppKit.Unity;

public class ClaimManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button claimButton;

    [Header("Contract")]
    [SerializeField] private string dropContractAddress;
    [TextArea(4, 10)][SerializeField] private string dropAbi;

    private BigInteger scoreToClaim;

    private void Start()
    {
        SetScoreToClaim(1200); // test value
        claimButton.onClick.AddListener(OnClaimClicked);
    }

    public void SetScoreToClaim(int score)
    {
        scoreToClaim = new BigInteger(score);
        Debug.Log($"✅ Score to claim set: {scoreToClaim}");
    }

    private async void OnClaimClicked()
    {
        if (scoreToClaim <= 0)
        {
            Debug.LogWarning("⚠️ Score is zero or negative, claim skipped!");
            return;
        }

        claimButton.interactable = false;
        Debug.Log($"⏳ Claiming score: {scoreToClaim}");

        try
        {
            // prepare arguments
            string receiver = AppKit.Account.Address;   // your wallet address
            string currencyAddr = "0x0000000000000000000000000000000000000000"; // native currency (ETH / MATIC)
            BigInteger pricePerToken = BigInteger.Zero; // free claim
            string[] proof = new string[0]; // empty proof

            // allowlistProof tuple: must be object[] with correct order
            object allowlistProof = new object[]
            {
                proof,            // bytes32[] proof
                scoreToClaim,     // quantityLimitPerWallet
                pricePerToken,    // pricePerToken
                currencyAddr      // currency
            };

            byte[] data = new byte[0]; // empty bytes

            object[] args = new object[]
            {
                receiver,          // address _receiver
                scoreToClaim,      // uint256 _quantity
                currencyAddr,      // address _currency
                pricePerToken,     // uint256 _pricePerToken
                allowlistProof,    // AllowlistProof tuple
                data               // bytes _data
            };

            // estimate gas
            BigInteger gas = await AppKit.Evm.EstimateGasAsync(
    dropContractAddress,
    dropAbi,
    "claim",
    arguments: args
);

            string txHash = await AppKit.Evm.WriteContractAsync(
                dropContractAddress,
                dropAbi,
                "claim",
                gas,
                arguments: args
            );


            Debug.Log($"✅ Claim tx submitted: {txHash}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Claim failed: {e.Message}");
        }
        finally
        {
            claimButton.interactable = true;
        }
    }
}
