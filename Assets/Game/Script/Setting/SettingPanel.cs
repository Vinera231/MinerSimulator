using UnityEngine;

public class SettingPanel : MonoBehaviour
{
    public void Show()
    {
        gameObject.SetActive(true);
        PauseSwitcher.Instance.PauseGame();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        PauseSwitcher.Instance.PlayGame();
    }
}