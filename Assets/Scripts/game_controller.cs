using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class GameController : MonoBehaviour
{
    public int score = 0;
    public GameObject firstTile = null;
    public GameObject secondTile = null;

    public List<GameObject> match1 = new List<GameObject>();
    public List<GameObject> match1Horizontal = new List<GameObject>();
    public List<GameObject> match1Vertical = new List<GameObject>();
    public List<GameObject> match2 = new List<GameObject>();
    public List<GameObject> match2Horizontal = new List<GameObject>();
    public List<GameObject> match2Vertical = new List<GameObject>();

    public List<GameObject> piecesToDestroy = new List<GameObject>();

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
        Tile secondTileInstance = tile.GetComponent<Tile>();
        Tile firstTileInstance = firstTile.GetComponent<Tile>();

        if (firstTile == null || tile == firstTile || (firstTileInstance.getColumn() != secondTileInstance.getColumn() && firstTileInstance.getLine() != secondTileInstance.getLine()))
        {
            resetMove();
            Debug.Log("Movimento Invalido!!!");
        }
        else
        {
            this.secondTile = tile;
            Debug.Log("Segundo Tile Clicado: " + tile.GetComponent<Tile>().toString());
            verifyStage();
        }
    }

    public void verifyStage()
    {
        Debug.Log("Iniciando verificação de estágio...");
        isProcessing = true;
        changePieces();
        buildMach();

        if (match1.Count >= 3 || match2.Count >= 3)
        {
            Debug.Log($"Match encontrado! match1: {match1.Count}, match2: {match2.Count}");
            destroyingStage = true;
            StartCoroutine(destroyPiecesStage());
            StartCoroutine(startFalling());
        }
        else
        {
            Debug.Log("Nenhum match encontrado. Revertendo troca de peças...");
            changePieces();
            resetMove();
            isProcessing = false;
        }
    }

    public void buildMach()
    {
        Debug.Log("Construindo matches...");

        // Limpar listas de matches anteriores
        match1Vertical.Clear();
        match1Horizontal.Clear();
        match2Vertical.Clear();
        match2Horizontal.Clear();
        match1.Clear();
        match2.Clear();

        Debug.Log("Verificando matches para o FirstTile...");
        addMatched(firstTile, "match1V");
        checkUp(firstTile, "match1V");
        checkDown(firstTile, "match1V");

        if (!isAMatch(match1Vertical))
        {
            Debug.Log("Nenhum match vertical encontrado para o FirstTile.");
            match1Vertical.Clear();
        }

        addMatched(firstTile, "match1H");
        checkRight(firstTile, "match1H");
        checkLeft(firstTile, "match1H");


        if (!isAMatch(match1Horizontal))
        {
            Debug.Log("Nenhum match horizontal encontrado para o FirstTile.");
            match1Horizontal.Clear();
        }

        match1 = match1Vertical.Union(match1Horizontal).ToList();
        Debug.Log($"Matches encontrados para o FirstTile: {match1.Count}");
        foreach (var tile in match1)
        {
            Debug.Log($"Tile no match1: {tile.GetComponent<Tile>().toString()}");
        }

        Debug.Log("Verificando matches para o SecondTile...");
        addMatched(secondTile, "match2V");
        checkUp(secondTile, "match2V");
        checkDown(secondTile, "match2V");

        if (!isAMatch(match2Vertical))
        {
            Debug.Log("Nenhum match vertical encontrado para o SecondTile.");
            match2Vertical.Clear();
        }

        addMatched(secondTile, "match2H");
        checkRight(secondTile, "match2H");
        checkLeft(secondTile, "match2H");

        if (!isAMatch(match2Horizontal))
        {
            Debug.Log("Nenhum match horizontal encontrado para o SecondTile.");
            match2Horizontal.Clear();
        }

        match2 = match2Vertical.Union(match2Horizontal).ToList();
        Debug.Log($"Matches encontrados para o SecondTile: {match2.Count}");
    }

    public bool isAMatch(List<GameObject> matchList)
    {
        return matchList.Count() >= 3;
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

    public void addMatched(GameObject tile, string match)
    {
        Debug.Log($"Adicionando tile {tile.GetComponent<Tile>().toString()} ao match {match}.");
        switch (match)
        {
            case "match1V":
                this.match1Vertical.Add(tile);
                break;
            case "match1H":
                this.match1Horizontal.Add(tile);
                break;
            case "match2V":
                this.match2Vertical.Add(tile);
                break;
            case "match2H":
                this.match2Horizontal.Add(tile);
                break;
            default:
                Debug.LogWarning("Match type not recognized: " + match);
                break;
        }
    }

    IEnumerator destroyPiecesStage()
    {
        Debug.Log("Iniciando destruição de peças...");
        while (isPieceMoving())
        {
            Debug.Log("Aguardando peças pararem de se mover...");
            yield return null;
        }

        Debug.Log("Peças pararam de se mover. Continuando destruição...");

        if (match1.Count() >= 3)
        {
            foreach (var tile in match1)
            {
                if (tile == null || tile.GetComponent<Tile>().getPiece() == null)
                {
                    Debug.LogWarning("Tile ou peça nula encontrada em match1 durante a destruição.");
                    continue;
                }

                int line = tile.GetComponent<Tile>().getLine();
                int column = tile.GetComponent<Tile>().getColumn();
                Debug.Log($"Destruindo peça em match1: Tile ({line}, {column})");
                Destroy(grid[line, column].GetComponent<Tile>().getPiece());
                tile.GetComponent<Tile>().setPiece(null);
            }
        }

        if (match2.Count() >= 3)
        {
            foreach (var tile in match2)
            {
                if (tile == null || tile.GetComponent<Tile>().getPiece() == null)
                {
                    Debug.LogWarning("Tile ou peça nula encontrada em match2 durante a destruição.");
                    continue;
                }

                int line = tile.GetComponent<Tile>().getLine();
                int column = tile.GetComponent<Tile>().getColumn();
                Debug.Log($"Destruindo peça em match2: Tile ({line}, {column})");
                Destroy(tile.GetComponent<Tile>().getPiece());
                tile.GetComponent<Tile>().setPiece(null);
            }
        }

        Debug.Log("Destruição de peças concluída. Iniciando fase de queda...");
        destroyingStage = false;
        yield return new WaitForSeconds(0.1f);
    }

    IEnumerator startFalling()
    {
        while (destroyingStage)
        {
            Debug.Log("Aguardando peças serem destruidas...");
            yield return null;
        }

        fallingStage();
        yield return new WaitForSeconds(0.1f);
    }

    public void fallingStage()
    {
        Debug.Log("Iniciando fase de queda...");

        var allMatches = match1.Union(match2).ToList();

        var columns = allMatches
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

        StartCoroutine(waitEverythingFall());

    }

    IEnumerator waitEverythingFall()
    {
        while (isPieceMoving())
        {
            Debug.Log("Aguardando peças pararem de se mover...");
            yield return null;
        }

        startDestructionLoop();
        
        yield return new WaitForSeconds(0.1f);
    }

    public void fallColumn(int line, int column)
    {
        if (line == grid.GetLength(0) - 1)
        {
            spawner.fillTileWithNewPiece(line, column);
        }

        for (int i = line + 1; i <= grid.GetLength(0) - 1; i++)
        {
            Debug.Log("Tile:" + grid[i, column].GetComponent<Tile>().toString());

            if (grid[i, column].GetComponent<Tile>().getPiece() != null)
            {
                grid[line, column].GetComponent<Tile>().setPiece(grid[i, column].GetComponent<Tile>().getPiece());
                grid[line, column].GetComponent<Tile>().updatePiecePositon();
                grid[i, column].GetComponent<Tile>().setPiece(null);

                if (i == grid.GetLength(0) - 1)
                {
                    spawner.fillTileWithNewPiece(i, column);
                }

                break;
            }

        }
    }

    void checkUp(GameObject tile, string match)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        if (line == grid.GetLength(0) - 1)
        {
            return;
        }

        GameObject nextTile = grid[line + 1, column];

        if (nextTile == null)
        {
            return;
        }

        GameObject currentPiece = tile.GetComponent<Tile>().getPiece();
        GameObject nextPiece = nextTile.GetComponent<Tile>().getPiece();

        if (currentPiece == null || nextPiece == null)
        {
            return;
        }

        if (nextPiece.tag == currentPiece.tag)
        {
            addMatched(nextTile, match);
            Debug.Log("Match UP encontrado entre " + tile.GetComponent<Tile>().toString() + " e " + nextTile.GetComponent<Tile>().toString());
            checkUp(nextTile, match);
        }
    }

    void checkDown(GameObject tile, string match)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        if (line == 0)
        {
            return;
        }

        GameObject nextTile = grid[line - 1, column];

        if (nextTile == null)
        {
            return;
        }

        GameObject currentPiece = tile.GetComponent<Tile>().getPiece();
        GameObject nextPiece = nextTile.GetComponent<Tile>().getPiece();

        if (currentPiece == null || nextPiece == null)
        {
            return;
        }

        if (nextPiece.tag == currentPiece.tag)
        {
            addMatched(nextTile, match);
            Debug.Log("Match DOWN encontrado entre " + tile.GetComponent<Tile>().toString() + " e " + nextTile.GetComponent<Tile>().toString());
            checkDown(nextTile, match);
        }
    }

    void checkLeft(GameObject tile, string match)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        if (column == 0)
        {
            return;
        }

        GameObject nextTile = grid[line, column - 1];

        if (nextTile == null)
        {
            return;
        }

        GameObject currentPiece = tile.GetComponent<Tile>().getPiece();
        GameObject nextPiece = nextTile.GetComponent<Tile>().getPiece();

        if (currentPiece == null || nextPiece == null)
        {
            return;
        }

        if (nextPiece.tag == currentPiece.tag)
        {
            addMatched(nextTile, match);
            Debug.Log("Match LEFT encontrado entre " + tile.GetComponent<Tile>().toString() + " e " + nextTile.GetComponent<Tile>().toString());
            checkLeft(nextTile, match);
        }
    }

    void checkRight(GameObject tile, string match)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        if (column == grid.GetLength(1) - 1)
        {
            return;
        }

        GameObject nextTile = grid[line, column + 1];

        if (nextTile == null)
        {
            return;
        }

        GameObject currentPiece = tile.GetComponent<Tile>().getPiece();
        GameObject nextPiece = nextTile.GetComponent<Tile>().getPiece();

        if (currentPiece == null || nextPiece == null)
        {
            return;
        }

        if (nextPiece.tag == currentPiece.tag)
        {
            addMatched(nextTile, match);
            Debug.Log("Match RIGHT encontrado entre " + tile.GetComponent<Tile>().toString() + " e " + nextTile.GetComponent<Tile>().toString());
            checkRight(nextTile, match);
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

    public void startDestructionLoop()
    {
        checkNewMatches();

        if (matches.Count > 0)
        {
            Debug.Log($"Novos matches encontrados: {matches.Count}. Iniciando nova fase de destruição...");
            destroyingNewMatches();
            startFallingNewMatches();
        }
        else
        {
            Debug.Log("Nenhum novo match encontrado. Processo de destruição e queda concluído.");
            isProcessing = false;
            resetMove();
        }
    }

    public void destroyingNewMatches()
    {
        foreach (var match in matches)
        {
            foreach (var tile in match.getPieces())
            {
                if (tile == null || tile.GetComponent<Tile>().getPiece() == null)
                {
                    Debug.LogWarning("Tile ou peça nula encontrada durante a destruição de novos matches.");
                    continue;
                }

                int line = tile.GetComponent<Tile>().getLine();
                int column = tile.GetComponent<Tile>().getColumn();
                Debug.Log($"Destruindo peça em novo match: Tile ({line}, {column})");
                Destroy(tile.GetComponent<Tile>().getPiece());
                tile.GetComponent<Tile>().setPiece(null);
            }
        }
    }

    public void startFallingNewMatches()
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

        StartCoroutine(waitEverythingFall());
    }

    public void checkNewMatches()
    {
        matches.Clear();
        piecesToDestroy.Clear();

        foreach (var tile in grid)
        {
            if (piecesToDestroy.Contains(tile))
            {
                continue; // Pular tiles que já estão em um match
            }

            if (tile.GetComponent<Tile>().getPiece() != null)
            {


                var match = new Match();

                match.AddPiece(tile);

                simpleCheckUp(tile, match);
                simpleCheckDown(tile, match);

                if (match.getPieceQuantity() < 3)
                {
                    match.getPieces().Clear(); // Limpar peças do match se não for um match válido
                    match.AddPiece(tile);
                }

                simpleCheckRight(tile, match);
                simpleCheckLeft(tile, match);

                if (match.getPieceQuantity() >= 3)
                {
                    markPiecesToDestroy(match);
                    matches.Add(match);
                }
            }
        }
    }

    void simpleCheckUp(GameObject tile, Match match)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        if (line == grid.GetLength(0) - 1)
        {
            return;
        }

        GameObject nextTile = grid[line + 1, column];

        if (nextTile == null)
        {
            return;
        }

        GameObject currentPiece = tile.GetComponent<Tile>().getPiece();
        GameObject nextPiece = nextTile.GetComponent<Tile>().getPiece();

        if (currentPiece == null || nextPiece == null)
        {
            return;
        }

        if (nextPiece.tag == currentPiece.tag)
        {
            if (match.Contains(nextTile) || piecesToDestroy.Contains(nextTile))
                return;

            match.AddPiece(nextTile);
            Debug.Log("Match UP encontrado entre " + tile.GetComponent<Tile>().toString() + " e " + nextTile.GetComponent<Tile>().toString());
            simpleCheckUp(nextTile, match);
        }
    }


    void simpleCheckDown(GameObject tile, Match match)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        if (line == 0)
        {
            return;
        }

        GameObject nextTile = grid[line - 1, column];

        if (nextTile == null)
        {
            return;
        }

        GameObject currentPiece = tile.GetComponent<Tile>().getPiece();
        GameObject nextPiece = nextTile.GetComponent<Tile>().getPiece();

        if (currentPiece == null || nextPiece == null)
        {
            return;
        }

        if (nextPiece.tag == currentPiece.tag)
        {
            if (match.Contains(nextTile))
                return;

            match.AddPiece(nextTile);
            Debug.Log("Match DOWN encontrado entre " + tile.GetComponent<Tile>().toString() + " e " + nextTile.GetComponent<Tile>().toString());
            simpleCheckDown(nextTile, match);
        }
    }

    void simpleCheckLeft(GameObject tile, Match match)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        if (column == 0)
        {
            return;
        }

        GameObject nextTile = grid[line, column - 1];

        if (nextTile == null)
        {
            return;
        }

        GameObject currentPiece = tile.GetComponent<Tile>().getPiece();
        GameObject nextPiece = nextTile.GetComponent<Tile>().getPiece();

        if (currentPiece == null || nextPiece == null)
        {
            return;
        }

        if (nextPiece.tag == currentPiece.tag)
        {
            if (match.Contains(nextTile))
                return;

            match.AddPiece(nextTile);
            Debug.Log("Match LEFT encontrado entre " + tile.GetComponent<Tile>().toString() + " e " + nextTile.GetComponent<Tile>().toString());
            simpleCheckLeft(nextTile, match);
        }
    }

    void simpleCheckRight(GameObject tile, Match match)
    {
        int line = tile.GetComponent<Tile>().getLine();
        int column = tile.GetComponent<Tile>().getColumn();

        if (column == grid.GetLength(1) - 1)
        {
            return;
        }

        GameObject nextTile = grid[line, column + 1];

        if (nextTile == null)
        {
            return;
        }

        GameObject currentPiece = tile.GetComponent<Tile>().getPiece();
        GameObject nextPiece = nextTile.GetComponent<Tile>().getPiece();

        if (currentPiece == null || nextPiece == null)
        {
            return;
        }

        if (nextPiece.tag == currentPiece.tag)
        {
            if (match.Contains(nextTile))
                return;

            match.AddPiece(nextTile);
            Debug.Log("Match RIGHT encontrado entre " + tile.GetComponent<Tile>().toString() + " e " + nextTile.GetComponent<Tile>().toString());
            simpleCheckRight(nextTile, match);
        }
    }
    
    void markPiecesToDestroy(Match match)
    {
        foreach (var tile in match.getPieces())
        {
            if (!piecesToDestroy.Contains(tile))
            {
                piecesToDestroy.Add(tile);
            }
        }
        Debug.Log($"+1 Match marcado para destruição!");
    }
}
