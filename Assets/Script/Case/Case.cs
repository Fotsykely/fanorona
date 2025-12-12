using UnityEngine;
using System.Collections.Generic;

public class Case : MonoBehaviour
{
    public Piece occupiedBy;

    // list of neighboring cases
    public List<Case> neighbors = new List<Case>();
    private bool IsOccupied => occupiedBy != null;

    //Attach a piece to this case
    public void SetPiece(Piece piece)
    {
        occupiedBy = piece;
        if (piece != null)
        {
            piece.CurrentCase = this;
            piece.transform.position = this.transform.position;
        }
    }
}
