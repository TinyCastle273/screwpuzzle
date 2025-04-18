public class PopupBehaviourLose : UIPopupBehaviour
{
    public void OnRetryButton()
    {
        GM.Instance.MainGame.RestartCurrentLevel();

        Popup.Hide();
    }

    public void OnHomeButton()
    {
        var adRequest = new AdRequest(ADTYPE.INSTERSITIAL);
        AdsManager.Instance.RequestAd(adRequest);
        GM.Instance.RequestGoToMenu();

        Popup.Hide();
    }
}