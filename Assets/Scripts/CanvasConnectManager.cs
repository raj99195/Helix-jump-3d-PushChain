using UnityEngine;
using UnityEngine.SceneManagement;
using Reown.AppKit.Unity;

public class CanvasConnectManager : MonoBehaviour
{
    private void Start()
    {
        if (!AppKit.IsInitialized)
        {
            Debug.LogWarning("⚠️ AppKit not initialized!");
            return;
        }

        // Sirf yaha register karo:
        AppKit.AccountConnected += (_, e) =>
        {
            Debug.Log("✅ Wallet connected, loading scene...");
            SceneManager.LoadScene("Splash"); // apna scene name yahi do
        };
    }

    public void ConnectWallet()
    {
        AppKit.OpenModal();
    }
}
