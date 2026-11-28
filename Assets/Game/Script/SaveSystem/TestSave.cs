using UnityEngine;

public class TestSave : MonoBehaviour
{
    private void Start()
    {
        Debug.Log(Application.persistentDataPath);
    }
}