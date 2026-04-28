using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Названия сцен (проверь, чтобы они совпадали с именами в проекте)
    public string levelSelectSceneName = "LevelSelect";
    public string codeBaseSceneName = "CodeBase";

    public void PlayGame()
    {
        // Переход к выбору уровней
        SceneManager.LoadScene(levelSelectSceneName);
    }

    public void OpenCodeBase()
    {
        // Переход в базу кодов
        SceneManager.LoadScene(codeBaseSceneName);
    }

    public void ExitGame()
    {
        Debug.Log("Выход из игры..."); // Работает в редакторе
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    
}