
using System;
using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using Codice.Client.Common;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    private const string BannerID =
        "ca-app-pub-3940256099942544/6300978111";

    private const string InterstitialID =
        "ca-app-pub-3940256099942544/1033173712";

    private const string RewardedID =
        "ca-app-pub-3940256099942544/5224354917";

    private BannerView banner;
    private InterstitialAd interstitial;
    private RewardedAd rewarded;

    private bool initialized;
    private bool interstitialLoading;
    private bool rewardedLoading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        MobileAds.Initialize(status =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (this == null) return;

                if (status == null)
                {
                    Debug.LogError("AdMob başlatılamadı.");
                    return;
                }

                initialized = true;
                Debug.Log("AdMob hazır.");

                LoadInterstitial();
                LoadRewarded();
                LoadBanner();
            });
        });
    }

    // BANNER
    public void LoadBanner()
    {
        if (!initialized) return;

        DestroyBanner();

        banner = new BannerView(
            BannerID,
            AdSize.Banner,
            AdPosition.Bottom
        );

        banner.OnBannerAdLoadFailed += error =>
        {
            Debug.LogWarning("Banner: " + error);
        };

        banner.LoadAd(new AdRequest());
    }

    public void ShowBanner()
    {
        if (banner != null)
            banner.Show();
        else
            LoadBanner();
    }

    public void HideBanner()
    {
        banner?.Hide();
    }

    public void DestroyBanner()
    {
        banner?.Destroy();
        banner = null;
    }

    // INTERSTITIAL
    public void LoadInterstitial()
    {
        if (!initialized || interstitialLoading) return;

        interstitialLoading = true;
        DestroyInterstitial();

        InterstitialAd.Load(
            InterstitialID,
            new AdRequest(),
            (ad, error) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    if (this == null)
                    {
                        ad?.Destroy();
                        return;
                    }

                    interstitialLoading = false;

                    if (error != null || ad == null)
                    {
                        Debug.LogWarning(
                            "Interstitial: " + error
                        );
                        return;
                    }

                    interstitial = ad;

                    interstitial.OnAdFullScreenContentClosed +=
                        ReloadInterstitial;

                    interstitial.OnAdFullScreenContentFailed +=
                        error =>
                        {
                            Debug.LogWarning(error);
                            ReloadInterstitial();
                        };

                    Debug.Log("Interstitial hazır.");
                });
            }
        );
    }

    private void ReloadInterstitial()
    {
        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            if (this != null)
                LoadInterstitial();
        });
    }

    public bool IsInterstitialReady()
    {
        return interstitial != null &&
               interstitial.CanShowAd();
    }

    public void ShowInterstitial()
    {
        if (IsInterstitialReady())
            interstitial.Show();
        else
            Debug.Log("Interstitial hazır değil.");
    }

    private void DestroyInterstitial()
    {
        interstitial?.Destroy();
        interstitial = null;
    }

    // REWARDED
    public void LoadRewarded()
    {
        if (!initialized || rewardedLoading) return;

        rewardedLoading = true;
        DestroyRewarded();

        RewardedAd.Load(
            RewardedID,
            new AdRequest(),
            (ad, error) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    if (this == null)
                    {
                        ad?.Destroy();
                        return;
                    }

                    rewardedLoading = false;

                    if (error != null || ad == null)
                    {
                        Debug.LogWarning(
                            "Rewarded: " + error
                        );
                        return;
                    }

                    rewarded = ad;

                    rewarded.OnAdFullScreenContentClosed +=
                        ReloadRewarded;

                    rewarded.OnAdFullScreenContentFailed +=
                        error =>
                        {
                            Debug.LogWarning(error);
                            ReloadRewarded();
                        };

                    Debug.Log("Rewarded hazır.");
                });
            }
        );
    }

    private void ReloadRewarded()
    {
        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            if (this != null)
                LoadRewarded();
        });
    }

    public bool IsRewardedReady()
    {
        return rewarded != null &&
               rewarded.CanShowAd();
    }

    public void ShowRewarded(Action onReward)
    {
        if (!IsRewardedReady())
        {
            Debug.Log("Rewarded hazır değil.");
            return;
        }

        rewarded.Show(reward =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (this == null) return;

                GameManager.Instance.ChechGold(-10);

                onReward?.Invoke();
            });
        });
    }

    private void DestroyRewarded()
    {
        rewarded?.Destroy();
        rewarded = null;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        DestroyBanner();
        DestroyInterstitial();
        DestroyRewarded();

        Instance = null;
    }
}
