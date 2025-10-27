using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Numerics;
using System;
using System.Threading.Tasks;
using Reown.AppKit.Unity;

namespace DD.Web3
{
    public class ClaimButtonHandler : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private Button[] claimButtons;
        [SerializeField] private Text scoreText;   // plain number text like "250"

        [Header("Behavior")]
        [SerializeField] private bool hideClaimButtonOnSuccess = true;

        [Header("Contract Call (set in Inspector)")]
        [SerializeField] private string contractAddress;
        [TextArea(4, 12)] [SerializeField] private string contractAbi;
        [SerializeField] private string functionName = "claimAmount";

        [Header("Amount Settings")]
        [Tooltip("If your contract already scales by decimals (like 18), keep this OFF.")]
        [SerializeField] private bool amountIsHumanUnits = false;
        [SerializeField] private int tokenDecimals = 18;

        [Header("Popup")]
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private TextMeshProUGUI popupTxt;

        private int claimAmount;
        private bool isProcessing = false;
       // private const string MatchClaimKey = "Match_Claim_Done";

        private void Start()
        {
            if (popupPanel) popupPanel.SetActive(false);

            foreach (var claimButton in claimButtons)
                claimButton.onClick.AddListener(OnClaimButtonClicked);

            /*if (PlayerPrefs.GetInt(MatchClaimKey, 0) == 1)
                LockClaimUI();*/
        }

        private void OnDestroy()
        {
            foreach (var claimButton in claimButtons)
                claimButton.onClick.RemoveAllListeners();
        }

        public static void ResetClaimState()
        {
           // PlayerPrefs.DeleteKey(MatchClaimKey);
        }

        private void OnClaimButtonClicked()
        {
            if (isProcessing) return;
           // if (PlayerPrefs.GetInt(MatchClaimKey, 0) == 1) return;

            if (scoreText == null)
            {
                Debug.LogWarning("⚠️ Score text reference missing!");
                return;
            }

            string rawScore = scoreText.text.Trim();

            if (!int.TryParse(rawScore, out claimAmount) || claimAmount <= 0)
            {
                Debug.LogWarning($"⚠️ Invalid score format: {rawScore}");
                ShowPopup("Invalid score format!");
                return;
            }

            Debug.Log($"✅ Claim Amount detected: {claimAmount}");
            _ = CallContract();
        }

        private async Task CallContract()
        {
            isProcessing = true;
            SetButtonsInteractable(false);
            ShowPopup("Submitting claim...");

            if (!AppKit.IsInitialized)
            {
                ShowPopup("AppKit not initialized");
                ResetButtons();
                return;
            }
            if (!AppKit.IsAccountConnected)
            {
                ShowPopup("Please connect wallet");
                ResetButtons();
                AppKit.OpenModal();
                return;
            }
            if (string.IsNullOrWhiteSpace(contractAddress) || string.IsNullOrWhiteSpace(contractAbi))
            {
                ShowPopup("Contract not configured");
                ResetButtons();
                return;
            }
            if (claimAmount <= 0)
            {
                ShowPopup("Invalid amount");
                ResetButtons();
                return;
            }

            try
            {
                BigInteger amountArg;

                if (amountIsHumanUnits)
                {
                    var scaled = (decimal)claimAmount * (decimal)Math.Pow(10, tokenDecimals);
                    amountArg = new BigInteger(scaled);
                }
                else
                {
                    amountArg = new BigInteger(claimAmount);
                }

                object[] args = new object[] { amountArg };

                string txHash = await AppKit.Evm.WriteContractAsync(
                    contractAddress,
                    contractAbi,
                    functionName,
                    args
                );

                Debug.Log($"✅ Claim transaction sent: {txHash}");
                ShowPopup("Claim submitted", autoClose: true);
                

               // PlayerPrefs.SetInt(MatchClaimKey, 1);
                PlayerPrefs.Save();
                LockClaimUI();

                claimAmount = 0;
            }
            catch (Exception ex)
            {
                Debug.LogError($"❌ Claim failed: {ex.Message}");
                ShowPopup("Claim failed");
                ResetButtons();
            }

            isProcessing = false;
        }

        private void LockClaimUI()
        {
            foreach (var btn in claimButtons)
            {
                if (btn == null) continue;
                btn.interactable = false;
                var label = btn.GetComponentInChildren<TextMeshProUGUI>();
                if (label) label.text = "Claimed";
                if (hideClaimButtonOnSuccess) btn.gameObject.SetActive(false);
            }
        }

        private void SetButtonsInteractable(bool state)
        {
            foreach (var btn in claimButtons)
                if (btn) btn.interactable = state;
        }

        private void ResetButtons()
        {
            isProcessing = false;
           // if (PlayerPrefs.GetInt(MatchClaimKey, 0) == 0)
                SetButtonsInteractable(true);
        }

        private void ShowPopup(string message, bool autoClose = false)
        {
            if (popupTxt != null && popupPanel != null)
            {
                popupTxt.text = message;
                popupPanel.SetActive(true);
                CancelInvoke(nameof(HidePopup));
                Invoke(nameof(HidePopup), autoClose ? 1.2f : 3f);
            }
        }

        private void HidePopup()
        {
            if (popupPanel != null)
                popupPanel.SetActive(false);
        }
    }
}
