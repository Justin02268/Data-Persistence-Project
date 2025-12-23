using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // or TMPro if using TMP_InputField/Text

public class MenuManager : MonoBehaviour
{
    public TMP_InputField nameInput;       // drag your InputField here
    public Text bestScoreText;         // drag your Text here

    private void Start()
    {
        UpdateBestScoreUI();
    }

    public void StartGame()
    {
        if (!string.IsNullOrEmpty(nameInput.text))
        {
            PlayerDataManager.Instance.SetPlayerName(nameInput.text);
        }

        SceneManager.LoadScene("Game"); // replace with your Game scene name
    }

    private void UpdateBestScoreUI()
    {
        int bestScore = PlayerDataManager.Instance.BestScore;
        string bestPlayer = PlayerDataManager.Instance.BestPlayerName;

        if (string.IsNullOrEmpty(bestPlayer))
            bestPlayer = "Player";

        bestScoreText.text = $"Best Score: {bestPlayer} : {bestScore}";
    }
}
