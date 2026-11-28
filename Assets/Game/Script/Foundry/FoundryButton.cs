using UnityEngine;

public class FoundryButton : MonoBehaviour
{
    [SerializeField] private FoundryPanel _panel; 
    [SerializeField] private ButtonInformer _buttonInformer;

    private void OnEnable()
    {
        _buttonInformer.Clicked += onClick;
    }

    private void OnDisable()
    {
        _buttonInformer.Clicked -= onClick;
    }

    private void onClick()
    {
        _panel.Show();
    }
}