using UnityEngine;
using System.Collections.Generic;

public class Match
{
    private List<GameObject> pieces = new List<GameObject>(); // List of pieces in the match

    public void AddPiece(GameObject tile)
    {
        if (!pieces.Contains(tile))
        {
            pieces.Add(tile);
        }
    }

    public int getPieceQuantity()
    {
        return pieces.Count;
    }

    public List<GameObject> getPieces()
    {
        return pieces;
    }

    public bool Contains(GameObject tile)
    {
        return pieces.Contains(tile);
    }

    public GameObject getLastPiece()
    {
        return pieces[pieces.Count - 1];
    }

    public GameObject getFirstPiece()
    {
        return pieces[0];
    }

    public bool isAMatch()
    {
        return pieces.Count >= 3;
    }
}
