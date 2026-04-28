using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Настройки сетки")]
    private GridManager gridManager;
    public int gridX = 0;
    public int gridY = 0;

    [Header("Ориентация")]
    // 0 - Вверх, 1 - Вправо, 2 - Вниз, 3 - Влево
    private int direction = 0; // Изначально смотрим ВПРАВО

    void Start()
    {
        gridManager = FindObjectOfType<GridManager>();
        ResetToStart(); // Вызываем сброс при старте
    }

    // Метод для возврата робота в исходное состояние
    public void ResetToStart()
    {
        gridX = 0;
        gridY = 0;
        direction = 0; // Снова смотрим вправо
        UpdatePosition();
        UpdateRotation();
    }

    public bool Move()
    {
        int nextX = gridX;
        int nextY = gridY;

        if (direction == 0) nextX++;      // Вверх
        else if (direction == 1) nextY--; // Вправо
        else if (direction == 2) nextX--; // Вниз
        else if (direction == 3) nextY++; // Влево

        if (nextX >= 0 && nextX < gridManager.cols && nextY >= 0 && nextY < gridManager.rows)
        {
            gridX = nextX;
            gridY = nextY;
            UpdatePosition();
            return true; 
        }
        return false; 
    }

    public void TurnLeft()
    {
        direction--;
        if (direction < 0) direction = 3;
        UpdateRotation();
    }

    public void TurnRight()
    {
        direction++;
        if (direction > 3) direction = 0;
        UpdateRotation();
    }

    public bool IsBlocked()
    {
        int nextX = gridX;
        int nextY = gridY;

        if (direction == 0) nextX++;      // Вверх
        else if (direction == 1) nextY--; // Вправо
        else if (direction == 2) nextX--; // Вниз
        else if (direction == 3) nextY++; // Влево

        return (nextX < 0 || nextX >= gridManager.cols || nextY < 0 || nextY >= gridManager.rows);
    }

    void UpdatePosition()
    {
        float offsetX = (gridManager.cols - 1) * gridManager.tileSize / 2f;
        float offsetY = (gridManager.rows - 1) * gridManager.tileSize / 2f;

        Vector3 targetPos = new Vector3(
            gridX * gridManager.tileSize - offsetX, 
            gridY * gridManager.tileSize - offsetY, 
            0
        );
        
        transform.position = gridManager.transform.position + targetPos;
    }

    void UpdateRotation()
    {
        // Теперь 0 - Вверх (0°), 1 - Вправо (-90°), 2 - Вниз (-180°), 3 - Влево (-270°)
        transform.rotation = Quaternion.Euler(0, 0, -direction * 90f);
    }
    // Добавь эти методы внутрь класса PlayerController

    public string Pick()
    {
        InteractableItem item = GetItemUnderfoot();
        if (item != null)
        {
            string val = item.itemValue;
            item.PickUp();
            return val;
        }
        return null;
    }

    public bool IsItemUnderfoot()
    {
        return GetItemUnderfoot() != null;
    }

    private InteractableItem GetItemUnderfoot()
    {
        // Ищем все объекты типа InteractableItem
        InteractableItem[] items = FindObjectsOfType<InteractableItem>();
        foreach (var item in items)
        {
            // Если координаты робота и предмета на сетке совпадают (нужно добавить их предмету)
            // Но проще проверить через дистанцию или Physics2D
            if (Vector3.Distance(transform.position, item.transform.position) < 0.1f && !item.isPicked)
            {
                return item;
            }
        }
        return null;
    }
}