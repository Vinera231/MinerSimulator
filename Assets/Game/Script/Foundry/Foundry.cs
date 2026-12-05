using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Foundry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textCoal;
    [SerializeField] private TextMeshProUGUI _textOre;
    [SerializeField] private Slider _slider;
    [SerializeField] private ResourceWallet _resourceWallet;
    [SerializeField] private ButtonInformer _buttonInformer;
    [SerializeField] private SFX _sfx;
    [SerializeField] private float _timeSmelt = 1f;
    [SerializeField] private Image _smeltProgress;

    private int _amountIronIngot;
    private bool _isSmelting;

    private void OnEnable()
    {
        _buttonInformer.Clicked += Smelt;
        _slider.onValueChanged.AddListener(OnSliderValueChanged);
        _resourceWallet.Changed += UpdateSlider;
    }

    private void OnDisable()
    {
        _buttonInformer.Clicked -= Smelt;
        _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        _resourceWallet.Changed -= UpdateSlider;
    }

    private void Start()
    {
        _slider.wholeNumbers = true;
        _slider.minValue = 0;

        if (_smeltProgress != null)
            _smeltProgress.fillAmount = 0f;

        UpdateSlider();
    }

    public void OnSliderValueChanged(float _ = 0f)
    {
        if (_isSmelting)
            return;

        _amountIronIngot = Mathf.RoundToInt(_slider.value);
        UpdateAmountText();
    }

    public void Smelt()
    {
        if (_isSmelting)
            return;

        int amount = _amountIronIngot;

        if (amount <= 0)
            return;

        _isSmelting = true;
        _slider.interactable = false;

        if (!_resourceWallet.TrySpend(ResourceType.Coal, amount))
        {
            _isSmelting = false;
            _slider.interactable = true;
            return;
        }

        if (!_resourceWallet.TrySpend(ResourceType.Ore, amount))
        {
            _resourceWallet.AddResource(ResourceType.Coal, amount);
            _isSmelting = false;
            _slider.interactable = true;
            return;
        }

        StartCoroutine(TimeForSmelt(amount));
    }

    private void UpdateSlider()
    {
        if (_isSmelting)
            return;

        int coal = _resourceWallet.GetAmount(ResourceType.Coal);
        int ore = _resourceWallet.GetAmount(ResourceType.Ore);

        int maxAmount = Mathf.Min(coal, ore);

        _slider.maxValue = maxAmount;
        _slider.interactable = maxAmount > 0;

        _amountIronIngot = Mathf.Clamp(_amountIronIngot, 0, maxAmount);
        _slider.value = _amountIronIngot;

        UpdateAmountText();
    }

    private void UpdateAmountText()
    {
        if (_textCoal != null)
            _textCoal.text = _amountIronIngot.ToString();

        if (_textOre != null)
            _textOre.text = _amountIronIngot.ToString();
    }

    private IEnumerator TimeForSmelt(int amount)
    {
        float duration = amount * _timeSmelt;
        float elapsed = 0f;

        if (_smeltProgress != null)
            _smeltProgress.fillAmount = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            if (_smeltProgress != null)
                _smeltProgress.fillAmount = Mathf.Clamp01(elapsed / duration);

            yield return null;
        }

        if (_smeltProgress != null)
            _smeltProgress.fillAmount = 0f;

        _isSmelting = false;

        // ВАЖНО: используем amount, а не _amountIronIngot
        _resourceWallet.AddResource(ResourceType.IronIngot, amount);

        if (_sfx != null)
            _sfx.PlaySmeltSound();
    }
}