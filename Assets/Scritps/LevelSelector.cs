using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LevelSelector : MonoBehaviour
{
    public void LoadLevel(int levelIndex)
    {
        // Уровни будут называться Level1, Level2 и т.д.
        string sceneName = "Level" + levelIndex;
        
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("Сцена " + sceneName + " не добавлена в Build Settings!");
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}