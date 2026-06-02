using UnityEngine;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    public TextMeshProUGUI promptText;

    public void updateText(string msg)
    {
        promptText.text = msg;
    }
}
