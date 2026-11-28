using UnityEngine;

public class CloseSetting : MonoBehaviour
{
    [SerializeField] private ButtonInformer _buttonInformer;
    [SerializeField] private SettingPanel _settingPanel;

    private void OnEnable()
    {
        _buttonInformer.Clicked += OnClick;
    }

    private void OnDisable()
    {
        _buttonInformer.Clicked -= OnClick;
    }

    private void OnClick()
    {
        _settingPanel.Hide();
    }
}