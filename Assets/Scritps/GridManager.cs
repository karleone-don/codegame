using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int rows = 5;
    public int cols = 5;
    public GameObject tilePrefab;
    public GameObject playerPrefab; // Тот самый префаб игрока
    public float tileSize = 1.1f;

    private GameObject[,] grid;

    void Start()
    {
        GenerateGrid();
        SpawnPlayer();
    }

    void GenerateGrid()
    {
        grid = new GameObject[cols, rows];

        float offsetX = (cols - 1) * tileSize / 2f;
        float offsetY = (rows - 1) * tileSize / 2f;

        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector3 localPos = new Vector3(x * tileSize - offsetX, y * tileSize - offsetY, 0);
                
                GameObject tile = Instantiate(tilePrefab, transform); 
                tile.transform.localPosition = localPos;
                tile.name = $"Tile_{x}_{y}";
                
                SpriteRenderer renderer = tile.GetComponent<SpriteRenderer>();
                if (renderer != null)
                {
                    if ((x + y) % 2 == 0)
                        renderer.color = new Color(0.78f, 0.78f, 0.85f);
                    else
                        renderer.color = new Color(0.82f, 0.82f, 0.9f);
                }

                grid[x, y] = tile;
            }
        }
    }

    void SpawnPlayer()
    {
        if (playerPrefab != null)
        {
            // Рассчитываем позицию левого нижнего угла (0,0)
            float offsetX = (cols - 1) * tileSize / 2f;
            float offsetY = (rows - 1) * tileSize / 2f;
            Vector3 spawnPos = new Vector3(-offsetX, -offsetY, 0);

            // Создаем игрока как дочерний объект, чтобы он двигался вместе с сеткой
            GameObject player = Instantiate(playerPrefab, transform);
            player.transform.localPosition = spawnPos;
        }
        else
        {
            Debug.LogError("Забудь прикрепить префаб игрока в Инспекторе!");
        }
    }
}