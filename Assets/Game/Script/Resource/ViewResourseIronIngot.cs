using TMPro;
using UnityEngine;

public class ViewResourseIronIngot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textIronIngot;

    public void IronIngotResourceShow(int source)
    {
        _textIronIngot.text = source.ToString();
    }
}