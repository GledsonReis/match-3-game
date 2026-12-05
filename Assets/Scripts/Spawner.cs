using UnityEngine;

public class PieceSpawner : MonoBehaviour
{

    GridGenerator gridGenerator;  // arraste o objeto com o GridGenerator aqui no Inspector

    [Header("Prefabs das Peças")]
    public GameObject[] piecePrefabs;    // arraste aqui os prefabs das peças

    void Start()
    {
        gridGenerator = GetComponent<GridGenerator>();
        FillGridWithPieces();
    }

    private void FillGridWithPieces()
    {
        GameObject[,] grid = gridGenerator.getGridMatrix();
        int height = grid.GetLength(0);
        int width = grid.GetLength(1);

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                GameObject tile = grid[i, j];

                // Sorteia um prefab aleatório
                GameObject prefab = piecePrefabs[Random.Range(0, piecePrefabs.Length)];

                while (wouldMakeMatch(prefab, tile, grid))
                {
                    prefab = piecePrefabs[Random.Range(0, piecePrefabs.Length)];
                }
                // Instancia a peça na posição do tile
                GameObject piece = Instantiate(prefab, tile.transform.position, Quaternion.identity);

                // Faz o vínculo entre o tile e a peça
                tile.GetComponent<Tile>().setPiece(piece);
            }
        }

        GetComponent<GameController>().setSpawner();
        Debug.Log("Peças geradas e associadas aos tiles com sucesso!");
    }

    private bool wouldMakeMatch(GameObject prefab, GameObject tile, GameObject[,] grid)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        // verifica a linha
        if (column >= 2 && grid[line, column - 1].GetComponent<Tile>().getPiece().tag == prefab.tag)
        {
            if (grid[line, column - 2].GetComponent<Tile>().getPiece().tag == prefab.tag)
            {
                return true;
            }

        }

        // verifica a coluna
        if (line >= 2 && grid[line - 1, column].GetComponent<Tile>().getPiece().tag == prefab.tag)
        {
            if (grid[line - 2, column].GetComponent<Tile>().getPiece().tag == prefab.tag)
            {
                return true;
            }

        }

        return false;
    }

    public void fillTileWithNewPiece(int line, int column)
    {
        GameObject[,] grid = gridGenerator.getGridMatrix();
        GameObject tile = grid[line, column];
        float tileSize = gridGenerator.getTileSize();

        // Sorteia um prefab aleatório
        GameObject prefab = piecePrefabs[Random.Range(0, piecePrefabs.Length)];

        Vector3 position = new Vector3(tile.transform.position.x, tile.transform.position.y + tileSize, tile.transform.position.z);
        // Instancia a peça na posição do tile
        GameObject piece = Instantiate(prefab, position, Quaternion.identity);

        // Faz o vínculo entre o tile e a peça
        tile.GetComponent<Tile>().setPiece(piece);
    }
}
