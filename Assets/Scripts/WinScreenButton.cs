using UnityEngine;
using TMPro; // Если используешь обычный Text, замени на using UnityEngine.UI;

public class WinScreenButton : MonoBehaviour
{
    [SerializeField] private TMP_Text winText; // Для обычного Text замени TMP_Text на Text
    [SerializeField] private string message = "Игра пройдена!";

    private void Start()
    {
        // Прячем текст при запуске игры
        if (winText != null)
            winText.gameObject.SetActive(false);
    }

    // Этот метод нужно привязать к событию OnInteract в скрипте Interactable
    public void ShowWinMessage()
    {
        if (winText != null)
        {
            winText.text = message;
            winText.gameObject.SetActive(true);
        }
    }
}
