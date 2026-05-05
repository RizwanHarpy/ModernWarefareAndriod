using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Purchasing;
//using SolarEngineHelper;
//using SolarEngine;

public class InApp_Manager : MonoBehaviour, IStoreListener
{

    public static InApp_Manager instance_;

    public static event EventHandler consumable_events;
    private static IStoreController m_StoreController;
    private static IExtensionProvider m_StoreExtensionProvider;
    public static bool check_Unlockall = false;
    //public static string removeads = "removeadsHorse";

    // Mine testing.

    public static string removeads = "fpsremoveads";
    public static string unlockall = "fpsunlockall";
    public static string vipmemebership = "fpsmembership";
    public static string gems50 = "fpsgems50";
    public static string gems200 = "fpsgems200";
    public static string gems300 = "fpsgems300";
    public static string coins500 = "fpscoins500";
    public static string coins1000 = "fpscoins1000";
    public static string coins1500 = "fpscoins1500";
    public static string coins2000 = "fpscoins2000";
    public static string coins2500 = "fpscoins2500";
    public static string coins3000 = "fpscoins3000";
    public static string megabundle = "fpsmegabundle";


    private static string kProductNameAppleSubscription = "com.unity3d.subscription.new";
    private static string kProductNameGooglePlaySubscription = "com.unity3d.subscription.original";

    void Awake()
    {
        instance_ = this;
        DontDestroyOnLoad(instance_);


    }
    void Start()
    {
        if (m_StoreController == null)
        {

            InitializePurchasing();
        }
        else
        {
        }
    }
    public void InitializePurchasing()
    {
        if (IsInitialized())
        {

            // ... we are done here.
            return;
        }


        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        // mine testing
        builder.AddProduct(removeads, ProductType.NonConsumable);
        builder.AddProduct(unlockall, ProductType.NonConsumable);
        builder.AddProduct(vipmemebership, ProductType.NonConsumable);
        //builder.AddProduct(vip, ProductType.Subscription);

        builder.AddProduct(gems50, ProductType.Consumable);
        builder.AddProduct(gems200, ProductType.Consumable);
        builder.AddProduct(gems300, ProductType.Consumable);
        builder.AddProduct(coins500, ProductType.Consumable);
        builder.AddProduct(coins1000, ProductType.Consumable);
        builder.AddProduct(coins1500, ProductType.Consumable);
        builder.AddProduct(coins2000, ProductType.Consumable);
        builder.AddProduct(coins2500, ProductType.Consumable);
        builder.AddProduct(coins3000, ProductType.Consumable);
        builder.AddProduct(megabundle, ProductType.Consumable);

        UnityPurchasing.Initialize(this, builder);

    }
    public bool IsInitialized()
    {
        //print ("wwwwwwwwwwww");
        return m_StoreController != null && m_StoreExtensionProvider != null;
    }

    public void Buy_Products(string productname)
    {

        if (IsInitialized())
        {
            print("IsInitialized*****************");

            if (!CheckProductID_Status(productname))
            {
                BuyProductID(productname);

            }
        }
    }


    public bool CheckProductID_Status(string productId)
    {
        Product product = m_StoreController.products.WithID(productId);
        if (product != null && product.hasReceipt)
        {

            return true;
        }
        else
        {
            return false;
        }
    }

    void BuyProductID(string productId)
    {
        if (IsInitialized())
        {
            Product product = m_StoreController.products.WithID(productId);
            if (product != null && product.availableToPurchase)
            {
                Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
                m_StoreController.InitiatePurchase(product);

            }
            else
            {
                Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
            }
        }

        else
        {
            Debug.Log("BuyProductID FAIL. Not initialized.");
        }
    }


    int currentCoins;
    int currentkits;
    public void RestorePurchases()
    {

        if (!IsInitialized())
        {
            Debug.Log("RestorePurchases FAIL. Not initialized.");
            return;
        }


        if (Application.platform == RuntimePlatform.IPhonePlayer ||
            Application.platform == RuntimePlatform.OSXPlayer)
        {

            Debug.Log("RestorePurchases started ...");


            var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();

            apple.RestoreTransactions((result, error) =>
            {

                Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
            });
        }

        else
        {

            Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
        }
    }


    //  
    // --- IStoreListener
    //

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        m_StoreController = controller;

        m_StoreExtensionProvider = extensions;
        if (IsInitialized())
        {

        }
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {

        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
    }


    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {

        if (String.Equals(args.purchasedProduct.definition.id, removeads, StringComparison.Ordinal))// This Unlocks Everything in the Game
        {
            PlayerPrefs.SetInt("removeads", 1);
            SceneManager.LoadScene(0);

        }
        else if (String.Equals(args.purchasedProduct.definition.id, unlockall, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("unlockallbought", 1);
            PlayerPrefs.Save();
            MainMenuManager.instance.UnlockAllGuns();
            MainMenuManager.instance.UpdateGunSelectionUI();
            SceneManager.LoadScene(0);
        }
        else if (String.Equals(args.purchasedProduct.definition.id, vipmemebership, StringComparison.Ordinal))
        {

            PlayerPrefs.SetInt("removeads", 1);
            PlayerPrefs.SetInt("vipmemebershipboughts", 1);
            PlayerPrefs.Save();
            MainMenuManager.instance.UnlockAllGuns();
            MainMenuManager.instance.UpdateGunSelectionUI();
            MainMenuManager.instance.GiveCOinsinapp(7000);
            MainMenuManager.instance.GiveGemsinapp(700);
            SceneManager.LoadScene(0);
        }


        else if (string.Equals(args.purchasedProduct.definition.id, gems50, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveGemsinapp(50);
            Debug.Log("Purchased 50 gems!");
        }
        else if (string.Equals(args.purchasedProduct.definition.id, gems200, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveGemsinapp(200);
            Debug.Log("Purchased 200 gems!");
        }
        else if (string.Equals(args.purchasedProduct.definition.id, gems300, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveGemsinapp(300);
            Debug.Log("Purchased 300 gems!");
        }
        else if (string.Equals(args.purchasedProduct.definition.id, coins500, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveCOinsinapp(500);
            Debug.Log("Purchased 1000 coins!");
        }
        else if (string.Equals(args.purchasedProduct.definition.id, coins1000, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveCOinsinapp(1000);
            Debug.Log("Purchased 1000 coins!");
        }
        else if (string.Equals(args.purchasedProduct.definition.id, coins1500, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveCOinsinapp(1500);
            Debug.Log("Purchased 1000 coins!");
        }

        else if (string.Equals(args.purchasedProduct.definition.id, coins2000, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveCOinsinapp(2000);

            Debug.Log("Purchased 2000 coins!");
        }
        else if (string.Equals(args.purchasedProduct.definition.id, coins2500, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveCOinsinapp(2500);

            Debug.Log("Purchased 2000 coins!");
        }
        else if (string.Equals(args.purchasedProduct.definition.id, coins3000, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveCOinsinapp(3000);

            Debug.Log("Purchased 3000 coins!");
        }
        else if (string.Equals(args.purchasedProduct.definition.id, megabundle, StringComparison.Ordinal))
        {
            MainMenuManager.instance.GiveCOinsinapp(5000);
            MainMenuManager.instance.GiveGemsinapp(500);
            Debug.Log("Purchased 5000 coins & 500 Gems");
        }

        else
        {
            Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));
        }


        return PurchaseProcessingResult.Complete;
    }


    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {


    }


    public void give_CosumeEvent()
    {
        if (consumable_events != null)
            consumable_events(null, null);
    }

    public void removeall_ConsumeEvent()
    {
        consumable_events = null;
    }
    void IStoreListener.OnInitializeFailed(InitializationFailureReason error, string message)
    {
        throw new NotImplementedException();
    }

}

