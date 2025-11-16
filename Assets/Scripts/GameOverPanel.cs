using UnityEngine;
using TMPro;

public class GameOverPanel : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void OnEnable()
    {
        // OnEnable se llama cada vez que el objeto se activa.
        // Perfecto para cuando el GameManager activa este panel.
        if (GameManager.Instance != null && scoreText != null)
        {
            scoreText.text = "Puntaje Final: " + GameManager.Instance.score.ToString();
        }
    }
}