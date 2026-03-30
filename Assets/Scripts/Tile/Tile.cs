using UnityEngine;
using System.Collections;

public class Tile : MonoBehaviour
{
    private int line;
    private int column;
    private GameObject piece;
    private bool movingPiece = false;
    public float speed = 5f;
    public float movementDuration = 0.3f; // Duração em segundos

    GameController Controlador;

    void Start()
    {
        GameObject controladorObject = GameObject.FindWithTag("GameController");

        Controlador = controladorObject.GetComponent<GameController>();

    }

    public void SetCoordinates(int line, int column)
    {
        this.line = line;
        this.column = column;
    }

    void OnMouseDown()
    {
        Debug.Log("Tile clicado na posição: (" + line + ", " + column + ")");
        Controlador.setTile(gameObject);
    }

    public void setPiece(GameObject piece)
    {
        this.piece = piece;
    }

    public GameObject getPiece()
    {
        return piece;
    }

    public int getLine()
    {
        return line;
    }

    public int getColumn()
    {
        return column;
    }

    public string toString()
    {
        return "Tile(" + line + " x " + column + ")";
    }

    public void updatePiecePositon()
    {
        if (!movingPiece && piece != null)
        {
            StartCoroutine(movePiece(this.transform));
        }
    }

    public void executeFallingAnimation()
    {
        if (!movingPiece)
        {
            piece.GetComponent<Piece>().PlayDrop();
        }
    }

    IEnumerator movePiece(Transform tilePos)
    {
        movingPiece = true;
        Controlador.OnPieceStartMoving();
        Debug.Log($"[{toString()}] Iniciando movimento da peça.");

        Vector3 startPos = piece.transform.position;
        Vector3 destiny = new Vector3(
            tilePos.position.x,
            tilePos.position.y,
            piece.transform.position.z
        );

        float elapsedTime = 0f;

        while (elapsedTime < movementDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / movementDuration);
            piece.transform.position = Vector3.Lerp(startPos, destiny, t);
            yield return null;
        }

        piece.transform.position = destiny;
        Debug.Log($"[{toString()}] Movimento concluído.");

        Controlador.OnPieceStopMoving();
        movingPiece = false;
    }
}