using System.Collections.Generic;
using UnityEngine;

public static class CodeStorage
{
    // Добавь строку прямо сюда для теста
    public static List<string> SavedScripts = new List<string>() { };

    public static void Save(string code)
    {
        if (!string.IsNullOrWhiteSpace(code))
        {
            SavedScripts.Add(code);
            Debug.Log("Сохранено! Теперь в списке: " + SavedScripts.Count);
        }
    }
}