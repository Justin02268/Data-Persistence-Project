using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUIHandler : MonoBehaviour
{
public void StartGame()
    {
        SceneManager.LoadScene("Main");
    }


    public void QuitGame()
    {
    #if UNITY_EDITOR
        EditorApplication.isPlaying = false; // stops play mode in editor
    #else
        Application.Quit(); // quits the build
    #endif
    }
}
