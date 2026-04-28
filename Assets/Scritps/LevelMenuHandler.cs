using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelMenuHandler : MonoBehaviour
{
    [Header("Ссылки")]
    public CodeController codeController; 

    [Header("Окна")]
    public GameObject quitConfirmPanel;
    public GameObject answerPanel;
    public TextMeshProUGUI answerText;

    [Header("Настройки")]
    public string menuSceneName = "MainMenu";
    [TextArea(3, 10)]
    public string levelSolution = "move()\nif item():\n    pick()";

    // --- ЛОГИКА СОХРАНЕНИЯ ---
    public void SaveCurrentCode()
    {
        if (codeController == null || codeController.codeInputField == null)
        {
            Debug.LogError("Ошибка: Ссылки на CodeController или InputField не назначены!");
            return;
        }

        string code = codeController.codeInputField.text;
        
        if (!string.IsNullOrWhiteSpace(code))
        {
            // Сохраняем в общий статический класс
            CodeStorage.Save(code);
            
            if (codeController.errorTextDisplay != null)
                codeController.errorTextDisplay.text = "<color=blue>Код успешно сохранен!</color>";
        }
    }

    // --- УПРАВЛЕНИЕ МЕНЮ ---
    public void ClickMenu() => quitConfirmPanel.SetActive(true);
    
    public void ConfirmQuit(bool confirm) {
        if (confirm) SceneManager.LoadScene(menuSceneName);
        else quitConfirmPanel.SetActive(false);
    }

    public void ClickShowAnswer() => answerPanel.SetActive(true);
    public void CloseAnswer() => answerPanel.SetActive(false);

    void Start() {
        if (answerText != null) answerText.text = levelSolution;
    }
}