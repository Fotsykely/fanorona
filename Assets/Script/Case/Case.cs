using UnityEngine;
using System.Collections.Generic;

public class Case : MonoBehaviour
{
    [SerializeField] private Piece occupiedBy;

    // list of neighboring cases
    [SerializeField] private List<Case> neighbors = new List<Case>();
    
    public Piece OccupiedBy { get => occupiedBy; set => occupiedBy = value; }
    public List<Case> Neighbors { get => neighbors; set => neighbors = value; }

    public bool IsOccupied => OccupiedBy != null;

    //Attach a piece to this case
    public void SetPiece(Piece piece)
    {
        OccupiedBy = piece;
        if (piece != null)
        {
            piece.CurrentCase = this;
            
            piece.transform.SetParent(this.transform);
            piece.transform.localPosition = Vector3.zero;
        }
    }

    private void OnMouseDown()
    {
        GameController gameController = FindAnyObjectByType<GameController>();
        
        if (IsOccupied)
        {
            gameController.SelectPiece(OccupiedBy);
        }
        else
        {
            gameController.OnCaseClicked(this);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (neighbors != null)
        {
            Gizmos.color = Color.cyan;
            foreach (var neighbor in neighbors)
            {
                if (neighbor != null)
                    Gizmos.DrawLine(transform.position, neighbor.transform.position);
            }
        }
    }
}
