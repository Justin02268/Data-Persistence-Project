using System.IO;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;

    [HideInInspector] public string PlayerName;      // Name typed in menu
    [HideInInspector] public int BestScore;          // Highest score
    [HideInInspector] public string BestPlayerName;  // Name who got highest score

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadData();
    }

    // Save player's name typed in the menu
    public void SetPlayerName(string name)
    {
        PlayerName = name;
    }

    // Save best score & player
    public void SaveBestScore(int score, string playerName)
    {
        BestScore = score;
        BestPlayerName = playerName;

        SaveData data = new SaveData();
        data.BestScore = BestScore;
        data.BestPlayerName = BestPlayerName;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    // Load saved best score & player name
    private void LoadData()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            BestScore = data.BestScore;
            BestPlayerName = data.BestPlayerName;
        }
    }

    [System.Serializable]
    private class SaveData
    {
        public int BestScore;
        public string BestPlayerName;
    }
}
