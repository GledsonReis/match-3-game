using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    public GameObject tilePrefab;
    public int width = 10;
    public int height = 10;

    private GameObject[,] gridMatrix;
    public float tileSize;

    void Start()
    {

        setTileSize();
        gridMatrix = new GameObject[width, height];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Vector3 position = new Vector3((j * tileSize) - ((tileSize * (width - 1)) / 2), (i * tileSize) - ((tileSize * (height - 1)) / 2), 0);

                GameObject tile = Instantiate(tilePrefab, position, Quaternion.identity);

                gridMatrix[i, j] = tile;
                tile.name = "Tile_" + i + "_" + j;
                tile.GetComponent<Tile>().SetCoordinates(i, j);
            }
        }

        GetComponent<GameController>().setGrid();
    }

    void Update()
    {
    }

    private void setTileSize()
    {
        if (tilePrefab != null)
        {
            SpriteRenderer spriteRenderer = tilePrefab.GetComponent<SpriteRenderer>();

            Vector2 tamanhoSprite = spriteRenderer.sprite.bounds.size;

            Vector3 escala = tilePrefab.transform.localScale;

            tileSize = tamanhoSprite.x * escala.x;
        }
    }

    public GameObject[,] getGridMatrix()
    {
        return gridMatrix;
    }

    public float getTileSize()
    {
        return tileSize;
    }
}
