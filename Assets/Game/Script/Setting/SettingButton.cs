using System;
using UnityEngine;

public class SettingButton : MonoBehaviour
{
    [SerializeField] public SettingPanel _settingPanel;
    [SerializeField] public ButtonInformer buttonInformer;

    public void OnEnable()
    {
        buttonInformer.Clicked += onClick;
    }

    public void OnDisable()
    {
        buttonInformer.Clicked -= onClick;
    }

    private void onClick()
    {
        _settingPanel.Show();
    }
}
