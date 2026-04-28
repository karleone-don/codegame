using UnityEngine;
using UnityEngine.SceneManagement;

public class CodeBaseNavigation : MonoBehaviour
{
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Убедись, что название сцены совпадает
    }
}