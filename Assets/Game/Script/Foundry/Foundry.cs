using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Foundry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textCoal;
    [SerializeField] private TextMeshProUGUI _textOre;
    [SerializeField] private ViewResourseIronIngot _viewIronIngot;
    [SerializeField] private Slider _slider;
    [SerializeField] private ResourceWallet _resourceWallet;
    [SerializeField] private ButtonInformer _buttonInformer;

    private int _amountIronIngot;

    private void OnEnable()
    {
        _buttonInformer.Clicked += OnClick;
        _slider.onValueChanged.AddListener(OnSliderValueChanged);
        _resourceWallet.Changed += UpdateSlider;
    }

    private void OnDisable()
    {
        _buttonInformer.Clicked -= OnClick;
        _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        _resourceWallet.Changed -= UpdateSlider;
    }

    private void OnClick()
    {
        _viewIronIngot.IronIngotResourceShow(_amountIronIngot);
        Smelt();
    }

    private void Start()
    {
        _slider.wholeNumbers = true;
        _slider.minValue = 0;

        UpdateSlider();
    }

    public void OnSliderValueChanged(float _ = 0f)
    {
        _amountIronIngot = Mathf.RoundToInt(_slider.value);
        UpdateAmountText();
    }

    public void Smelt()
    {
        if (_amountIronIngot <= 0)
            return;

        if (_resourceWallet.GetAmount(ResourceType.Coal) < _amountIronIngot)
            return;

        if (_resourceWallet.GetAmount(ResourceType.Ore) < _amountIronIngot)
            return;

        if (_resourceWallet.TrySpend(ResourceType.Coal, _amountIronIngot))
            return;

        if (_resourceWallet.TrySpend(ResourceType.Ore, _amountIronIngot))
            return;

        if(!_resourceWallet.TrySpend(ResourceType.Ore, _amountIronIngot))
        {
            _resourceWallet.AddResource(ResourceType.Coal, _amountIronIngot);
            return;
        }

        _resourceWallet.AddResource(ResourceType.IronIngot, _amountIronIngot);

        UpdateSlider();
    }

    private void UpdateSlider()
    {
        int coal = _resourceWallet.GetAmount(ResourceType.Coal);
        int ore = _resourceWallet.GetAmount(ResourceType.Ore);

        int maxAmount = Mathf.Max(0, Mathf.Min(coal, ore));

        _slider.maxValue = maxAmount;

        if (maxAmount > 0)
        {
            _slider.interactable = true;
            _slider.value = Mathf.Clamp(_amountIronIngot, 0, maxAmount);
            _slider.value = _amountIronIngot;
        }
        else
        {
            _amountIronIngot = 0;
            _slider.value = 0;
            _slider.interactable = false;
        }

        UpdateAmountText();
    }

    private void UpdateAmountText()
    {
        if (_textCoal != null)
        {
            _textCoal.text = _amountIronIngot.ToString();

        }
      
        if(_textOre != null)
            _textOre.text = _amountIronIngot.ToString();
    }
}