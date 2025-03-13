using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdsManager : Singleton<AdsManager>
{
    private Action _onRewardSuccess;
    private Action _onRewardFailed;

    private void Awake()
    {
        GameDistribution.OnResumeGame += OnResumeGame;
        GameDistribution.OnPauseGame += OnPauseGame;
        GameDistribution.OnPreloadRewardedVideo += OnPreloadRewardedVideo;
        GameDistribution.OnRewardedVideoSuccess += OnRewardedVideoSuccess;
        GameDistribution.OnRewardedVideoFailure += OnRewardedVideoFailure;
        GameDistribution.OnRewardGame += OnRewardGame;
    }

    private void Start()
    {
        AdsManager.Instance.PreloadRewardedAd();
    }

    public void OnResumeGame()
    {
        // RESUME MY GAME
        AudioManager.Instance.Silent(false);
        Time.timeScale = 1;
    }

    public void OnPauseGame()
    {
        // PAUSE MY GAME
        AudioManager.Instance.Silent(true);
        Time.timeScale = 0;
    }

    public void OnRewardGame()
    {
        // REWARD PLAYER HERE
        AudioManager.Instance.Silent(false);
        _onRewardSuccess?.Invoke();
        _onRewardSuccess = null;
    }

    public void OnRewardedVideoSuccess()
    {
        // Rewarded video succeeded/completed.;
        AudioManager.Instance.Silent(false);

    }

    public void OnRewardedVideoFailure()
    {
        // Rewarded video failed.;
        AudioManager.Instance.Silent(false);
        _onRewardFailed?.Invoke();
        _onRewardFailed = null;
    }

    public void OnPreloadRewardedVideo(int loaded)
    {
        // Feedback about preloading ad after called GameDistribution.Instance.PreloadRewardedAd
        // 0: SDK couldn't preload ad
        // 1: SDK preloaded ad
    }

    public void ShowAd()
    {
        GameDistribution.Instance.ShowAd();
#if UNITY_WEBGL
        Debug.Log("Show Ad");
#endif
    }

    public void ShowRewardedAd(Action onRewardSuccess, Action onRewardFailure = null)
    {
        AudioManager.Instance.Silent(true);
        _onRewardSuccess = onRewardSuccess;
        _onRewardFailed = onRewardFailure;
        PreloadRewardedAd();
        GameDistribution.Instance.ShowRewardedAd();
#if UNITY_WEBGL
        Debug.Log("Show Reward Ad");
#endif
    }

    public void PreloadRewardedAd()
    {
        GameDistribution.Instance.PreloadRewardedAd();
    }
}
