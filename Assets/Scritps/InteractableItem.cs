using UnityEngine;

[ExecuteInEditMode] // Чтобы цвет обновлялся сразу в инспекторе
public class InteractableItem : MonoBehaviour
{
    [Header("Настройки предмета")]
    public string itemName = "Finish"; 
    public string itemValue = "GoalReached"; 
    public bool isPicked = false;
    public bool visible = true;
    public Color itemColor = Color.red;

    [Header("Позиционирование")]
    public bool randomPosition = false;
    public int posX;
    public int posY;

    private SpriteRenderer spriteRenderer;
    private GridManager gridManager;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gridManager = FindObjectOfType<GridManager>();
    }

    void Start()
    {
        if (Application.IsPlaying(gameObject))
        {
            ApplySettings();
        }
    }

    void Update()
    {
        // Обновляем внешний вид в реальном времени
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = visible;
            spriteRenderer.color = itemColor;
        }
    }

    public void ApplySettings()
    {
        if (gridManager == null) gridManager = FindObjectOfType<GridManager>();
        if (gridManager == null) return;

        if (randomPosition)
        {
            posX = Random.Range(0, gridManager.cols);
            posY = Random.Range(0, gridManager.rows);
        }
        else
        {
            // Проверка диапазона грида
            posX = Mathf.Clamp(posX, 0, gridManager.cols - 1);
            posY = Mathf.Clamp(posY, 0, gridManager.rows - 1);
        }

        UpdateWorldPosition();
    }

    void UpdateWorldPosition()
    {
        // Используем ту же логику смещения, что и у игрока
        float offsetX = (gridManager.cols - 1) * gridManager.tileSize / 2f;
        float offsetY = (gridManager.rows - 1) * gridManager.tileSize / 2f;

        transform.position = gridManager.transform.position + new Vector3(
            posX * gridManager.tileSize - offsetX,
            posY * gridManager.tileSize - offsetY,
            0
        );
    }

    public void PickUp()
    {
        isPicked = true;
        gameObject.SetActive(false); 
    }
}