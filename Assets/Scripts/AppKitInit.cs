using Reown.AppKit.Unity;
using Reown.AppKit.Unity.Model;
using Reown.Core.Common.Logging;
using Skibitsky.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityLogger = Reown.Sign.Unity.UnityLogger;

namespace Sample
{
    public class AppKitInit : MonoBehaviour
    {
        [SerializeField] private SceneReference _menuScene;

        private async void Start()
        {
            // Set up Reown logger
            ReownLogger.Instance = new UnityLogger();

           

            // 🌐 Push Testnet Donut
            var pushTestnetDonut = new Chain(
                ChainConstants.Namespaces.Evm,
                chainReference: "42101",
                name: "Push Testnet Donut",
                nativeCurrency: new Currency("Push Coin", "PC", 18),
                blockExplorer: new BlockExplorer("Push Explorer", "https://donut.push.network"),
                rpcUrl: "https://evm.rpc-testnet-donut-node1.push.org",
                isTestnet: true,
                imageUrl: "https://push.org/favicon.ico"
            );

            // ⚙️ AppKit Configuration
            var appKitConfig = new AppKitConfig
            {
                projectId = "0ea4f8b558928f4d34be87e231f906d8",
                metadata = new Metadata(
                    "AppKit Unity",
                    "AppKit Unity Sample",
                    "https://reown.com",
                    "https://raw.githubusercontent.com/reown-com/reown-dotnet/main/media/appkit-icon.png",
                    new RedirectData { Native = "appkit-sample-unity://" }
                ),
                customWallets = GetCustomWallets(),
                connectViewWalletsCountMobile = 5,
                supportedChains = new[]
                {
                   
                    pushTestnetDonut
                },
                socials = new[]
                {
                    SocialLogin.Google,
                    SocialLogin.X,
                }
            };

            Debug.Log("[AppKit Init] Initializing AppKit...");

            await AppKit.InitializeAsync(appKitConfig);

            Debug.Log("[AppKit Init] AppKit initialized. Loading menu scene...");
            SceneManager.LoadScene(_menuScene);
        }

        private Wallet[] GetCustomWallets()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return new[]
            {
                new Wallet { Name = "Swift Wallet", ImageUrl = "https://github.com/reown-com/reown-dotnet/blob/develop/media/wallet-swift.png?raw=true", MobileLink = "walletapp://" },
                new Wallet { Name = "React Native Wallet", ImageUrl = "https://github.com/reown-com/reown-dotnet/blob/develop/media/wallet-rn.png?raw=true", MobileLink = "rn-web3wallet://" },
                new Wallet { Name = "Flutter Wallet Prod", ImageUrl = "https://github.com/reown-com/reown-dotnet/blob/develop/media/wallet-flutter.png?raw=true", MobileLink = "wcflutterwallet://" }
            };
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
            return new[]
            {
                new Wallet { Name = "Kotlin Wallet", ImageUrl = "https://github.com/reown-com/reown-dotnet/blob/develop/media/wallet-kotlin.png?raw=true", MobileLink = "kotlin-web3wallet://" },
                new Wallet ( Name = "React Native Wallet", ImageUrl = "https://github.com/reown-com/reown-dotnet/blob/develop/media/wallet-rn.png?raw=true", MobileLink = "rn-web3wallet://" },
                new Wallet { Name = "Flutter Wallet Prod", ImageUrl = "https://github.com/reown-com/reown-dotnet/blob/develop/media/wallet-flutter.png?raw=true", MobileLink = "wcflutterwallet://" }
            };
#endif
            return null;
        }
    }
}
