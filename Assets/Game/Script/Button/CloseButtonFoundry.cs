using UnityEngine;

public class CloseButtonFoundry : MonoBehaviour
    {
        [SerializeField] private FoundryPanel _foundryPanel;
        [SerializeField] private ButtonInformer _buttonInformer;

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
            _foundryPanel.Hide();
        }
    }