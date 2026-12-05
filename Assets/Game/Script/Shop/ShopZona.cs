using TMPro;
using UnityEngine;

public class ShopZona : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textShop;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private ShopShower _shopShower;

    private void Start()
    {
        if(_textShop != null)
        _textShop.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D()
    {
        if (_textShop != null)
            _textShop.gameObject.SetActive(true);

        if (_inputReader != null)
            _inputReader.Entered += Open;
    }

    private void OnTriggerExit2D()
    {
        if (_textShop != null)
            _textShop.gameObject.SetActive(false);

        if (_inputReader != null)
            _inputReader.Entered -= Open;
    }

    private void Open()
    {
        if (_shopShower != null)
            _shopShower.ShowPanel();
    }
}