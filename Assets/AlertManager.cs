using UnityEngine;
using TMPro;

public class AlertManager : MonoBehaviour
{
    public static AlertManager Instance { get; private set; }
    public TextMeshProUGUI alertText;

    void Awake()
    {
        Instance = this;
    }

    public void Show(string msg)
    {
        if (alertText) alertText.text = msg;
    }

    public void Clear()
    {
        if (alertText) alertText.text = "";
    }
}