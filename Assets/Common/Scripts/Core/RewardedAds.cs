using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

// RewardedAds: short "watch a video" ads (Google AdMob) that give the player a free hint.
// An ad only ever plays when the player taps the button that offers it; nothing pops up by itself.
//
// This game is for children, so every ad request is marked as being for a child and asks only for
// G-rated ads (suitable for all ages). Google then shows no personalised ads and collects less data.
//
// The ad is loaded in the background as soon as the game starts, so it is ready when the player asks.
// With no internet, or when Google has no ad to give, IsReady stays false and the game simply doesn't
// offer the video (the normal "costs 1 star" help is still there).
public class RewardedAds : MonoBehaviour
{
    // The game's real rewarded ad unit ("Rewarded_FreeSparkle" on the AdMob website).
    // (The app's AdMob App ID is in Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset.)
    // iOS uses Google's test unit until the game has an iOS app in AdMob.
    // The test .apk (Tools > Junior Detective > Build Test APK, given to testers) is built with TEST_ADS: it always
    // uses Google's sample rewarded unit, which always has a video ready, is marked "Test Ad", and is safe to tap.
    // Only the store build (Build Store AAB) uses the real unit.
#if UNITY_ANDROID && TEST_ADS
    const string AdUnitId = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_ANDROID
    const string AdUnitId = "ca-app-pub-6205686888994759/4777225394";
#elif UNITY_IOS
    const string AdUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
    const string AdUnitId = "unused";
#endif

    // Phones that always get TEST ads, even with the real ad unit, so the developer can tap them safely
    // (tapping your own real ads can get the AdMob account suspended). Add a phone's ID from its log:
    // look for "Use RequestConfiguration.Builder().setTestDeviceIds(...)" in adb logcat.
    static readonly System.Collections.Generic.List<string> TestDeviceIds = new System.Collections.Generic.List<string>
    {
        "3D1AF44BB5D27883D812EE6C046A4AC5", // developer's Pixel 7a
    };

    // How long to wait before trying again after an ad failed to load (seconds)
    const float RetryDelay = 30f;

    public static RewardedAds Instance { get; private set; }

    // True when a video is loaded and can be shown right now
    public static bool IsReady => Instance != null && Instance.ad != null && Instance.ad.CanShowAd();

    RewardedAd ad;          // the loaded video (null while none is ready)
    bool initialized;       // the ads SDK has started
    bool loading;           // a video is being loaded now
    float retryAt;          // when to try loading again after a failure (unscaled time)
    bool rewardEarned;      // the player watched long enough to earn the reward
    Action pendingReward;   // what to give the player when the video closes
    Action<bool> pendingNoReward; // what to do if it wasn't watched to the end (true = the video could not play at all)

    // Made automatically when the game starts, and kept for the whole game
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (Instance != null) return;
        GameObject holder = new GameObject("Rewarded Ads");
        DontDestroyOnLoad(holder);
        Instance = holder.AddComponent<RewardedAds>();
    }

    void Start()
    {
        // A children's game: child-directed treatment and only G-rated ads, for every request
        MobileAds.SetRequestConfiguration(new RequestConfiguration
        {
            AgeRestrictedTreatment = GoogleMobileAds.Api.AgeRestrictedTreatment.Child,
            MaxAdContentRating = MaxAdContentRating.G,
            TestDeviceIds = TestDeviceIds,
        });

        MobileAds.Initialize(status => OnMainThread(() =>
        {
            initialized = true;
            LoadAd();
        }));
    }

    // Keep a video loaded: load one when there is none (waiting a little after a failure)
    void Update()
    {
        if (initialized && ad == null && !loading && Time.unscaledTime >= retryAt) LoadAd();
    }

    void LoadAd()
    {
        if (loading || ad != null) return;
        loading = true;
        RewardedAd.Load(AdUnitId, new AdRequest(), (RewardedAd loaded, LoadAdError error) => OnMainThread(() =>
        {
            loading = false;
            if (error != null || loaded == null)
            {
                retryAt = Time.unscaledTime + RetryDelay; // no internet or no ad: try again later
                return;
            }
            ad = loaded;
            ad.OnAdFullScreenContentClosed += () => OnMainThread(() => OnVideoClosed(false));
            ad.OnAdFullScreenContentFailed += failure => OnMainThread(() => OnVideoClosed(true));
        }));
    }

    // Ad events can arrive on another thread: run their work on Unity's main thread, where it can change the game
    static void OnMainThread(Action work) => MobileAdsEventExecutor.ExecuteInUpdate(work);

    // Play the video. onReward runs only if the player watched it to the end (after the video closes).
    // onNoReward runs if it was closed early (false) or could not play (true).
    // Returns false if no video is ready.
    public static bool Show(Action onReward, Action<bool> onNoReward = null)
    {
        if (!IsReady) return false;
        Instance.rewardEarned = false;
        Instance.pendingReward = onReward;
        Instance.pendingNoReward = onNoReward;
        Instance.ad.Show(reward => OnMainThread(() => Instance.rewardEarned = true));
        return true;
    }

    // The video closed (or could not play): give the reward if it was earned, then load the next video
    void OnVideoClosed(bool couldNotPlay)
    {
        Action reward = rewardEarned ? pendingReward : null;
        Action<bool> noReward = rewardEarned ? null : pendingNoReward;
        pendingReward = null;
        pendingNoReward = null;
        rewardEarned = false;
        if (ad != null) { ad.Destroy(); ad = null; }
        reward?.Invoke();
        noReward?.Invoke(couldNotPlay);
        retryAt = 0f; // the next video starts loading straight away (in Update)
    }

    void OnDestroy()
    {
        if (ad != null) ad.Destroy();
        if (Instance == this) Instance = null;
    }
}
