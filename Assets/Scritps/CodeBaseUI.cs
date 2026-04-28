using UnityEngine;
using TMPro;

public class CodeBaseUI : MonoBehaviour
{
    public GameObject textPrefab; 
    public Transform container;  

    public void RefreshList()
    {
        Debug.Log("Попытка отрисовки. В списке CodeStorage записей: " + CodeStorage.SavedScripts.Count);
        
        foreach (string savedCode in CodeStorage.SavedScripts)
        {
            GameObject newObj = Instantiate(textPrefab, container);
            var textComp = newObj.GetComponentInChildren<TextMeshProUGUI>();
            
            if (textComp != null)
                textComp.text = savedCode + "\n\n-------------------";
            else
                Debug.LogError("На префабе не найден компонент TextMeshPro!");
        }
    }

    private void OnEnable()
    {
        RefreshList(); 
    }
    
}