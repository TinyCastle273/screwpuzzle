using System;
using System.Collections;
using TMPro;
using UnityEngine;

public partial class MainMenu
{
    [SerializeField]
    private TextMeshProUGUI _coinsText;

    public TextMeshProUGUI CoinsText => _coinsText;

    public void SetCoinText(string text)
    {
        CoinsText.text = text;
    }

    public void OnSettingsButton()
    {
        var popup = GM.Instance.Popups.GetPopup<UIPopupBehaviourSettings>(out var behaviour); ;

        popup.Show();
    }

    public void OnCreditsButton()
    {
        var adRequest = new AdRequest(ADTYPE.INSTERSITIAL, () =>
        {
            var popup = GM.Instance.Popups.GetPopup<UIPopupBehaviourCredits>(out var behaviour); ;
            popup.Show();
        }, () =>
        {
            var popup = GM.Instance.Popups.GetPopup<UIPopupBehaviourCredits>(out var behaviour); ;
            popup.Show();
        }
        );
        AdsManager.Instance.RequestAd(adRequest);
        Debug.Log("Credit");
    }

    public void OnPlayButton()
    {
        Log.Info($"Start game");
        var adRequest = new AdRequest(ADTYPE.INSTERSITIAL);
        AdsManager.Instance.RequestAd(adRequest);
        GM.Instance.RequestGoTo(Screen.GAMEPLAY);
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }

    public void Activate()
    {
        gameObject.SetActive(true);
        GM.Instance.AudioManager.PlayMusic(LibraryMusics.Menu);
    }

    public void PrepareDeativate()
    {
        // Do nothing
    }

    public void PrepareActivate()
    {
        // Do nothing
    }
}