using System;
using GoogleMobileAds.Api;
using TMPro;
using UnityEngine;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance {get; private set;}
    private const string BannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
    private const string RewardedAdUnitId = "ca-app-pub-3872675585568708/1214335627";

    private BannerView _banner;
    private bool _bannerLoaded;
    private RewardedAd _rewarded;
    private Action<bool> _rewardedCallback;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (Application.isEditor)
        {
            // Debug.Log($"ADS MANAGER: could not show ads in editor");
            return;
        }

        MobileAds.Initialize(callback =>
        {
            CreateBanner();
            LoadRewarded();
        });
    }

    private void OnEnable()
    {
        EventBus.Subscribe<OnGameStateChanged>(OnGameStateChanged);       
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<OnGameStateChanged>(OnGameStateChanged);
    }

    private void OnDestroy()
    {
        if(_banner != null)
        {
            _banner.Destroy();
            _banner = null;
        }       
    }

    private void OnGameStateChanged(OnGameStateChanged e)
    {
        if(GameManager.Instance == null) return;

        if (ShouldShowAdBanner(GameManager.Instance.CurrentState))
        {
            ShowBanner();
        }
        else
        {
            HideBanner();
        }
    }


    private bool ShouldShowAdBanner(GameState gameState)
    {
        switch (gameState)
        {
            case GameState.MainMenu:
            case GameState.Playing:   
            case GameState.LevelComplete:
            case GameState.LevelFail:
            case GameState.LevelPreComplete:
                return true;
            case GameState.Paused:
            default:
                return false;

        }
    }


    //----------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// TOGGLE ADD BANNER 
    /// </summary>
    private void ShowBanner()
    {
        if(_banner != null && _bannerLoaded)
        {
            _banner.Show();
        }
    }
    public void HideBanner()
    {
        if(_banner != null && _bannerLoaded)
        {
            _banner.Hide();
        }
    }
    //----------------------------------------------------------------------------------------------------------------------



    private void ApplyBannerVisibility()
    {
        if(GameManager.Instance == null)
        {
            return;
        }

        if (ShouldShowAdBanner(GameManager.Instance.CurrentState))
        {
            _banner.Show();
        }
        else
        {
            _banner.Hide();
        }
    }

    //----------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// ---- CREATE BANNER AREA ----
    /// ON BANNER LOAD -> TOGGLE BANNER VISIBILITY
    /// ON BANNER LAOD FAIL -> IGNORE
    /// BANNER.LOAD -> FETCH AD REQUEST
    /// </summary>
    private void CreateBanner()
    {
        if(_banner != null)
        {
            return;
        }
        AdSize adaptiveSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
        _banner = new BannerView(BannerAdUnitId, adaptiveSize, AdPosition.Bottom);              // AT BOTTOM
        _banner.OnBannerAdLoaded += () => {_bannerLoaded = true; ApplyBannerVisibility();};     
        _banner.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            _bannerLoaded = false;
            Debug.LogWarning($"ADS MANAGER: banner failed to load");
        };
        _banner.LoadAd(new AdRequest());
    }

    private void LoadRewarded()
    {
        RewardedAd.Load(RewardedAdUnitId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning($"ADS MANAGER: Rewarded ad faile to load");
                return;
            }

            _rewarded = ad;
            _rewarded.OnAdFullScreenContentClosed += () =>
            {
                // CLOSED WITHOUT EARNING
                if (_rewardedCallback != null)
                {
                    _rewardedCallback.Invoke(false);
                    _rewardedCallback = null;
                }
                LoadRewarded();
            };

            _rewarded.OnAdFullScreenContentFailed += (AdError error) =>
            {
                Debug.LogWarning($"ADS MANAGER: rewarded failed to show" + error);
                if (_rewardedCallback != null)
                {
                    _rewardedCallback.Invoke(false);
                    _rewardedCallback = null;
                }
                LoadRewarded();
            };
        });
    }


    public void ShowRewarded(Action<bool> onResult)
    {
        if (_rewarded != null && _rewarded.CanShowAd())
        {
            _rewardedCallback = onResult;
            _rewarded.Show((Reward reward) =>
            {
                // Reward earned: report true NOW, before the close handler
                // runs, so the close handler does not also report false.
                if (_rewardedCallback != null)
                {
                    _rewardedCallback.Invoke(true);
                    _rewardedCallback = null;
                }
            });
        }
        else
        {
            Debug.LogWarning("AdsManager: rewarded ad not ready yet.");
            onResult?.Invoke(false);
            LoadRewarded();
        }
    }


}
