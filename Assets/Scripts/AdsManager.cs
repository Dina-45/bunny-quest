using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;

// Реклама AdMob. Живёт на префабе Resources/AudioManager (DontDestroyOnLoad).
// ТОЛЬКО тестовые ID Google: настоящие ID для тестов использовать нельзя.
//  - Banner: только в меню (bannerScenes)
//  - Interstitial: только между уровнями и не чаще, чем раз в interstitialMinInterval секунд
//  - Rewarded: награда выдаётся ТОЛЬКО в колбэке награды, а не при закрытии рекламы
public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    [Header("Rules (data, not code)")]
    public float interstitialMinInterval = 180f;          // 3 минуты
    public int rewardedHeal = 1;                          // бонус за просмотр: +1 жизнь
    public string[] bannerScenes = { "MainMenu", "Win" }; // баннер только в меню

    // Google test ad unit IDs — https://developers.google.com/admob/unity/test-ads
#if UNITY_IOS
    const string BannerId       = "ca-app-pub-3940256099942544/2934735716";
    const string InterstitialId = "ca-app-pub-3940256099942544/4411468910";
    const string RewardedId     = "ca-app-pub-3940256099942544/1712485313";
#else
    const string BannerId       = "ca-app-pub-3940256099942544/6300978111";
    const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId     = "ca-app-pub-3940256099942544/5224354917";
#endif

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;
    float lastInterstitialTime;
    bool initialized;

    public static bool RewardedReady =>
        Instance != null && Instance.rewarded != null && Instance.rewarded.CanShowAd();

    void Awake()
    {
        Instance = this;
        lastInterstitialTime = Time.realtimeSinceStartup;   // первая межстраничная не раньше чем через 3 мин игры
    }

    void Start()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;    // колбэки в главном потоке Unity
        MobileAds.Initialize(_ =>
        {
            initialized = true;
            LoadInterstitial();
            LoadRewarded();
            UpdateBanner(SceneManager.GetActiveScene().name);
        });
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (initialized) UpdateBanner(scene.name);
    }

    // ---------- Banner: только в меню ----------
    void UpdateBanner(string sceneName)
    {
        bool want = Array.IndexOf(bannerScenes, sceneName) >= 0;
        if (want && banner == null)
        {
            banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
            banner.LoadAd(new AdRequest());
        }
        else if (!want && banner != null)
        {
            banner.Destroy();
            banner = null;
        }
    }

    // ---------- Interstitial: между уровнями, минимум 3 минуты ----------
    void LoadInterstitial()
    {
        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null) { Debug.LogWarning("Interstitial not loaded: " + error); return; }
            interstitial = ad;
        });
    }

    // Вызывается при переходе на следующий уровень. then — загрузка сцены (всегда вызывается один раз).
    public static void ShowInterstitialBetweenLevels(Action then)
    {
        AdsManager a = Instance;
        bool tooSoon = a == null || Time.realtimeSinceStartup - a.lastInterstitialTime < a.interstitialMinInterval;
        if (tooSoon || a.interstitial == null || !a.interstitial.CanShowAd())
        {
            then?.Invoke();
            return;
        }

        a.lastInterstitialTime = Time.realtimeSinceStartup;
        InterstitialAd ad = a.interstitial;
        a.interstitial = null;
        bool done = false;
        Action finish = () =>
        {
            if (done) return;
            done = true;
            ad.Destroy();
            a.LoadInterstitial();
            then?.Invoke();
        };
        ad.OnAdFullScreenContentClosed += () => finish();
        ad.OnAdFullScreenContentFailed += _ => finish();
        ad.Show();
    }

    // ---------- Rewarded: бонус только в колбэке награды ----------
    void LoadRewarded()
    {
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null) { Debug.LogWarning("Rewarded not loaded: " + error); return; }
            rewarded = ad;
        });
    }

    public static void ShowRewarded(Action onReward)
    {
        AdsManager a = Instance;
        if (!RewardedReady) return;

        RewardedAd ad = a.rewarded;
        a.rewarded = null;
        ad.OnAdFullScreenContentClosed += () => { ad.Destroy(); a.LoadRewarded(); };   // закрытие — БЕЗ награды
        ad.OnAdFullScreenContentFailed += _ => { ad.Destroy(); a.LoadRewarded(); };
        ad.Show(reward => onReward?.Invoke());   // награда — только здесь
    }
}
