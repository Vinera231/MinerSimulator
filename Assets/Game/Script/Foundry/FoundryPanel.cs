using UnityEngine;

public class FoundryPanel : MonoBehaviour
{
  public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
