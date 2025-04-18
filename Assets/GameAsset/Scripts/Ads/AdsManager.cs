using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public enum ADTYPE
{
    None = 0,
    REWARDED = 1,
    INSTERSITIAL = 2,
}

public class  AdRequest
{
    
    public readonly ADTYPE Adtype = ADTYPE.None;
    public readonly Action Success;
    public readonly Action Failure;

    public AdRequest(ADTYPE adtype, Action success = null, Action failure = null)
    {
        Adtype = adtype;
        Success = success;
        Failure = failure;
    }
}

public class AdsManager : Singleton<AdsManager>
{
    private AdRequest _adRequest;

    private void Awake()
    {
        GameMonetize.OnPauseGame += OnPauseGame;
        GameMonetize.OnResumeGame += OnResumeGame;
    }

    private void OnDestroy()
    {
        GameMonetize.OnPauseGame -= OnPauseGame;
        GameMonetize.OnResumeGame -= OnResumeGame;
    }

    public void OnResumeGame()
    {
        // RESUME MY GAME
        AudioManager.Instance.Silent(true);
        Time.timeScale = 1;
    }

    public void OnPauseGame()
    {
        // PAUSE MY GAME
        AudioManager.Instance.Silent(false);
        Time.timeScale = 0;
    }

    private void Update()
    {
        if(Input.GetKeyUp(KeyCode.Space))
        {
            AudioManager.Instance.Silent(true);
        }
        else if (Input.GetKeyUp(KeyCode.A))
        {
            AudioManager.Instance.Silent(false);

        }

    }

    public void RequestAd([NotNull]AdRequest adRequest)
    {
        if(adRequest.Adtype == ADTYPE.None)
        {
            Debug.LogError("request type invalid");
            return;
        }

        this._adRequest = adRequest;
        ShowAd();
    }

    private void ShowAd()
    {
        switch (_adRequest.Adtype)
        {
            case ADTYPE.INSTERSITIAL:
                GameMonetize.Instance.ShowAd();
                _adRequest.Success?.Invoke();
                Debug.Log("Show IS");
                break;
            case ADTYPE.REWARDED:
                GameMonetize.Instance.ShowAd();
                _adRequest.Success?.Invoke();
                Debug.Log("Show REWARD");
                break;
            default:
                _adRequest.Failure?.Invoke();
                break;
        }
        _adRequest = null;
    }

}
