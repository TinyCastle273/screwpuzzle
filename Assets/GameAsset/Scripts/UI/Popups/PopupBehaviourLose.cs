public class PopupBehaviourLose : UIPopupBehaviour
{
    public void OnRetryButton()
    {
        GM.Instance.MainGame.RestartCurrentLevel();

        Popup.Hide();
    }

    public void OnHomeButton()
    {
        AdsManager.Instance.ShowAd();
        GM.Instance.RequestGoToMenu();

        Popup.Hide();
    }
}