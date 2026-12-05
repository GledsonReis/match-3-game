using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class GameController : MonoBehaviour
{
    public int score = 0;
    public GameObject firstTile = null;
    public GameObject secondTile = null;

    public List<Match> matches = new List<Match>();

    private GridGenerator gridGenerator;
    private PieceSpawner spawner;

    private GameObject[,] grid;

    private int movingPieces = 0;
    private bool isProcessing = false;

    private bool destroyingStage = false;

    void Start()
    {

    }

    void Update()
    {

    }

    public void setTile(GameObject tile)
    {
        if (isProcessing)
        {
            Debug.Log("Clique ignorado, processamento em andamento!");
            return;
        }
        if (firstTile == null)
        {
            setFirstTile(tile);
        }
        else
        {
            setSecondTile(tile);
        }
    }

    public void setFirstTile(GameObject tile)
    {
        this.firstTile = tile;
        Debug.Log("Primeiro Tile Clicado: " + tile.GetComponent<Tile>().toString());
    }

    public void setSecondTile(GameObject tile)
    {
        if (firstTile == null || tile == firstTile)
        {
            resetMove();
            Debug.Log("Movimento Invalido!!!");
            return;
        }

        Tile firstTileInstance = firstTile.GetComponent<Tile>();
        Tile secondTileInstance = tile.GetComponent<Tile>();

        int lineDiff   = Mathf.Abs(secondTileInstance.getLine()   - firstTileInstance.getLine());
        int columnDiff = Mathf.Abs(secondTileInstance.getColumn() - firstTileInstance.getColumn());

        // Válido somente se adjacente em linha OU coluna (não diagonal, não distante)
        bool isAdjacent = (lineDiff == 1 && columnDiff == 0) || (lineDiff == 0 && columnDiff == 1);

        if (!isAdjacent)
        {
            resetMove();
            Debug.Log("Movimento Invalido!!!");
            return;
        }

        this.secondTile = tile;
        Debug.Log("Segundo Tile Clicado: " + tile.GetComponent<Tile>().toString());
        changePieces();
        StartCoroutine(mainFlow());
    }

    IEnumerator mainFlow()
    {
        // security step: wait pieces 1 and 2 change places
        while(isPieceMoving()) yield return null;

        isProcessing = true;
        findMatches();

        if (matches.Count == 0)
        {
            changePieces();
        }

        while(matches.Count > 0)
        {
            // destruction stage
            destroyMatches();

            yield return waitDestruction();

            // fall stage
            startFalling();

            yield return waitFall();

            findMatches();
        }
        isProcessing = false;
        resetMove();
    }

    public void findMatches()
    {
        matches.Clear();

        findHorizontalMatches();
        findVerticalMatches();

        // TODO: start using this method to create power-ups
        // crossingMatches();
    }

    public void findVerticalMatches()
    {
        for (int column = 0; column < grid.GetLength(1); column++)
        {
            Match match = new Match();
            for (int line = 0; line < grid.GetLength(0); line++)
            {   
                if (line == 0) 
                {
                    match.AddPiece(grid[line, column]);
                    continue;
                }

                var previousPiece = match.getLastPiece().GetComponent<Tile>().getPiece();
                var currentPiece = grid[line, column].GetComponent<Tile>().getPiece();
                if (currentPiece == null || previousPiece == null)
                {
                    match = new Match();
                    match.AddPiece(grid[line, column]);
                    continue;
                }

                if (previousPiece.tag == currentPiece.tag)
                {
                    match.AddPiece(grid[line, column]);
                }
                else
                {
                    if (match.isAMatch())
                    {
                        matches.Add(match);
                    }
                    match = new Match();
                    match.AddPiece(grid[line, column]);
                }

                if (line == grid.GetLength(0) - 1)
                {
                    if (match.isAMatch())
                    {
                        matches.Add(match);
                    }
                }
            }
        }
    }

    public void findHorizontalMatches()
    {
        for (int line = 0; line < grid.GetLength(0); line++)
        {
            Match match = new Match();
            for (int column = 0; column < grid.GetLength(1); column++)
            {   
                if (column == 0) 
                {
                    match.AddPiece(grid[line, column]);
                    continue;
                }

                var previousPiece = match.getLastPiece().GetComponent<Tile>().getPiece();
                var currentPiece = grid[line, column].GetComponent<Tile>().getPiece();
                if (currentPiece == null || previousPiece == null)
                {
                    match = new Match();
                    match.AddPiece(grid[line, column]);
                    continue;
                }
                if (previousPiece.tag == currentPiece.tag)
                {
                    match.AddPiece(grid[line, column]);
                }
                else
                {
                    if (match.isAMatch())
                    {
                        matches.Add(match);
                    }
                    match = new Match();
                    match.AddPiece(grid[line, column]);
                }

                if (column == grid.GetLength(1) - 1)
                {
                    if (match.isAMatch())
                    {
                        matches.Add(match);
                    }
                }
            }
        }
    }

    // TODO: start using this method to create power-ups
    public void crossingMatches()
    {
        Dictionary<GameObject, List<Match>> tileToMatches = new Dictionary<GameObject, List<Match>>();

        foreach (var match in matches)
        {
            foreach (var tile in match.getPieces())
            {
                if (!tileToMatches.ContainsKey(tile))
                    tileToMatches[tile] = new List<Match>();

                tileToMatches[tile].Add(match);
            }
        }

        foreach (var kvp in tileToMatches)
        {
            if (kvp.Value.Count >= 2)
            {
                Debug.Log("Cruz detectada!");

                var cruz = kvp.Value;

                // Aqui você cria power-up
            }
        }
    }

    public void destroyMatches()
    {
        foreach (Match match in matches)
        {
            foreach (GameObject tile in match.getPieces())
            {
                if (tile == null || tile.GetComponent<Tile>().getPiece() == null)
                {
                    Debug.LogWarning("Peça já foi destruída");
                    continue;
                }

                int line = tile.GetComponent<Tile>().getLine();
                int column = tile.GetComponent<Tile>().getColumn();
                Debug.Log($"Destruindo peça em match1: Tile ({line}, {column})");
                Destroy(grid[line, column].GetComponent<Tile>().getPiece());
                tile.GetComponent<Tile>().setPiece(null);
            }
        }
    }

    IEnumerator waitDestruction()
    {   
        yield return new WaitForSeconds(0.5f);
    }

    public void startFalling()
    {
        Debug.Log("Iniciando fase de queda...");

        var columns = matches
            .SelectMany(match => match.getPieces())
            .Select(tile => tile.GetComponent<Tile>().getColumn())
            .Distinct();

        foreach (var column in columns)
        {
            for (int line = 0; line < grid.GetLength(0); line++)
            {
                if (grid[line, column].GetComponent<Tile>().getPiece() == null)
                {
                    fallColumn(line, column);
                }
            }
        }
    }

    IEnumerator waitFall()
    {
        while (isPieceMoving())
        {
            yield return null;
        }
        
        yield return new WaitForSeconds(0.1f);
    }

    public void fallColumn(int line, int column)
    {
        int height = grid.GetLength(0) - 1;
        for (int i = line; i <= height; i++)
        {
            if (i == line)
                continue;

            if (grid[i, column].GetComponent<Tile>().getPiece() != null)
            {
                grid[line, column].GetComponent<Tile>().setPiece(grid[i, column].GetComponent<Tile>().getPiece());
                grid[line, column].GetComponent<Tile>().updatePiecePositon();
                grid[i, column].GetComponent<Tile>().setPiece(null);

                break;
            }

        }

        if (grid[line, column].GetComponent<Tile>().getPiece() == null)
        {
            spawner.fillTileWithNewPiece(height, column);
            
            if (line != height)
            {
                grid[line, column].GetComponent<Tile>().setPiece(grid[height, column].GetComponent<Tile>().getPiece());
                grid[line, column].GetComponent<Tile>().updatePiecePositon();
                grid[height, column].GetComponent<Tile>().setPiece(null);
            }
            else
            {
                grid[line, column].GetComponent<Tile>().updatePiecePositon();
            }
        }
    }

    public void setGrid()
    {
        gridGenerator = GetComponent<GridGenerator>();
        grid = gridGenerator.getGridMatrix();
    }

    public void setSpawner()
    {
        spawner = GetComponent<PieceSpawner>();
    }

    public void OnPieceStartMoving()
    {
        movingPieces++;
        Debug.Log($"Peça começou a se mover. Total de peças em movimento: {movingPieces}");
    }

    public void OnPieceStopMoving()
    {
        movingPieces--;
        Debug.Log($"Peça parou de se mover. Total de peças em movimento: {movingPieces}");
    }

    public bool isPieceMoving()
    {
        Debug.Log($"Verificando peças em movimento: {movingPieces > 0}");
        return movingPieces > 0;
    }

    public void changePieces()
    {
        Debug.Log("Peças 1: " + firstTile.GetComponent<Tile>().toString() + ": " + firstTile.GetComponent<Tile>().getPiece()?.transform.position.y + " x " + firstTile.GetComponent<Tile>().getPiece()?.transform.position.x);
        Debug.Log("Peças 2: " + secondTile.GetComponent<Tile>().toString() + ": " + secondTile.GetComponent<Tile>().getPiece()?.transform.position.y + " x " + secondTile.GetComponent<Tile>().getPiece()?.transform.position.x);

        GameObject pieceAux = firstTile.GetComponent<Tile>().getPiece();

        if (pieceAux == null || secondTile.GetComponent<Tile>().getPiece() == null)
        {
            Debug.LogError("Erro: Uma das peças é nula antes da troca.");
            return;
        }

        firstTile.GetComponent<Tile>().setPiece(secondTile.GetComponent<Tile>().getPiece());
        secondTile.GetComponent<Tile>().setPiece(pieceAux);

        firstTile.GetComponent<Tile>().updatePiecePositon();
        secondTile.GetComponent<Tile>().updatePiecePositon();

        Debug.Log("Peças 1: " + firstTile.GetComponent<Tile>().toString() + ": " + firstTile.GetComponent<Tile>().getPiece()?.transform.position.y + " x " + firstTile.GetComponent<Tile>().getPiece()?.transform.position.x);
        Debug.Log("Peças 2: " + secondTile.GetComponent<Tile>().toString() + ": " + secondTile.GetComponent<Tile>().getPiece()?.transform.position.y + " x " + secondTile.GetComponent<Tile>().getPiece()?.transform.position.x);

        Debug.Log("Peças dos tiles trocadas!");
    }

    public void resetMove()
    {
        this.firstTile = null;
        this.secondTile = null;
    }

    public void addScore(int points)
    {
        this.score += points;
    }
}
